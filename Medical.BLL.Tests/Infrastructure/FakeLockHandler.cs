using Medical.BLL.Infrastructure.Lock.Constants;
using Medical.BLL.Infrastructure.Lock.Interfaces;

namespace Medical.BLL.Tests.Infrastructure;

internal sealed class FakeLockHandler(string resource = "test", LockType type = LockType.Exclusive) : ILockHandler
{
    public string Resource { get; } = resource;
    public LockType Type { get; } = type;
    public CancellationToken LockLost => CancellationToken.None;

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
