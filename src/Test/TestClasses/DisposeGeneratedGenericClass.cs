namespace GenerateDispose.SourceGenerators.Test;

[GenerateDispose(nameof(disposeImpl))]
internal sealed partial class DisposeGeneratedGenericClass<T>(Action disposeImpl)
{
}

[GenerateDispose(nameof(disposeImpl))]
internal sealed partial class DisposeGeneratedGenericClass<T1, T2>(Action disposeImpl)
{
}
