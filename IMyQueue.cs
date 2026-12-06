public interface IMyQueue<T>
{
    int Count { get; }
    void Enqueue(T item);
    T Dequeue();
    T Peek();
}