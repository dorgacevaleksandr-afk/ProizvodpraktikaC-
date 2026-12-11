using System;
using System.Text;
namespace Practice.DataTypes
{
    public static class DepositCalculator
    {
       
        public static string CalculateCompoundInterest(double initialDeposit, int years, double interestRate)
        {
            var result = new StringBuilder(); //  отчёт по годам
            double currentSum = initialDeposit; // текущая сумма, начинаем с изначального вклада

            for (int year = 1; year <= years; year++)
            {
                // каждый год сумма растёт на процент
                // делим на 100 потому что interestRate в процентах, а не в долях
                currentSum = currentSum * (1 + interestRate / 100);
                // добавляем строчку в отчёт, F2 значит 2 знака после запятой
                result.AppendLine($"Год {year}: {currentSum:F2} руб.");
            }

            // TrimEnd убирает лишний перенос строки в конце
            return result.ToString().TrimEnd();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // кладём 1000 рублей на 3 года под 10% годовых
            string report = DepositCalculator.CalculateCompoundInterest(1000, 3, 10);
            Console.WriteLine(report);
        }
    }
}