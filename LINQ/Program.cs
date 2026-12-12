using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Norbit.Practice
{
    /// <summary>Консольная аналитика интернет-магазина.</summary>
    public class Program
    {
        private const int PageSize = 5;
        private static readonly List<Category> s_categories = TestDataFactory.CreateCategories();
        private static readonly List<Supplier> s_suppliers = TestDataFactory.CreateSuppliers();
        private static readonly List<Product> s_products = TestDataFactory.CreateProducts();
        private static readonly List<Order> s_orders = TestDataFactory.CreateOrders();

        /// <summary>Открывает меню каталога, склада и отчётов.</summary>
        public static void Main()
        {
            var report = GetReport();
            // Отложенный запрос видит изменения копии, а снимок сохраняет 18 товаров.
            var copy = new List<Product>(s_products);
            var active = copy.Where(product => product.IsActive);
            var snapshot = active.ToList();
            if (snapshot.Count > 0)
            {
                copy.Remove(snapshot.First());
            }

            // На тестовых данных после удаления результат равен 17, размер снимка — 18.
            System.Diagnostics.Debug.Assert(active.Count() == Math.Max(0, snapshot.Count - 1));
            Product? expensive = s_products.FirstOrDefault(product => product.Price > 100_000m);
            System.Diagnostics.Debug.WriteLine(expensive?.Name ?? "Нет товаров дороже 100 000 рублей.");
            while (true)
            {
                Console.WriteLine("""

                    ИНТЕРНЕТ-МАГАЗИН
                    ──────────────────────────────────────
                    1   Подобрать товар по цене
                    2   Выбрать товар и проверить остаток
                    3   Найти товар по названию
                    4   Открыть категорию
                    5   Остатки по категориям
                    6   Топ-5 по выручке
                    7   Сводка по магазину
                    8   Ценовые диапазоны

                    0   Выход
                    """);
                Console.Write("Выберите действие: ");
                string? choice = Console.ReadLine()?.Trim();
                if (choice is null or "0")
                {
                    return;
                }

                try
                {
                    string result = choice switch
                    {
                        "1" => SelectByPrice(),
                        "2" => SelectFromStock(),
                        "3" => SearchByName(),
                        "4" => SelectCategory(),
                        "5" => FormatCategories(report),
                        "6" => FormatSales(report),
                        "7" => FormatSummary(report),
                        "8" => FormatPriceGroups(),
                        _ => "Введите номер от 0 до 8."
                    };
                    Console.WriteLine(result);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка ввода: {ex.Message}");
                }
            }
        }

        /// <summary>Формирует отчёт для выбранных фильтров и страницы.</summary>
        private static StoreAnalyticsReport GetReport(
            decimal? min = null, decimal? max = null, int? categoryId = null,
            string? search = null, int page = 1) =>
            StoreAnalyticsService.BuildReport(s_categories, s_suppliers, s_products, s_orders,
                min, max, categoryId, search, page, PageSize);

        /// <summary>Запрашивает только две границы цены до НДС.</summary>
        private static string SelectByPrice()
        {
            Console.WriteLine("\nЦена без НДС. Enter — пропустить границу.");
            decimal? min = ReadPrice("Минимальная цена: ");
            decimal? max = ReadPrice("Максимальная цена: ");
            return BrowseCatalog(min, max);
        }

        /// <summary>Ищет доступные товары по части названия.</summary>
        private static string SearchByName()
        {
            Console.Write("Название или его часть: ");
            string? term = Console.ReadLine()?.Trim();
            return string.IsNullOrEmpty(term) ? "" : BrowseCatalog(search: term);
        }

        /// <summary>Выводит категории и открывает выбранную.</summary>
        private static string SelectCategory()
        {
            foreach (var category in s_categories)
            {
                Console.WriteLine($"{category.Id}   {category.Name}");
            }

            int? id = ReadPositiveNumber("Номер категории или Enter для возврата: ");
            if (id is null)
            {
                return "";
            }

            return s_categories.Any(c => c.Id == id)
                ? BrowseCatalog(categoryId: id)
                : "Категория не найдена.";
        }

        /// <summary>Показывает каталог по пять товаров и открывает карточку по коду.</summary>
        private static string BrowseCatalog(
            decimal? min = null, decimal? max = null, int? categoryId = null, string? search = null)
        {
            int page = 1;
            var rows = GetReport(min, max, categoryId, search).CatalogPage;
            if (rows.Count == 0)
            {
                return "По этим условиям нет товаров в продаже.";
            }

            while (true)
            {
                Console.WriteLine($"\nВ ПРОДАЖЕ   /   Страница {page}");
                Console.WriteLine("Код  Товар                   Цена без НДС    Остаток");
                foreach (var row in rows)
                {
                    var product = s_products.Single(p => p.Id == row.Id);
                    Console.WriteLine($"{row.Id,3}  {row.Name,-22} {row.Price,12:N2} ₽    {product.StockQuantity} шт.");
                }

                Console.Write("Код товара · + вперёд · - назад · Enter в меню: ");
                string? input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input) || input == "0")
                {
                    return "";
                }

                if (input is "+" or "-")
                {
                    int next = input == "+" ? page + 1 : page - 1;
                    if (next < 1)
                    {
                        Console.WriteLine("Это первая страница.");
                        continue;
                    }

                    var nextRows = GetReport(min, max, categoryId, search, next).CatalogPage;
                    if (nextRows.Count == 0)
                    {
                        Console.WriteLine("Это последняя страница.");
                        continue;
                    }

                    page = next;
                    rows = nextRows;
                    continue;
                }

                if (int.TryParse(input, out int id) && rows.Any(row => row.Id == id))
                {
                    Console.WriteLine(FormatProduct(s_products.Single(p => p.Id == id)));
                    Console.Write("Enter — вернуться к списку ");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Укажите код товара с текущей страницы.");
                }
            }
        }

        /// <summary>Даёт доступ ко всем складским позициям, включая снятые с продажи.</summary>
        private static string SelectFromStock()
        {
            Console.WriteLine("\nСКЛАД   /   Все товары");
            Console.WriteLine("Код  Товар                    Остаток   Продажа");
            foreach (var product in s_products.OrderBy(p => p.Id))
            {
                string status = product.IsActive ? "Включена" : "Отключена";
                Console.WriteLine($"{product.Id,3}  {product.Name,-22} {product.StockQuantity,4} шт.   {status}");
            }

            int? id = ReadPositiveNumber("Код товара или Enter для возврата: ");
            if (id is null)
            {
                return "";
            }

            var selected = s_products.SingleOrDefault(p => p.Id == id);
            return selected is null ? "Товар с таким кодом не найден." : FormatProduct(selected);
        }

        /// <summary>Показывает поставщика, цены, доступность и продажи конкретного товара.</summary>
        private static string FormatProduct(Product product)
        {
            var category = s_categories.SingleOrDefault(c => c.Id == product.CategoryId);
            var supplier = s_suppliers.SingleOrDefault(s => s.Id == product.SupplierId);
            var lines = s_orders.SelectMany(order => order.Items).Where(i => i.ProductId == product.Id);
            decimal priceWithTax = decimal.Round(product.Price * 1.2m, 2, MidpointRounding.AwayFromZero);
            string status = !product.IsActive ? "Снят с продажи"
                : product.StockQuantity == 0 ? "Временно закончился" : "Можно купить";

            return $"""

                {product.Name}   /   №{product.Id}
                ──────────────────────────────────────
                Категория       {category?.Name ?? "Неизвестная категория"}
                Поставщик       {supplier?.Name ?? "Не указан"}
                Цена без НДС    {product.Price:N2} ₽
                С НДС 20%       {priceWithTax:N2} ₽
                На складе       {product.StockQuantity} шт.
                Статус          {status}
                Продано         {lines.Sum(i => i.Quantity)} шт.
                Выручка         {lines.Sum(i => i.Quantity * i.UnitPrice):N2} ₽
                """;
        }

        /// <summary>Формирует общую сводку без фильтров.</summary>
        private static string FormatSummary(StoreAnalyticsReport report) => $"""

            СВОДКА ПО МАГАЗИНУ
            Всего товаров                   {report.TotalProducts}
            Продажа включена                {report.ActiveProducts}
            Снято с продажи                 {report.TotalProducts - report.ActiveProducts}
            Нулевой остаток                 {report.OutOfStockProducts}
            Можно купить сейчас             {CountAvailableProducts()}
            Стоимость запасов               {report.TotalStockValue:N2} ₽
            Средняя цена активных товаров   {FormatPrice(report.AverageActiveProductPrice)}
            """;

        /// <summary>Формирует отчёт по всем категориям, включая пустые.</summary>
        private static string FormatCategories(StoreAnalyticsReport report)
        {
            var text = new StringBuilder("\nОСТАТКИ ПО КАТЕГОРИЯМ\n");
            foreach (var row in report.Categories)
            {
                text.AppendLine($"\n{row.CategoryName}   /   {row.TotalStockQuantity} шт. на {row.TotalStockValue:N2} ₽");
                text.AppendLine($"Товаров: {row.ProductCount} · активных: {row.ActiveProductCount} · с остатком: {row.InStockProductCount}");
                text.AppendLine($"Цены: от {FormatPrice(row.MinPrice)} до {FormatPrice(row.MaxPrice)} · средняя {FormatPrice(row.AveragePrice)}");
            }

            return text.ToString();
        }

        /// <summary>Показывает пять товаров с наибольшей выручкой.</summary>
        private static string FormatSales(StoreAnalyticsReport report)
        {
            var text = new StringBuilder("\nТОП-5 ПО ВЫРУЧКЕ\n");
            foreach (var row in report.TopSellingProducts)
            {
                text.AppendLine($"{row.ProductName,-19} {row.TotalQuantity} шт.   Заказов: {row.OrdersCount}   {row.Revenue,12:N2} ₽");
            }

            return text.ToString();
        }

        /// <summary>Группирует товары по категории и цене с шагом 500 рублей.</summary>
        private static string FormatPriceGroups()
        {
            var text = new StringBuilder();
            const decimal PriceStep = 500m;
            var priceGroups = s_products
                .GroupBy(product => new
                {
                    product.CategoryId,
                    LowerBound = decimal.Floor(product.Price / PriceStep) * PriceStep
                })
                .OrderBy(group => group.Key.CategoryId)
                .ThenBy(group => group.Key.LowerBound);

            text.AppendLine("\nЦеновые диапазоны по категориям, руб.");
            foreach (var group in priceGroups)
            {
                Category category = s_categories.Single(item => item.Id == group.Key.CategoryId);
                decimal lower = group.Key.LowerBound;
                text.AppendLine($"{category.Name} [{lower}; {lower + PriceStep}) — {group.Count()} шт.");
            }

            return text.ToString();
        }

        /// <summary>Подсчитывает доступные товары и демонстрирует выполнение запросов в памяти.</summary>
        private static int CountAvailableProducts()
        {
            // На учебных данных Any для нулевого остатка и All для цен дают true.
            // FirstOrDefault для цены выше 100 000 руб. возвращает «Монитор 49».
            // AsQueryable над списком выполняет запрос в памяти без обращения к SQL.
            IQueryable<Product> active = s_products.AsQueryable().Where(product => product.IsActive);
            // AsEnumerable переключает дальнейшие операции на LINQ to Objects.
            var available = active.AsEnumerable().Where(product => product.StockQuantity > 0);
            return available.Count();
        }

        /// <summary>
        /// Читает необязательную границу цены с точкой или запятой.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Цена или null при пустом вводе.</returns>
        /// <exception cref="ArgumentException">Некорректная цена.</exception>
        private static decimal? ReadPrice(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                return null;
            }

            if (!decimal.TryParse(input.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out decimal price))
            {
                throw new ArgumentException("Введите неотрицательную цену, например 499,99.");
            }

            return price;
        }

        /// <summary>
        /// Читает необязательное положительное число.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Число или null при пустом вводе.</returns>
        /// <exception cref="ArgumentException">Введено недопустимое число.</exception>
        private static int? ReadPositiveNumber(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }

            if (!int.TryParse(input, out int number) || number <= 0)
            {
                throw new ArgumentException("Введите целое число больше нуля.");
            }

            return number;
        }

        /// <summary>
        /// Форматирует цену для консоли.
        /// </summary>
        /// <param name="price">Цена или null при отсутствии товаров.</param>
        /// <returns>Сумма в рублях или прочерк.</returns>
        private static string FormatPrice(decimal? price) =>
            price.HasValue ? $"{price.Value:F2} руб." : "—";
    }
}
