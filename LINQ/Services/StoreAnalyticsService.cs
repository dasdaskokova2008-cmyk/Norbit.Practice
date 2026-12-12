using System;
using System.Collections.Generic;
using System.Linq;

namespace Norbit.Practice
{
    /// <summary>
    /// Формирует каталог и отчёты интернет-магазина.
    /// </summary>
    public static class StoreAnalyticsService
    {
        /// <summary>
        /// Рассчитывает показатели всего магазина и выбранную страницу каталога.
        /// </summary>
        /// <param name="categories">Категории товаров.</param>
        /// <param name="suppliers">Поставщики.</param>
        /// <param name="products">Товары магазина.</param>
        /// <param name="orders">Заказы покупателей.</param>
        /// <param name="minPrice">Нижняя граница цены включительно.</param>
        /// <param name="maxPrice">Верхняя граница цены включительно.</param>
        /// <param name="categoryId">Код категории или null для всех категорий.</param>
        /// <param name="searchText">Фрагмент названия товара.</param>
        /// <param name="pageNumber">Номер страницы, начиная с единицы.</param>
        /// <param name="pageSize">Количество товаров на странице.</param>
        /// <returns>Отчёт с показателями, каталогом, остатками и продажами.</returns>
        /// <exception cref="ArgumentNullException">Источник данных равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Неверные параметры страницы.</exception>
        /// <exception cref="ArgumentException">Некорректные цены, остатки или позиции.</exception>
        public static StoreAnalyticsReport BuildReport(
            IEnumerable<Category> categories,
            IEnumerable<Supplier> suppliers,
            IEnumerable<Product> products,
            IEnumerable<Order> orders,
            decimal? minPrice,
            decimal? maxPrice,
            int? categoryId,
            string? searchText,
            int pageNumber,
            int pageSize)
        {
            ArgumentNullException.ThrowIfNull(categories);
            ArgumentNullException.ThrowIfNull(suppliers);
            ArgumentNullException.ThrowIfNull(products);
            ArgumentNullException.ThrowIfNull(orders);

            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageNumber);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

            if (minPrice > maxPrice)
            {
                throw new ArgumentException("Минимальная цена превышает максимальную.");
            }

            // Товары и категории нужны в нескольких запросах. Одноразовые источники
            // сохраняем один раз, а готовые списки и массивы используем напрямую.
            products = products as IReadOnlyList<Product> ?? products.ToArray();
            categories = categories as IReadOnlyList<Category> ?? categories.ToArray();

            bool validPrices = products.All(product => product.Price >= 0);
            if (!validPrices)
            {
                throw new ArgumentException("Цена товара не может быть отрицательной.", nameof(products));
            }

            if (products.Any(product => product.StockQuantity < 0))
            {
                throw new ArgumentException("Остаток товара не может быть отрицательным.", nameof(products));
            }

            // Select вернул бы последовательность списков. SelectMany выдаёт
            // отдельные позиции и сохраняет для каждой данные её заказа.
            var lines = orders.SelectMany(
                order => order.Items,
                (order, item) => new
                {
                    OrderId = order.Id,
                    OrderDate = order.CreatedAt,
                    item.ProductId,
                    item.Quantity,
                    item.UnitPrice
                }).ToArray();

            var invalidLine = lines.FirstOrDefault(line =>
                line.Quantity <= 0 || line.UnitPrice < 0);

            if (invalidLine is not null)
            {
                throw new ArgumentException(
                    $"Заказ №{invalidLine.OrderId}, товар №{invalidLine.ProductId}. " +
                    "Количество должно быть положительным, цена не может быть отрицательной.",
                    nameof(orders));
            }

            IEnumerable<Product> filteredProducts = products;
            filteredProducts = filteredProducts.Where(product => product.IsActive);

