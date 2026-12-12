using System;
using System.Collections.Generic;

namespace Norbit.Practice
{
    /// <summary>
    /// Создаёт воспроизводимые данные интернет-магазина.
    /// </summary>
    public static class TestDataFactory
    {
        /// <summary>
        /// Создаёт категории, включая категорию без товаров.
        /// </summary>
        /// <returns>Список категорий.</returns>
        public static List<Category> CreateCategories() =>
        [
            new(1, "Периферия"),
            new(2, "Мониторы"),
            new(3, "Аудио"),
            new(4, "Кабели"),
            new(5, "Принтеры")
        ];

        /// <summary>
        /// Создаёт поставщиков магазина.
        /// </summary>
        /// <returns>Список поставщиков.</returns>
        public static List<Supplier> CreateSuppliers() =>
        [
            new(1, "Маяк", 4.8m),
            new(2, "Экран", 4.6m),
            new(3, "Волна", 4.9m),
            new(4, "Контакт", 4.5m),
            new(5, "Резерв", 4.3m)
        ];

        /// <summary>
        /// Создаёт товары с разными ценами и остатками.
        /// </summary>
        /// <returns>Список товаров.</returns>
        public static List<Product> CreateProducts()
        {
            var date = new DateTime(2026, 1, 15);

            return
            [
                new(1, "Мышь", 1, 1, 900m, 12, true, date),
                new(2, "Клавиатура", 1, 1, 1500m, 4, true, date),
                new(3, "Коврик", 1, null, 350m, 5, true, date),
                new(4, "Мышь", 1, 4, 900m, 3, true, date),
                new(5, "Веб-камера", 1, 1, 2500m, 0, true, date),
                new(6, "Монитор 24", 2, 2, 12000m, 8, true, date),
                new(7, "Монитор 27", 2, 2, 18000m, 2, true, date),
                new(8, "Монитор 32", 2, 2, 27000m, 0, false, date),
                new(9, "Монитор 34", 2, 2, 45000m, 1, true, date),
                new(10, "Монитор 49", 2, 2, 120000m, 1, true, date),
                new(11, "Наушники", 3, 3, 2100m, 7, true, date),
                new(12, "Колонки", 3, 3, 3200m, 6, true, date),
                new(13, "Микрофон", 3, 3, 1500m, 9, true, date),
                new(14, "Гарнитура", 3, 3, 1500m, 2, false, date),
                new(15, "Звуковая карта", 3, 3, 4200m, 3, true, date),
                new(16, "Кабель USB", 4, 4, 250m, 30, true, date),
                new(17, "Кабель HDMI", 4, 4, 499.99m, 16, true, date),
                new(18, "Кабель AUX", 4, 4, 250m, 0, true, date),
                new(19, "Удлинитель", 4, 4, 700m, 4, true, date),
                new(20, "Переходник", 4, null, 500m, 6, true, date)
            ];
        }

        /// <summary>
        /// Создаёт заказы с ценами на момент покупки.
        /// </summary>
        /// <returns>Список заказов.</returns>
        public static List<Order> CreateOrders() =>
        [
            new(1, 101, new DateTime(2026, 2, 1),
                [new(6, 1, 11000m), new(6, 1, 11500m), new(1, 2, 850m)]),
            new(2, 102, new DateTime(2026, 2, 2),
                [new(7, 1, 18000m), new(2, 2, 1500m), new(3, 1, 350m)]),
            new(3, 103, new DateTime(2026, 2, 3),
                [new(6, 1, 12000m), new(11, 2, 2000m), new(16, 3, 250m)]),
            new(4, 101, new DateTime(2026, 2, 4),
                [new(9, 1, 45000m), new(1, 1, 900m), new(17, 2, 450m)]),
            new(5, 104, new DateTime(2026, 2, 5),
                [new(12, 3, 3200m), new(13, 1, 1500m), new(4, 2, 900m)]),
            new(6, 105, new DateTime(2026, 2, 6),
                [new(7, 1, 17500m), new(15, 2, 4200m), new(19, 1, 700m)]),
            new(7, 102, new DateTime(2026, 2, 7),
                [new(11, 4, 2100m), new(2, 1, 1400m), new(16, 2, 250m)]),
            new(8, 106, new DateTime(2026, 2, 8),
                [new(8, 1, 26000m), new(5, 1, 2300m), new(18, 2, 250m)])
        ];
    }
}
