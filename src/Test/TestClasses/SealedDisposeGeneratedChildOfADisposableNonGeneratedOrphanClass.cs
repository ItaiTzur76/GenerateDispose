namespace GenerateDispose.SourceGenerators.Test;

[GenerateDispose(nameof(disposeImpl))]
internal sealed partial class SealedDisposeGeneratedChildOfADisposableNonGeneratedOrphanClass(Action disposeImpl, Action baseDisposeImpl)
    : NonSealedDisposeGeneratedOrphanClass(baseDisposeImpl)
{
}
