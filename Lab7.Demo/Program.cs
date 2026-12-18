using System.Text;
using Lab7.CharList;

namespace Lab7.Demo
{
    /// <summary>Демонстрація роботи списку</summary>
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            DemonstrateAddingToStart();

            const char Separator = '!';
            SinglyLinkedCharList firstList = CreateList("Hello!World");
            SinglyLinkedCharList secondList = CreateList("abc?def!xyz");
            SinglyLinkedCharList thirdList = CreateList("NoSeparator");

            DemonstrateReading(firstList, "Список 1");
            DemonstrateOperations(firstList, "Список 1", Separator);
            DemonstrateOperations(secondList, "Список 2", Separator);
            DemonstrateOperations(CreateList("abc?def!xyz"), "Список 2 (інший символ)", '?');
            DemonstrateOperations(thirdList, "Список 3", Separator);
            DemonstrateRemoveAt(CreateList("ABCDE"));
        }

        private static void DemonstrateAddingToStart()
        {
            PrintHeader("Включення елементів до початку списку");
            var list = new SinglyLinkedCharList();
            foreach (char symbol in "abc")
            {
                list.AddFirst(symbol);
                Console.WriteLine($"AddFirst('{symbol}') -> {Format(list)}");
            }
        }

        private static void DemonstrateReading(SinglyLinkedCharList list, string name)
        {
            PrintHeader($"{name}: зчитування значень");
            Console.Write("foreach: ");
            foreach (char symbol in list)
            {
                Console.Write($"{symbol} ");
            }

            Console.WriteLine();
            Console.WriteLine($"Кількість елементів: {list.Count}");
            Console.WriteLine($"list[0] = '{list[0]}', list[5] = '{list[5]}', list[{list.Count - 1}] = '{list[list.Count - 1]}'");

            try
            {
                Console.WriteLine($"list[{list.Count}] = '{list[list.Count]}'");
            }
            catch (ArgumentOutOfRangeException exception)
            {
                Console.WriteLine($"list[{list.Count}] -> помилка: {exception.Message.Split(Environment.NewLine)[0]}");
            }
        }

        private static void DemonstrateOperations(SinglyLinkedCharList list, string name, char separator)
        {
            PrintHeader($"{name}: операції з символом '{separator}'");
            Console.WriteLine($"Початковий список: {Format(list)}");

            int index = list.IndexOf(separator);
            Console.WriteLine(index >= 0
                ? $"1) Перше входження '{separator}': позиція {index}"
                : $"1) Символ '{separator}' у списку відсутній");

            try
            {
                int sum = list.SumGreaterThanFound(separator);
                string codes = string.Join(" + ", list.Where(symbol => symbol > separator).Select(symbol => $"'{symbol}'({(int)symbol})"));
                Console.WriteLine($"2) Сума кодів елементів, більших за '{separator}'({(int)separator}): {sum}");
                Console.WriteLine($"   = {codes}");
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine($"2) Неможливо обчислити суму: {exception.Message}");
            }

            SinglyLinkedCharList afterList = list.GetElementsAfter(separator);
            Console.WriteLine($"3) Новий список з елементів після '{separator}': {Format(afterList)}, кількість: {afterList.Count}");

            int removed = list.RemoveBefore(separator);
            Console.WriteLine($"4) Видалено елементів до '{separator}': {removed}; список: {Format(list)}");
        }

        private static void DemonstrateRemoveAt(SinglyLinkedCharList list)
        {
            PrintHeader("Видалення елементу за номером");
            Console.WriteLine($"Початковий список: {Format(list)}");
            list.RemoveAt(2);
            Console.WriteLine($"RemoveAt(2) -> {Format(list)}");
            list.RemoveAt(0);
            Console.WriteLine($"RemoveAt(0) -> {Format(list)}");
            list.RemoveAt(list.Count - 1);
            Console.WriteLine($"RemoveAt({list.Count}) -> {Format(list)}");

            try
            {
                list.RemoveAt(10);
            }
            catch (ArgumentOutOfRangeException exception)
            {
                Console.WriteLine($"RemoveAt(10) -> помилка: {exception.Message.Split(Environment.NewLine)[0]}");
            }
        }

        private static SinglyLinkedCharList CreateList(string text)
        {
            var list = new SinglyLinkedCharList();
            for (int i = text.Length - 1; i >= 0; i--)
            {
                list.AddFirst(text[i]);
            }

            return list;
        }

        private static string Format(SinglyLinkedCharList list)
        {
            return $"[{string.Join(", ", list)}]";
        }

        private static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {title} ===");
        }
    }
}
