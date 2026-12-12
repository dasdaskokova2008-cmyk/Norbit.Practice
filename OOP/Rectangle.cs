using System;

namespace Norbit.Practice
{
    /// <summary>
    /// Представляет прямоугольник с заданными координатами и размерами.
    /// </summary>
    public class Rectangle
    {
        public int X { get; }
        public int Y { get; }
        public int Width { get; }
        public int Height { get; }

        public long Perimeter => CalculatePerimeter();
        public long Area => CalculateArea();

        /// <summary>
        /// Создает прямоугольник с заданными координатами и размерами.
        /// </summary>
        /// <param name="x">Координата X левого верхнего угла.</param>
        /// <param name="y">Координата Y левого верхнего угла.</param>
        /// <param name="width">Ширина прямоугольника.</param>
        /// <param name="height">Высота прямоугольника.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Координаты или размеры прямоугольника отрицательные.
        /// </exception>
        public Rectangle(int x, int y, int width, int height)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(x);
            ArgumentOutOfRangeException.ThrowIfNegative(y);
            ArgumentOutOfRangeException.ThrowIfNegative(width);
            ArgumentOutOfRangeException.ThrowIfNegative(height);

            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        /// <summary>
        /// Вычисляет периметр прямоугольника.
        /// </summary>
        /// <returns>Сумма длин четырёх сторон.</returns>
        private long CalculatePerimeter()
        {
            return 2 * ((long)Width + Height);
        }

        /// <summary>
        /// Вычисляет площадь прямоугольника.
        /// </summary>
        /// <returns>Произведение ширины и высоты.</returns>
        private long CalculateArea()
        {
            return (long)Width * Height;
        }
    }
}
