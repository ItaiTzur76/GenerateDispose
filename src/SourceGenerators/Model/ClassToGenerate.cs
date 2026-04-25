namespace GenerateDispose.SourceGenerators;

internal sealed record ClassToGenerate(
    string NamespaceName,
    string ClassName,
    string ClassMetadataName,
    string DisposeMethod,
    bool IsSealed,
    bool OverridesDisposable);
