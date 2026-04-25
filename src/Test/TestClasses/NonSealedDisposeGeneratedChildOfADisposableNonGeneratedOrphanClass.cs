namespace GenerateDispose.SourceGenerators.Test;

[GenerateDispose(nameof(disposeImpl))]
internal partial class NonSealedDisposeGeneratedChildOfADisposableNonGeneratedOrphanClass(Action disposeImpl, Action baseDisposeImpl)
    : NonSealedDisposableNonGeneratedOrphanClass(baseDisposeImpl)
{
}
