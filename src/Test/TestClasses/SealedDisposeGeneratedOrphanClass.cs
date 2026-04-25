namespace GenerateDispose.SourceGenerators.Test;

[GenerateDispose(nameof(disposeImpl))]
internal sealed partial class SealedDisposeGeneratedOrphanClass(Action disposeImpl)
{
}
