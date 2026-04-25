namespace GenerateDispose.SourceGenerators.Test;

[GenerateDispose(nameof(disposeImpl))]
internal partial class NonSealedDisposeGeneratedChildOfASerializableOrphanClass(Action disposeImpl)
    : NonSealedSerializableOrphanClass
{
}
