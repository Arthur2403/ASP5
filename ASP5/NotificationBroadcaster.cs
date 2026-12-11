using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace NotificationsApi;

public sealed class NotificationBroadcaster
{
    private readonly Channel<string> _channel = Channel.CreateUnbounded<string>();

    public async Task BroadcastAsync(string message, CancellationToken ct = default)
    {
        await _channel.Writer.WriteAsync(message, ct);
    }

    public async IAsyncEnumerable<string> SubscribeAsync([EnumeratorCancellation] CancellationToken ct)
    {
        await foreach (var item in _channel.Reader.ReadAllAsync(ct))
        {
            yield return item;
        }
    }
}