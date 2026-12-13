namespace Algorithms.Structures;

public class PriorityQueue<TElement, TPriority>
    where TPriority : IComparable<TPriority>
{
    private readonly BinaryHeap<Entry> _heap;

    public PriorityQueue(int capacity = 10)
    {
        _heap = new BinaryHeap<Entry>(capacity);
    }

    public int Count => _heap.Count;

    public void Enqueue(TElement element, TPriority priority)
    {
        _heap.Insert(new Entry(element, priority));
    }

    public TElement Dequeue()
    {
        return _heap.ExtractMin().Element;
    }

    public TElement Peek()
    {
        return _heap.PeekMin().Element;
    }

    private readonly record struct Entry(
        TElement Element,
        TPriority Priority) : IComparable<Entry>
    {
        public int CompareTo(Entry other)
        {
            return Priority.CompareTo(other.Priority);
        }
    }
}