namespace GenerateDispose.SourceGenerators.Test;

internal class NonSealedDisposableNonGeneratedOrphanClass(Action disposeImpl) : IDisposable
{
    private bool _disposedValue;

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposedValue)
        {
            if (disposing)
            {
                disposeImpl();
            }

            _disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
