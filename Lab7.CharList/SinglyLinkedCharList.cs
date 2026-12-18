using System.Collections;

namespace Lab7.CharList
{
    /// <summary>Односпрямований зв'язаний список символів</summary>
    public class SinglyLinkedCharList : IEnumerable<char>
    {
        /// <summary>Вузол односпрямованого списку</summary>
        private sealed class Node
        {
            public Node(char value, Node? next)
            {
                Value = value;
                Next = next;
            }

            public char Value { get; }

            public Node? Next { get; set; }
        }

        private Node? _head;
        private int _version;

        public int Count { get; private set; }

        public char this[int index]
        {
            get
            {
                CheckIndex(index);
                return GetNode(index).Value;
            }
        }

        public void AddFirst(char value)
        {
            _head = new Node(value, _head);
            Count++;
            _version++;
        }

        public void RemoveAt(int index)
        {
            CheckIndex(index);
            if (index == 0)
            {
                _head = _head!.Next;
            }
            else
            {
                Node previous = GetNode(index - 1);
                previous.Next = previous.Next!.Next;
            }

            Count--;
            _version++;
        }

        /// <summary>Операція 1: перше входження символу</summary>
        public int IndexOf(char value)
        {
            int index = 0;
            for (Node? current = _head; current != null; current = current.Next)
            {
                if (current.Value == value)
                {
                    return index;
                }

                index++;
            }

            return -1;
        }

        /// <summary>Операція 2: сума елементів, більших за знайдений</summary>
        public int SumGreaterThanFound(char value)
        {
            int foundIndex = IndexOf(value);
            if (foundIndex < 0)
            {
                throw new InvalidOperationException($"Символ '{value}' у списку не знайдено.");
            }

            char foundValue = GetNode(foundIndex).Value;
            int sum = 0;
            for (Node? current = _head; current != null; current = current.Next)
            {
                if (current.Value > foundValue)
                {
                    sum += current.Value;
                }
            }

            return sum;
        }

        /// <summary>Операція 3: новий список з елементів після символу</summary>
        public SinglyLinkedCharList GetElementsAfter(char value)
        {
            var result = new SinglyLinkedCharList();
            int foundIndex = IndexOf(value);
            if (foundIndex < 0)
            {
                return result;
            }

            var values = new char[Count - foundIndex - 1];
            Node? current = GetNode(foundIndex).Next;
            for (int i = 0; current != null; i++, current = current.Next)
            {
                values[i] = current.Value;
            }

            for (int i = values.Length - 1; i >= 0; i--)
            {
                result.AddFirst(values[i]);
            }

            return result;
        }

        /// <summary>Операція 4: видалення елементів до символу</summary>
        public int RemoveBefore(char value)
        {
            int foundIndex = IndexOf(value);
            if (foundIndex <= 0)
            {
                return 0;
            }

            _head = GetNode(foundIndex);
            Count -= foundIndex;
            _version++;
            return foundIndex;
        }

        public IEnumerator<char> GetEnumerator()
        {
            int version = _version;
            for (Node? current = _head; current != null; current = current.Next)
            {
                if (version != _version)
                {
                    throw new InvalidOperationException("Список було змінено під час обходу.");
                }

                yield return current.Value;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private Node GetNode(int index)
        {
            Node current = _head!;
            for (int i = 0; i < index; i++)
            {
                current = current.Next!;
            }

            return current;
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), index, $"Індекс має бути в межах від 0 до {Count - 1}.");
            }
        }
    }
}
