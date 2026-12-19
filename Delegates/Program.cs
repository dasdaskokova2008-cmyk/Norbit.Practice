using System;
using System.Collections.Generic;
using System.Globalization;

namespace Norbit.Practice
{
    /// <summary>Вход в консольное приложение интернет-магазина.</summary>
    public class Program
    {
        /// <summary>Считывает заказ, задаёт правила обработки и выводит результат.</summary>
        public static void Main()
        {
            try
            {
                int orderId = ReadPositiveNumber("Введите номер заказа: ");
                int count = ReadPositiveNumber("Введите количество товарных позиций: ");
                var items = new List<OrderItem>();

                for (int index = 0; index < count; index++)
                {
                    Console.WriteLine($"\nТовар №{index + 1}");
                    Console.Write("Название: ");
                    string name = Console.ReadLine() ?? string.Empty;
                    decimal price = ReadDecimal("Цена за единицу, руб.: ");
                    int quantity = ReadPositiveNumber("Количество, шт.: ");
                    items.Add(new OrderItem(name, price, quantity));
                }

                decimal discount = ReadDecimal("Скидка на заказ, %: ");
                if (discount < 0 || discount > 100)
                {
                    throw new ArgumentException("Скидка должна быть от 0 до 100 %.");
                }

                Predicate<OrderItem> shouldProcess = static item => item.Price > 0;

                Func<decimal, decimal> transformPrice = price =>
                    decimal.Round(price * (1m - discount / 100m), 2, MidpointRounding.AwayFromZero);

                ItemTotalCalculator calculateItemTotal =
                    static (item, unitPrice) => unitPrice * item.Quantity;

                var journal = new List<string>();
                Action<string> log = journal.Add;
                log += Console.WriteLine;

                var processor = new OrderProcessor();
                EventHandler<OrderProcessedEventArgs> notification =
                    static (_, e) => Console.WriteLine($"Заказ №{e.OrderId} обработан.");

                EventHandler<OrderProcessedEventArgs> statistics =
                    static (_, e) => Console.WriteLine(
                        $"Учтено позиций: {e.ProcessedItemsCount}. Время: {e.ProcessedAt:dd.MM.yyyy HH:mm:ss}");

                processor.OrderProcessed += notification;
                processor.OrderProcessed += statistics;

                decimal total;
                try
                {
                    Console.WriteLine("\nЖурнал заказа");
                    total = processor.Process(
                        orderId, items, shouldProcess, transformPrice, calculateItemTotal, log);
                }
                finally
                {
                    processor.OrderProcessed -= notification;
                    processor.OrderProcessed -= statistics;
                }

                Console.WriteLine($"Записей в журнале: {journal.Count}");
                Console.WriteLine($"Итого к оплате: {total:F2} руб.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка ввода: {ex.Message}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Сумма заказа слишком велика для расчёта.");
            }
        }

        /// <summary>Считывает положительное целое число.</summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Проверенное число.</returns>
        private static int ReadPositiveNumber(string message)
        {
            Console.Write(message);
            if (!int.TryParse(Console.ReadLine(), out int number) || number <= 0)
            {
                throw new ArgumentException("Введите целое число больше нуля.");
            }

            return number;
        }

        /// <summary>Считывает десятичное число с точкой или запятой.</summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Введённое число.</returns>
        private static decimal ReadDecimal(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine()?.Trim().Replace(',', '.');
            const NumberStyles Styles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
            if (!decimal.TryParse(input, Styles, CultureInfo.InvariantCulture, out decimal number))
            {
                throw new ArgumentException("Введите число, например 125,50.");
            }

            return number;
        }
    }
}
