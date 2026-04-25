namespace GenerateDispose.SourceGenerators.Test;

[GenerateDispose(nameof(disposeImpl))]
internal partial class NonSealedDisposeGeneratedOrphanClass(Action disposeImpl)
{
}
