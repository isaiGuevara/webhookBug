using System.Collections.Concurrent;
using webhookBug.Models;

namespace webhookBug.Queue;

public class MessageQueue
{
    private readonly ConcurrentQueue<JsonModelo> _queue = new();

    public void Enqueue(List<JsonModelo> items)
    {
        foreach (var item in items)
            _queue.Enqueue(item);
    }

    public List<JsonModelo> DequeueBatch(int size)
    {
        var batch = new List<JsonModelo>();
        while (batch.Count < size && _queue.TryDequeue(out var item))
            batch.Add(item);
        return batch;
    }

    public int Count => _queue.Count;
}