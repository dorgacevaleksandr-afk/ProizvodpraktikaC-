using System;

namespace Practice.DataTypes
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            PrintDiamond(5);
            
            // Чтобы окно не закрывалось сразу
            Console.ReadLine(); 
        }


        static void PrintDiamond(int n)
        {
            // Проверка N должно быть нечетным и больше нуля
            if (n % 2 == 0 || n <= 0)
            {
                Console.WriteLine("Ошибка: N должно быть положительным нечетным числом.");
                return;
            }

            int mid = n / 2; // Находим середину ромба

            // Пробегаемся по всем строкам
            for (int i = 0; i < n; i++)
            {
                // Считаем, насколько далеко мы от центра (модуль разности)
                // Так удобнее, не нужно писать два разных цикла для верха и низа
                int distFromCenter = Math.Abs(mid - i);

                // Пробелы слева до первого X
                int spaces = distFromCenter;

                // Пробелы внутри между X
                int innerSpaces = (n - 2 * spaces - 2) / 2;

                // Рисуем пробелы и первый X
                Console.Write(new string(' ', spaces));
                Console.Write("X");

                // Если мы не в самом центре ромба, рисуем второй X
                if (innerSpaces >= 0)
                {
                    Console.Write(new string(' ', innerSpaces));
                    Console.Write("X");
                }

                // Переход на новую строку
                Console.WriteLine();
            }
        }
    }
}