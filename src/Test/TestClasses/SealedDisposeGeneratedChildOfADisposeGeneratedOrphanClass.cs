namespace GenerateDispose.SourceGenerators.Test;

[GenerateDispose(nameof(disposeImpl))]
internal sealed partial class SealedDisposeGeneratedChildOfADisposeGeneratedOrphanClass(Action disposeImpl, Action baseDisposeImpl)
    : NonSealedDisposeGeneratedOrphanClass(baseDisposeImpl)
{
}
