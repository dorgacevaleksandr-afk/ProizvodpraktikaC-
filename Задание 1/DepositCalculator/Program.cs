using System.Globalization;
using System.Text;

namespace Practice.DataTypes
{
    /// <summary>
    /// Содержит методы для расчета вкладов.
    /// </summary>
    public static class DepositCalculator
    {
        /// <summary>
        /// Формирует строку с расчетом сложных процентов по годам.
        /// </summary>
        /// <param name="initialDeposit">Начальный вклад.</param>
        /// <param name="years">Количество лет.</param>
        /// <param name="interestRate">Годовая процентная ставка.</param>
        /// <returns>Строка с суммой накоплений за каждый год.</returns>
        public static string CalculateCompoundInterest(double initialDeposit, int years, double interestRate)
        {
            // Отчет по годам.
            var result = new StringBuilder();

            // Текущая сумма, начинаем с изначального вклада.
            double currentSum = initialDeposit;

            for (int year = 1; year <= years; year++)
            {
                // Каждый год сумма растет на процент.
                // Делим на 100, потому что interestRate в процентах, а не в долях.
                currentSum = currentSum * (1 + interestRate / 100);

                // Добавляем строчку в отчет, F2 значит 2 знака после запятой.
                // InvariantCulture нужен, чтобы разделителем всегда была точка.
                result.AppendLine($"Год {year}: {currentSum.ToString("F2", CultureInfo.InvariantCulture)} руб.");
            }

            // TrimEnd убирает лишний перенос строки в конце.
            return result.ToString().TrimEnd();
        }
    }

    /// <summary>
    /// Точка входа программы.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Запускает расчет вклада и выводит результат на экран.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            // Кладем 1000 рублей на 3 года под 10% годовых.
            string report = DepositCalculator.CalculateCompoundInterest(1000, 3, 10);
            Console.WriteLine(report);
        }
    }
}
