using System;

namespace Norbit.Practice
{
    /// <summary>
    /// Представляет товарную позицию заказа.
    /// </summary>
    public sealed class OrderItem
    {
        public string Name { get; }
        public decimal Price { get; }
        public int Quantity { get; }

        /// <summary>Создаёт позицию с проверенными данными.</summary>
        /// <param name="name">Наименование товара.</param>
        /// <param name="price">Цена одной единицы в рублях.</param>
        /// <param name="quantity">Количество единиц.</param>
        /// <exception cref="ArgumentException">Некорректные данные товара.</exception>
        public OrderItem(string name, decimal price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Введите название товара.", nameof(name));
            }

            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price), "Цена не может быть отрицательной.");
            }

            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Количество должно быть положительным.");
            }

            Name = name.Trim();
            Price = price;
            Quantity = quantity;
        }
    }
}
