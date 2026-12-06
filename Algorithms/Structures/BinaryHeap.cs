namespace Algorithms.Structures;

public class BinaryHeap<T>
    where T : IComparable<T>
{
    private T[] _array;
    private int _pointer;

    public BinaryHeap(int size)
    {
        _array = new T[size];
        _pointer = 0;
    }

    public int Count => _array.Length;

    public void Insert(T value)
    {
        if (_pointer >= _array.Length)
        {
            var newArray = new T[_array.Length * 2];
            Array.Copy(_array, newArray, _array.Length);
            _array = newArray;
        }

        _array[_pointer] = value;
        _pointer++;
        SiftUp(_pointer - 1);
    }

    public T ExtractMin()
    {
        var min = _array[0];
        _pointer--;
        _array[0] = _array[_pointer];
        SiftDown(0);
        return min;
    }

    public T PeekMin()
    {
        return _array[0];
    }

    private void SiftUp(int index)
    {
        while (index > 0)
        {
            var parentIndex = (index - 1) / 2;
            if (_array[parentIndex].CompareTo(_array[index]) <= 0)
                break;
            Swap(index, parentIndex);
            index = parentIndex;
        }
    }

    private void SiftDown(int index)
    {
        while (true)
        {
            var leftChildrenIndex = 2 * index + 1;
            var rightChildrenIndex = 2 * index + 2;
            var smallestIndex = index;
            if (leftChildrenIndex < _pointer && _array[leftChildrenIndex].CompareTo(_array[smallestIndex]) < 0)
                smallestIndex = leftChildrenIndex;
            if (rightChildrenIndex < _pointer && _array[rightChildrenIndex].CompareTo(_array[smallestIndex]) < 0)
                smallestIndex = rightChildrenIndex;
            if (smallestIndex == index)
                break;
            Swap(smallestIndex, index);
            index = smallestIndex;
        }
    }

    private void Swap(int index1, int index2)
    {
        var temp = _array[index1];
        _array[index1] = _array[index2];
        _array[index2] = temp;
    }
}