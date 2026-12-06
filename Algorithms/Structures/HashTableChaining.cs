namespace Algorithms.Structures;

/// <summary>
///     Хеш-таблица по методу цепочек
/// </summary>
public class HashTableChaining<TKey, TValue>
    where TKey : notnull
{
    private const double MaxLoadFactor = 0.75;

    private Node?[] _table;

    public HashTableChaining(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        _table = new Node[capacity];
    }

    public int Size { get; private set; }

    public TValue this[TKey key]
    {
        get => Get(key);
        set => Put(key, value);
    }

    private int GetHash(TKey key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return (key.GetHashCode() & 0x7FFFFFFF) % _table.Length;
    }

    public TValue Get(TKey key)
    {
        var node = _table[GetHash(key)];
        while (node is not null)
        {
            if (node.Key.Equals(key))
                return node.Value;
            node = node.Next;
        }

        throw new KeyNotFoundException($"Key {key} not found");
    }

    public void Put(TKey key, TValue value)
    {
        var index = GetHash(key);
        var node = _table[index];
        while (node is not null)
        {
            if (node.Key.Equals(key))
            {
                node.Value = value;
                return;
            }

            node = node.Next;
        }

        _table[index] = new Node(key, value, _table[index]);

        Size++;
        if (Size >= _table.Length * MaxLoadFactor)
            Resize(2 * _table.Length);
    }

    private void Resize(int newSize)
    {
        var oldTable = _table;
        _table = new Node[newSize];
        Size = 0;
        foreach (var node in oldTable)
        {
            var tmpNode = node;
            while (tmpNode is not null)
            {
                Put(tmpNode.Key, tmpNode.Value);
                tmpNode = tmpNode.Next;
            }
        }
    }

    public bool Remove(TKey key)
    {
        var index = GetHash(key);
        Node? previous = null;
        var current = _table[index];
        while (current is not null)
        {
            if (current.Key.Equals(key))
            {
                if (previous is null)
                    _table[index] = current.Next;
                else
                    previous.Next = current.Next;
                Size--;
                return true;
            }

            previous = current;
            current = current.Next;
        }

        return false;
    }

    public bool ContainsKey(TKey key)
    {
        var node = _table[GetHash(key)];
        while (node is not null)
        {
            if (node.Key.Equals(key))
                return true;
            node = node.Next;
        }

        return false;
    }

    public IEnumerable<TKey> GetKeys()
    {
        foreach (var head in _table)
        {
            var node = head;
            while (node is not null)
            {
                yield return node.Key;
                node = node.Next;
            }
        }
    }

    public bool TryGetValue(TKey key, out TValue? value)
    {
        if (ContainsKey(key))
        {
            value = Get(key);
            return true;
        }

        value = default;
        return false;
    }

    public bool TryAdd(TKey key, TValue value)
    {
        if (ContainsKey(key))
            return false;
        Put(key, value);
        return true;
    }

    private sealed class Node(TKey key, TValue value, Node? next)
    {
        public TKey Key { get; } = key;
        public TValue Value { get; set; } = value;
        public Node? Next { get; set; } = next;
    }
}