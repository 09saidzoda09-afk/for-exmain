public class MyQueue<T> : IMyQueue<T>
{
    private List<T> _list = new List<T>();

    public int Count => _list.Count;

    public void Enqueue(T item)
    {
        _list.Add(item);
    }

    public T Dequeue()
    {
        if (_list.Count == 0)
            throw new InvalidOperationException("Queue is empty");

        T item = _list[0];
        _list.RemoveAt(0);
        return item;
    }

    public T Peek()
    {
        if (_list.Count == 0)
            throw new InvalidOperationException("Queue is empty");

        return _list[0];
    }
}