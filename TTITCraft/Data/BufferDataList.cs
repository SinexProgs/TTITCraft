using System.Collections;

namespace TTITCraft.Data;

[Serializable]
public class BufferDataList<T> : IList<T>
{
    private const int DefaultCapacity = 4;
    
    private T[] _buffer;

    private static readonly T[] EmptyArray = [];

    public BufferDataList()
    {
        _buffer = EmptyArray;
    }
    
    public BufferDataList(int capacity)
    {
        _buffer = capacity > 0 ? new T[capacity] : EmptyArray;
    }
    
    public IEnumerator<T> GetEnumerator()
    {
        return new Enumerator(this);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void Add(T item)
    {
        if (Count == _buffer.Length) EnsureCapacity(Count + 1);
        _buffer[Count++] = item;
    }
    public int AddAndGetIndex(T item)
    {
        if (Count == _buffer.Length) EnsureCapacity(Count + 1);
        int index = Count;
        _buffer[Count++] = item;
        return index;
    }

    public void Clear()
    {
        if (Count <= 0) return;
        Array.Clear(_buffer, 0, Count);
        Count = 0;
    }

    public bool Contains(T item)
    {
        if (item == null)
        {
            for (int i = 0; i < Count; i++)
            {
                if (_buffer[i] == null)
                    return true;
            }
        }
        else
        {
            EqualityComparer<T> c = EqualityComparer<T>.Default;
            for (int i = 0; i < Count; i++)
            {
                if (c.Equals(_buffer[i], item)) return true;
            }
        }

        return false;
    }

    public void CopyTo(T[] array, int arrayIndex)
    {
        Array.Copy(_buffer, 0, array, arrayIndex, Count);
    }

    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index < 0) return false;
        RemoveAt(index);
        return true;
    }

    public int Count { get; private set; }

    public int Capacity
    {
        get => _buffer.Length;
        private set
        {
            if (value == _buffer.Length) return;
            if (value > 0)
            {
                var newItems = new T[value];
                if (Count > 0)
                {
                    Array.Copy(_buffer, 0, newItems, 0, Count);
                }

                _buffer = newItems;
            }
            else
            {
                _buffer = EmptyArray;
            }
        }
    }

    public T[] Buffer => _buffer;
    public bool IsReadOnly => false;

    public int IndexOf(T item)
    {
        return Array.IndexOf(_buffer, item, 0, Count);
    }

    public void Insert(int index, T item)
    {
        if (Count == _buffer.Length) EnsureCapacity(Count + 1);
        if (index < Count)
        {
            Array.Copy(_buffer, index, _buffer, index + 1, Count - index);
        }
        _buffer[index] = item;
        Count++;
    }

    public void RemoveAt(int index)
    {
        Count--;
        if (index < Count)
        {
            Array.Copy(_buffer, index + 1, _buffer, index, Count - index);
        }
        _buffer[Count] = default!;
    }

    public T this[int index]
    {
        get => _buffer[index];
        set => _buffer[index] = value;
    }
    
    private void EnsureCapacity(int min)
    {
        if (_buffer.Length >= min) return;
        int newCapacity = _buffer.Length == 0 ? DefaultCapacity : _buffer.Length * 2;
        if (newCapacity > Array.MaxLength) newCapacity = Array.MaxLength;
        if (newCapacity < min) newCapacity = min;
        Capacity = newCapacity;
    }

    [Serializable]
    public struct Enumerator : IEnumerator<T>
    {
        private BufferDataList<T> _buffer;
        private int _index;
        private T _current;

        internal Enumerator(BufferDataList<T> buffer)
        {
            _buffer = buffer;
            _index = 0;
            _current = default!;
        }

        public void Dispose() {}

        public bool MoveNext()
        {
            BufferDataList<T> localBuffer = _buffer;

            if (_index < localBuffer.Count)
            {
                _current = localBuffer._buffer[_index];
                _index++;
                return true;
            }

            return MoveNextRare();
        }

        private bool MoveNextRare()
        {
            _index = _buffer.Count + 1;
            _current = default!;
            return false;
        }

        public T Current => _current;

        Object IEnumerator.Current
        {
            get
            {
                if (_index == 0 || _index == _buffer.Count + 1) throw new InvalidOperationException();

                return Current!;
            }
        }

        void IEnumerator.Reset()
        {
            _index = 0;
            _current = default!;
        }
    }
}