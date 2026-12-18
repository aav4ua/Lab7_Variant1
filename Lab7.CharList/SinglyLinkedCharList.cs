using System.Collections;

namespace Lab7.CharList
{
    /// <summary>
    /// Односпрямований зв'язаний список символів.
    /// Нові елементи включаються до початку списку (у голову).
    /// </summary>
    public class SinglyLinkedCharList : IEnumerable<char>
    {
        /// <summary>
        /// Вузол односпрямованого списку.
        /// </summary>
        private sealed class Node
        {
            /// <summary>
            /// Створює вузол із заданим значенням та посиланням на наступний вузол.
            /// </summary>
            /// <param name="value">Значення елемента.</param>
            /// <param name="next">Наступний вузол.</param>
            public Node(char value, Node? next)
            {
                Value = value;
                Next = next;
            }

            /// <summary>
            /// Значення елемента.
            /// </summary>
            public char Value { get; }

            /// <summary>
            /// Посилання на наступний вузол (null для останнього).
            /// </summary>
            public Node? Next { get; set; }
        }

        private Node? _head;
        private int _version;

        /// <summary>
        /// Кількість елементів у списку.
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// Повертає елемент за індексом (лише читання). Нумерація з 0 від голови списку.
        /// </summary>
        /// <param name="index">Індекс елемента.</param>
        /// <returns>Значення елемента.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Індекс поза межами списку.</exception>
        public char this[int index]
        {
            get
            {
                CheckIndex(index);
                return GetNode(index).Value;
            }
        }

        /// <summary>
        /// Включає новий елемент до початку списку.
        /// </summary>
        /// <param name="value">Значення нового елемента.</param>
        public void AddFirst(char value)
        {
            _head = new Node(value, _head);
            Count++;
            _version++;
        }

        /// <summary>
        /// Видаляє елемент за номером (нумерація з 0 від голови списку).
        /// </summary>
        /// <param name="index">Номер елемента для видалення.</param>
        /// <exception cref="ArgumentOutOfRangeException">Індекс поза межами списку.</exception>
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

        /// <summary>
        /// Операція 1. Знаходить перше входження заданого символу.
        /// </summary>
        /// <param name="value">Шуканий символ (наприклад, «!»).</param>
        /// <returns>Індекс першого входження або -1, якщо символу немає.</returns>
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

        /// <summary>
        /// Операція 2. Знаходить суму кодів елементів, значення яких більше за значення
        /// першого знайденого елемента, що дорівнює заданому символу.
        /// </summary>
        /// <param name="value">Символ, перше входження якого шукається (наприклад, «!»).</param>
        /// <returns>Сума кодів елементів, більших за знайдений елемент.</returns>
        /// <exception cref="InvalidOperationException">Заданого символу немає у списку.</exception>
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

        /// <summary>
        /// Операція 3. Створює новий список зі значень елементів, що розташовані після
        /// першого входження заданого символу (порядок елементів зберігається).
        /// Кількість таких елементів дорівнює властивості <see cref="Count"/> нового списку.
        /// </summary>
        /// <param name="value">Символ-роздільник (наприклад, «!»).</param>
        /// <returns>Новий список; порожній, якщо символу немає або він останній.</returns>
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

        /// <summary>
        /// Операція 4. Видаляє всі елементи, що розташовані до першого входження заданого символу.
        /// </summary>
        /// <param name="value">Символ-роздільник (наприклад, «!»).</param>
        /// <returns>Кількість видалених елементів (0, якщо символу немає).</returns>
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

        /// <summary>
        /// Повертає перелічувач для обходу списку від голови (підтримка foreach).
        /// </summary>
        /// <returns>Перелічувач символів.</returns>
        /// <exception cref="InvalidOperationException">Список змінено під час обходу.</exception>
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

        /// <summary>
        /// Повертає неузагальнений перелічувач.
        /// </summary>
        /// <returns>Перелічувач.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Повертає вузол за індексом (індекс має бути коректним).
        /// </summary>
        /// <param name="index">Індекс вузла.</param>
        /// <returns>Вузол списку.</returns>
        private Node GetNode(int index)
        {
            Node current = _head!;
            for (int i = 0; i < index; i++)
            {
                current = current.Next!;
            }

            return current;
        }

        /// <summary>
        /// Перевіряє, що індекс знаходиться в межах списку.
        /// </summary>
        /// <param name="index">Індекс для перевірки.</param>
        /// <exception cref="ArgumentOutOfRangeException">Індекс поза межами списку.</exception>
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
