namespace Microsoft.CodeAnalysis;

internal static class SymbolExtensions
{
    extension(ISymbol symbol)
    {
        public bool EqualsWithDefaultComparer(ISymbol? other) => symbol.Equals(other, SymbolEqualityComparer.Default);
    }
}
