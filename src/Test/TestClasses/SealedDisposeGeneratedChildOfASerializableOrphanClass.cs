namespace GenerateDispose.SourceGenerators.Test;

[GenerateDispose(nameof(disposeImpl))]
internal sealed partial class SealedDisposeGeneratedChildOfASerializableOrphanClass(Action disposeImpl)
    : NonSealedSerializableOrphanClass
{
}
