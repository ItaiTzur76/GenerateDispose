using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GenerateDispose.SourceGenerators;

[Generator]
internal sealed class DisposeGenerator : IIncrementalGenerator
{
    private const string GenerateDisposeNamespaceName = "GenerateDispose.SourceGenerators";
    private const string GenerateDisposeAttributeName = "GenerateDisposeAttribute";
    private const string GenerateDisposeAttributeSource = $@"namespace {GenerateDisposeNamespaceName};

/// <summary>
/// Specifies the method to be used for disposing objects of this class.
/// </summary>
/// <param name=""disposeMethod"">
/// The name of a method to be executed for disposing an object of this class.
/// This method must be one that can be invoked without providing any arguments.
/// <para>Note: there is no need to manually call ""base.Dispose"" from this method.</para>
/// </param>
[global::Microsoft.CodeAnalysis.EmbeddedAttribute]
[global::System.AttributeUsage(global::System.AttributeTargets.Class)]
#pragma warning disable CS9113 // Parameter is unread.
internal class {GenerateDisposeAttributeName}(string disposeMethod) : global::System.Attribute
#pragma warning restore CS9113 // Parameter is unread.
{{ }}";
    private const string GenerateDisposeAttributeMetadataName = $"{GenerateDisposeNamespaceName}.{GenerateDisposeAttributeName}";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(static postContext =>
        {
            postContext.AddEmbeddedAttributeDefinition();
            postContext.AddSource(
                hintName: $"{GenerateDisposeAttributeName}.g.cs", source: GenerateDisposeAttributeSource);
        });
        var classesToGenerate = context.SyntaxProvider
                                       .ForAttributeWithMetadataName(
                                           fullyQualifiedMetadataName: GenerateDisposeAttributeMetadataName,
                                           predicate: static (syntaxNode, _) => IsSyntaxTarget(syntaxNode),
                                           transform: static (context, _) => GetSemanticTarget(context))
                                       .Where(static classToGenerate => classToGenerate is not null);
        context.RegisterSourceOutput(classesToGenerate, Execute);

        static bool IsSyntaxTarget(SyntaxNode syntaxNode) => syntaxNode is ClassDeclarationSyntax;

        static ClassToGenerate? GetSemanticTarget(GeneratorAttributeSyntaxContext context)
        {
            var generateDisposeAttributeArguments = context.Attributes.Single().ConstructorArguments;
            if (generateDisposeAttributeArguments.Length == 0)
            {
                return null;
            }

            var classSymbol = (ITypeSymbol)context.TargetSymbol;
            var namespaceName = classSymbol.ContainingNamespace.ToDisplayString();
            return new(
                NamespaceName: namespaceName,
                ClassName: classSymbol.ToDisplayString().Substring(namespaceName.Length + 1),
                ClassMetadataName: classSymbol.MetadataName,
                DisposeMethod: (string)generateDisposeAttributeArguments.Single().Value!,
                IsSealed: ((ClassDeclarationSyntax)context.TargetNode).Modifiers.Any(SyntaxKind.SealedKeyword),
                OverridesDisposable: OverridesDisposable(context, classSymbol));

            static bool OverridesDisposable(GeneratorAttributeSyntaxContext context, ITypeSymbol typeSymbol)
            {
                var compilation = context.SemanticModel.Compilation;
                var disposableSymbol = compilation.GetTypeByMetadataName(typeof(IDisposable).FullName);
                var generateDisposeAttributeSymbol = compilation.GetTypeByMetadataName(
                    GenerateDisposeAttributeMetadataName)!;
                var ancestorNamedTypeSymbol = typeSymbol;
                do
                {
                    ancestorNamedTypeSymbol = ancestorNamedTypeSymbol.BaseType;
                    if (ancestorNamedTypeSymbol is null)
                    { // typeSymbol has no disposable ancestor
                        return false;
                    }

                    if (AncestorTypeImplementsOrGeneratesDisposable())
                    {
                        return true;
                    }

                    bool AncestorTypeImplementsOrGeneratesDisposable()
                        => ancestorNamedTypeSymbol.AllInterfaces
                            .Any(interfaceSymbol => interfaceSymbol.EqualsWithDefaultComparer(disposableSymbol))
                        || ancestorNamedTypeSymbol.GetAttributes()
                            .Any(attributeData => generateDisposeAttributeSymbol.EqualsWithDefaultComparer(attributeData.AttributeClass));
                } while (true);
            }
        }

        static void Execute(SourceProductionContext context, ClassToGenerate? classToGenerate)
        {
            if (classToGenerate is null)
            {
                return;
            }

            var namespaceName = classToGenerate.NamespaceName;
            var isSealed = classToGenerate.IsSealed;
            var overridesDisposable = classToGenerate.OverridesDisposable;
            context.AddSource(
                hintName: $"{namespaceName}.{classToGenerate.ClassMetadataName}.g.cs",
                source: $@"namespace {namespaceName};

partial class {classToGenerate.ClassName}{(overridesDisposable ? null : " : global::System.IDisposable")}
{{
    private int _isDisposed;

    {(isSealed && !overridesDisposable ? "private" : "protected")} {(overridesDisposable ? "override " : isSealed ? null : "virtual ")}void Dispose(bool disposing)
    {{
        if (global::System.Threading.Interlocked.Exchange(ref _isDisposed, 1) != 1 && disposing)
        {{
            {classToGenerate.DisposeMethod}();
        }}{(overridesDisposable ? @"

        base.Dispose(disposing: disposing);" : null)}
    }}{(overridesDisposable ? null : @"

    public void Dispose()
    {
        Dispose(disposing: true);
        global::System.GC.SuppressFinalize(this);
    }")}
}}");
        }
    }
}
