using System;

namespace Norbit.Practice
{
    /// <summary>
    /// Вход в консольное приложение.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Читает параметры прямоугольника и выводит его характеристики.
        /// </summary>
        public static void Main()
        {
            try
            {
                Rectangle rectangle = ReadRectangle();

                Console.WriteLine();
                Console.WriteLine("Информация о прямоугольнике:");

                Console.WriteLine(
                    $"Координаты: ({rectangle.X}, {rectangle.Y})");

                Console.WriteLine($"Ширина: {rectangle.Width}");
                Console.WriteLine($"Высота: {rectangle.Height}");
                Console.WriteLine($"Периметр: {rectangle.Perimeter}");
                Console.WriteLine($"Площадь: {rectangle.Area}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка валидации: {ex.Message}");
            }
        }

        /// <summary>
        /// Считывает координаты и размеры прямоугольника с консоли.
        /// </summary>
        /// <returns>Прямоугольник с введёнными координатами и размерами.</returns>
        /// <exception cref="ArgumentException">
        /// Введённое значение не является целым неотрицательным числом.
        /// </exception>
        private static Rectangle ReadRectangle()
        {
            int x = ReadNonNegativeNumber("Введите координату X: ");
            int y = ReadNonNegativeNumber("Введите координату Y: ");
            int width = ReadNonNegativeNumber("Введите ширину прямоугольника: ");
            int height = ReadNonNegativeNumber("Введите высоту прямоугольника: ");

            return new Rectangle(x, y, width, height);
        }

        /// <summary>
        /// Считывает целое неотрицательное число с консоли.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Введенное неотрицательное число.</returns>
        /// <exception cref="ArgumentException">
        /// Введенное значение не является целым неотрицательным числом.
        /// </exception>
        private static int ReadNonNegativeNumber(string message)
        {
            Console.Write(message);

            if (!int.TryParse(Console.ReadLine(), out int number)
                || number < 0)
            {
                throw new ArgumentException(
                    "Введите целое неотрицательное число.");
            }

            return number;
        }
    }
}
