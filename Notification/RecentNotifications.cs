namespace RapidRedPanda.ISBM.NotifyListener.Sample.Notification;

internal sealed class RecentNotifications(int capacity, TimeSpan retention, TimeProvider timeProvider)
{
    private readonly object _gate = new();
    private readonly HashSet<(string SessionId, string MessageId)> _keys = [];
    private readonly Queue<((string SessionId, string MessageId) Key, long Timestamp)> _firstSeen = new();

    public bool IsDuplicate(string sessionId, string messageId)
    {
        lock (_gate)
        {
            long now = timeProvider.GetTimestamp();
            while (_firstSeen.TryPeek(out var oldest) && timeProvider.GetElapsedTime(oldest.Timestamp, now) >= retention)
            {
                _keys.Remove(_firstSeen.Dequeue().Key);
            }

            var key = (sessionId, messageId);
            if (_keys.Contains(key))
            {
                return true;
            }

            if (_keys.Count == capacity)
            {
                _keys.Remove(_firstSeen.Dequeue().Key);
            }

            _keys.Add(key);
            _firstSeen.Enqueue((key, now));
            return false;
        }
    }

    public void Clear()
    {
        lock (_gate)
        {
            _keys.Clear();
            _firstSeen.Clear();
        }
    }
}
