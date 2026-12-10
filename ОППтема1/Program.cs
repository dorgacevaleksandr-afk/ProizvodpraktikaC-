namespace RectangleApp;

/// <summary>
/// Главный класс программы, тут запускается всё
/// </summary>
public class Program
{
    /// <summary>
    /// Точка входа, с неё начинается выполнение
    /// </summary>
    public static void Main()
    {
        var rectangle = new Rectangle(1, 2, 5, 3);

        Console.WriteLine("Создали прямоугольник:");
        PrintRectangle(rectangle);

        // Меняем размеры, периметр и площадь пересчитаются
        rectangle.Width = 10;
        rectangle.Height = 4;

        Console.WriteLine("После изменения размеров:");
        PrintRectangle(rectangle);

        // Пробуем задать отрицательную ширину
        try
        {
            rectangle.Width = -5;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        // Ширина должна остаться прежней.
        Console.WriteLine($"Ширина: {rectangle.Width}");
        Console.WriteLine();

        // Проверяем отрицательную высоту в конструкторе
        try
        {
            var wrongRectangle = new Rectangle(0, 0, 2, -1);
            PrintRectangle(wrongRectangle);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    /// <summary>
    /// Просто выводит в консоль всё, что знаем о прямоугольнике
    /// </summary>
    /// <param name="rectangle">Прямоугольник, который надо напечатать</param>
    private static void PrintRectangle(Rectangle rectangle)
    {
        Console.WriteLine($"X: {rectangle.X}");
        Console.WriteLine($"Y: {rectangle.Y}");
        Console.WriteLine($"Ширина: {rectangle.Width}");
        Console.WriteLine($"Высота: {rectangle.Height}");
        Console.WriteLine($"Периметр: {rectangle.Perimeter}");
        Console.WriteLine($"Площадь: {rectangle.Area}");
        Console.WriteLine();
    }
}

/// <summary>
/// Класс прямоугольника. Хранит координаты угла, ширину и высоту,
/// а периметр с площадью считает сам
/// </summary>
public class Rectangle
{
    private double _width;
    private double _height;

    /// <summary>
    /// Создаёт прямоугольник по координатам угла и размерам
    /// </summary>
    /// <param name="x">Координата X левого верхнего угла</param>
    /// <param name="y">Координата Y левого верхнего угла</param>
    /// <param name="width">Ширина прямоугольника</param>
    /// <param name="height">Высота прямоугольника</param>
    public Rectangle(
        double x,
        double y,
        double width,
        double height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Координата X левого верхнего угла
    /// </summary>
    public double X { get; set; }

    /// <summary>
    /// Координата Y левого верхнего угла
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// Ширина. Сеттер не даёт поставить отрицательное значение
    /// </summary>
    public double Width
    {
        get
        {
            return _width;
        }

        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Ширина не может быть отрицательной.");
            }

            _width = value;
        }
    }

    /// <summary>
    /// Высота. Тут тоже проверяем, что не отрицательная
    /// </summary>
    public double Height
    {
        get
        {
            return _height;
        }

        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Высота не может быть отрицательной.");
            }

            _height = value;
        }
    }

    /// <summary>
    /// Периметр, считается на лету по формуле 2*(ширина+высота)
    /// </summary>
    public double Perimeter
    {
        get
        {
            return 2 * (Width + Height);
        }
    }

    /// <summary>
    /// Площадь, тоже считается на лету — ширина умножить на высоту
    /// </summary>
    public double Area
    {
        get
        {
            return Width * Height;
        }
    }
}