            if (minPrice.HasValue)
            {
                filteredProducts = filteredProducts.Where(product => product.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                filteredProducts = filteredProducts.Where(product => product.Price <= maxPrice.Value);
            }

            if (categoryId.HasValue)
            {
                filteredProducts = filteredProducts.Where(product => product.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string term = searchText.Trim();
                filteredProducts = filteredProducts.Where(product =>
                    product.Name.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            filteredProducts = filteredProducts.Where(product => product.StockQuantity > 0);

            var catalog =
                from product in filteredProducts
                join category in categories on product.CategoryId equals category.Id into categoryGroup
                from category in categoryGroup.DefaultIfEmpty()
                join supplier in suppliers on product.SupplierId equals (int?)supplier.Id into supplierGroup
                from supplier in supplierGroup.DefaultIfEmpty()
                select new ProductCatalogItem(
                    product.Id,
                    product.Name,
                    category?.Name ?? "Неизвестная категория",
                    supplier?.Name ?? "Не указан",
                    product.Price,
                    decimal.Round(product.Price * 1.2m, 2, MidpointRounding.AwayFromZero),
                    product.StockQuantity switch
                    {
                        0 => "Нет в наличии",
                        <= 5 => "Мало осталось",
                        _ => "В наличии"
                    },
                    product.IsActive);

            // OrderBy задаёт порядок до разбиения на страницы. При совпадении цены
            // и названия уникальный Id однозначно определяет место каждого товара.
            // Ранний ToList создал бы лишний список для товаров вне нужной страницы.
            long offset = (long)(pageNumber - 1) * pageSize;
            List<ProductCatalogItem> page = offset > int.MaxValue
                ? []
                : catalog.OrderBy(item => item.Price)
                    .ThenBy(item => item.Name)
                    .ThenBy(item => item.Id)
                    .Skip((int)offset)
                    .Take(pageSize)
                    .ToList();

            var salesLines = lines.Select(line => new
            {
                line.OrderId,
                line.OrderDate,
                line.ProductId,
                line.Quantity,
                line.UnitPrice,
                LineTotal = line.Quantity * line.UnitPrice
            });

            // Внутренний Join оставляет только совпавшие пары. Для товара
            // без продаж нет строк заказа, поэтому он не попадёт в рейтинг.
            var topSellingProducts = salesLines
                .Join(products, line => line.ProductId, product => product.Id,
                    (line, product) => new { Line = line, Product = product })
                .GroupBy(row => new { row.Product.Id, row.Product.Name })
                .Select(group => new ProductSalesReport(
                    group.Key.Id,
                    group.Key.Name,
                    group.Sum(row => row.Line.Quantity),
                    // Distinct учитывает заказ один раз, даже если товар в нём повторяется.
                    group.Select(row => row.Line.OrderId).Distinct().Count(),
                    group.Sum(row => row.Line.LineTotal)))
                .OrderByDescending(row => row.Revenue)
                .ThenByDescending(row => row.TotalQuantity)
                .ThenBy(row => row.ProductName)
                .ThenBy(row => row.ProductId)
                .Take(5)
                .ToList();

            bool hasEmptyStock = products.Any(product => product.StockQuantity == 0);
            var activeProducts = products.Where(product => product.IsActive);

            return new StoreAnalyticsReport(
                products.Count(),
                activeProducts.Count(),
                hasEmptyStock ? products.Count(product => product.StockQuantity == 0) : 0,
                products.Sum(product => product.Price * product.StockQuantity),
                activeProducts.Average(product => (decimal?)product.Price),
                page,
                BuildCategoryReports(categories, products),
                topSellingProducts);
        }

        /// <summary>
        /// Рассчитывает остатки по всем категориям, включая пустые.
        /// </summary>
        /// <param name="categories">Все категории.</param>
        /// <param name="products">Все товары до фильтрации.</param>
        /// <returns>Отчёты в алфавитном порядке.</returns>
        private static List<CategoryStockReport> BuildCategoryReports(
            IEnumerable<Category> categories, IEnumerable<Product> products)
        {
            return categories.GroupJoin(products,
                category => category.Id,
                product => product.CategoryId,
                (category, group) => new CategoryStockReport(
                    category.Name,
                    group.Count(),
                    group.Count(product => product.IsActive),
                    group.Count(product => product.StockQuantity > 0),
                    group.Sum(product => product.StockQuantity),
                    group.Sum(product => product.Price * product.StockQuantity),
                    group.Average(product => (decimal?)product.Price),
                    group.Min(product => (decimal?)product.Price),
                    group.Max(product => (decimal?)product.Price)))
                .OrderBy(row => row.CategoryName)
                .ToList();
        }
    }
}
