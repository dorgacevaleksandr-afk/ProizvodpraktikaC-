using System.Collections;
namespace SmartStackApp;

/// <summary>
/// Тут у нас стек но не обычный а на массиве и с плюшками
/// </summary>
/// <typeparam name="T">Тип элементов которые будем класть в стек</typeparam>
public class SmartStack<T> : IEnumerable<T>
{
    private const int DefaultCapacity = 4;

    // Здесь лежат элементы Вершина стека это последний элемент массива
    private T[] _items;

    // А тут храним сколько элементов реально в стеке (это не длина массива!)
    private int _count;

    /// <summary>
    /// Тут создаём пустой стек по умолчанию на 4 места
    /// </summary>
    public SmartStack()
        : this(DefaultCapacity)
    {
    }

    /// <summary>
    /// Тут создаём пустой стек но ёмкость задаём сами
    /// </summary>
    /// <param name="capacity">Сколько мест сразу выделить под массив</param>
    public SmartStack(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);

        _items = new T[capacity];
    }

    /// <summary>
    /// Здесь создаём стек из готовой коллекции Последний элемент
    /// коллекции окажется на вершине стека
    /// </summary>
    /// <param name="collection">Коллекция из которой берём элементы</param>
    public SmartStack(IEnumerable<T> collection)
        : this(CountItems(collection))
    {
        PushRange(collection);
    }

    /// <summary>
    /// Тут узнаём сколько элементов сейчас в стеке
    /// </summary>
    public int Count => _count;

    /// <summary>
    /// А тут сколько всего мест в массиве (ёмкость)
    /// </summary>
    public int Capacity => _items.Length;

    /// <summary>
    /// Здесь достаём элемент по глубине 0 это вершина Count - 1 это основание
    /// </summary>
    /// <param name="depth">Насколько глубоко копаем</param>
    public T this[int depth]
    {
        get
        {
            if (depth < 0 || depth >= _count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(depth));
            }

            return _items[_count - 1 - depth];
        }
    }

    /// <summary>
    /// Тут кладём новый элемент на вершину стека
    /// </summary>
    /// <param name="item">Что именно кладём</param>
    public void Push(T item)
    {
        Grow(_count + 1);

        _items[_count] = item;
        _count++;
    }

    /// <summary>
    /// Здесь добавляем на вершину сразу кучу элементов из коллекции
    /// Последний элемент коллекции станет вершиной
    /// </summary>
    /// <param name="collection">Откуда берём элементы</param>
    public void PushRange(IEnumerable<T> collection)
    {
        Grow(_count + CountItems(collection));

        foreach (var item in collection)
        {
            Push(item);
        }
    }

    /// <summary>
    /// Здесь снимаем элемент с вершины и отдаём его
    /// </summary>
    /// <returns>То что сняли с вершины</returns>
    /// <exception cref="InvalidOperationException">
    /// Кидаем если стек пустой
    /// </exception>
    public T Pop()
    {
        // Тут Peek сам проверит что стек не пустой
        var item = Peek();

        _count--;

        // Здесь чистим ячейку но длину массива не трогаем
        _items[_count] = default!;

        return item;
    }

    /// <summary>
    /// Тут смотрим на вершину но не снимаем её
    /// </summary>
    /// <returns>Элемент с вершины</returns>
    /// <exception cref="InvalidOperationException">
    /// Кидаем если стек пустой
    /// </exception>
    public T Peek()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        return _items[_count - 1];
    }

    /// <summary>
    /// Здесь проверяем лежит ли такой элемент в стеке
    /// </summary>
    /// <param name="item">Что ищем</param>
    /// <returns>true если нашли иначе false</returns>
    public bool Contains(T item)
    {
        var comparer = EqualityComparer<T>.Default;

        for (var i = 0; i < _count; i++)
        {
            if (comparer.Equals(_items[i], item))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Тут обходим стек от вершины к основанию
    /// </summary>
    /// <returns>Перечислитель чтобы можно было foreach</returns>
    public IEnumerator<T> GetEnumerator()
    {
        for (var i = _count - 1; i >= 0; i--)
        {
            yield return _items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // Здесь просто считаем сколько элементов в коллекции
    private static int CountItems(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        var count = 0;

        foreach (var item in collection)
        {
            count++;
        }

        return count;
    }

    // Тут расширяем массив пока в нём не хватит места
    private void Grow(int minCapacity)
    {
        if (minCapacity <= _items.Length)
        {
            return;
        }

        var newCapacity = Math.Max(
            _items.Length,
            DefaultCapacity);

        while (newCapacity < minCapacity)
        {
            newCapacity *= 2;
        }

        Array.Resize(ref _items, newCapacity);
    }
}

/// <summary>
/// Тут стартует программа гоняем SmartStack на примерах
/// </summary>
public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var stack = new SmartStack<int>(new[] { 1, 2, 3 });
        Print("Стек из {1, 2, 3}", stack);

        // Тут на пятом элементе ёмкость должна удвоиться (3 -> 6)
        stack.Push(4);
        stack.Push(5);
        stack.Push(6);
        stack.Push(7);
        Print("После четырёх Push", stack);

        stack.PushRange(new[] { 10, 20, 30, 40 });
        Print("После PushRange", stack);

        var top = stack.Pop();
        Console.WriteLine($"Pop вернул {top}");
        Console.WriteLine($"Peek = {stack.Peek()}");
        Console.WriteLine($"Contains(3): {stack.Contains(3)}");
        Console.WriteLine($"Contains(99): {stack.Contains(99)}");
        Console.WriteLine($"Вершина: {stack[0]}");

        // Тут проверяем что будет при выходе за границы
        try
        {
            Console.WriteLine(stack[stack.Count]);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Индексатор: выход за границы.");
        }

        // А здесь что будет если снять с пустого стека
        try
        {
            new SmartStack<string>().Pop();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Pop на пустом: {ex.Message}");
        }
    }

    private static void Print(
        string title,
        SmartStack<int> numbers)
    {
        var items = string.Join(", ", numbers);

        Console.WriteLine($"{title}: [{items}]");
        Console.WriteLine($"Count = {numbers.Count}, " +
            $"Capacity = {numbers.Capacity}");
    }
}