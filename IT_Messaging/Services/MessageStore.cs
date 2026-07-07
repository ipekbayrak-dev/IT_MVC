using System.Collections.Concurrent;
using IT_Messaging.Models;

namespace IT_Messaging.Services;

public class MessageStore
{
    private readonly ConcurrentQueue<ReceivedMessage> _messages = new();
    private const int MaxMessages = 100;

    public void Add(ReceivedMessage message)
    {
        _messages.Enqueue(message);
        while (_messages.Count > MaxMessages && _messages.TryDequeue(out _)) { }
    }

    public IReadOnlyList<ReceivedMessage> GetAll() => _messages.ToList();
}
