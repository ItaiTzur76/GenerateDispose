namespace GenerateDispose.SourceGenerators.Test;

[GenerateDispose(nameof(disposeImpl))]
internal partial class NonSealedDisposeGeneratedChildOfADisposeGeneratedOrphanClass(Action disposeImpl, Action baseDisposeImpl)
    : NonSealedDisposeGeneratedOrphanClass(baseDisposeImpl)
{
}
