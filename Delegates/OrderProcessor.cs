using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Norbit.Practice
{
    /// <summary>Обрабатывает заказ по переданным правилам расчёта.</summary>
    public sealed class OrderProcessor
    {
        /// <summary>Возникает после успешного расчёта заказа.</summary>
        public event EventHandler<OrderProcessedEventArgs>? OrderProcessed;

        /// <summary>Рассчитывает стоимость заказа и уведомляет подписчиков.</summary>
        /// <param name="orderId">Положительный номер заказа.</param>
        /// <param name="items">Последовательность товарных позиций.</param>
        /// <param name="shouldProcess">Правило отбора товаров.</param>
        /// <param name="transformPrice">Преобразование цены единицы товара.</param>
        /// <param name="calculateItemTotal">Расчёт стоимости позиции.</param>
        /// <param name="log">Необязательный обработчик записей журнала.</param>
        /// <returns>Сумма всех учтённых позиций.</returns>
        /// <exception cref="ArgumentNullException">Отсутствует обязательный аргумент или товар.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Недопустимый номер заказа или стоимость.</exception>
        public decimal Process(
            int orderId,
            IEnumerable<OrderItem> items,
            Predicate<OrderItem> shouldProcess,
            Func<decimal, decimal> transformPrice,
            ItemTotalCalculator calculateItemTotal,
            Action<string>? log = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(orderId);
            ArgumentNullException.ThrowIfNull(items);
            ArgumentNullException.ThrowIfNull(shouldProcess);
            ArgumentNullException.ThrowIfNull(transformPrice);
            ArgumentNullException.ThrowIfNull(calculateItemTotal);

            decimal total = 0m;
            int processedItemsCount = 0;
            log?.Invoke($"Начало обработки заказа №{orderId}.");

            foreach (OrderItem item in items)
            {
                ArgumentNullException.ThrowIfNull(item);
                if (!shouldProcess(item))
                {
                    log?.Invoke($"Товар «{item.Name}» исключён из расчёта.");
                    continue;
                }

                decimal unitPrice = transformPrice(item.Price);
                ArgumentOutOfRangeException.ThrowIfNegative(unitPrice);
                log?.Invoke($"Цена «{item.Name}»: {item.Price:F2} → {unitPrice:F2} руб.");

                decimal itemTotal = calculateItemTotal(item, unitPrice);
                ArgumentOutOfRangeException.ThrowIfNegative(itemTotal);
                total += itemTotal;
                processedItemsCount++;
                log?.Invoke($"Стоимость позиции «{item.Name}»: {itemTotal:F2} руб.");
            }

            log?.Invoke($"Обработка заказа №{orderId} завершена.");
            var result = new OrderProcessedEventArgs(
                orderId, total, processedItemsCount, DateTimeOffset.Now);

            OnOrderProcessed(result);
            return total;
        }

        /// <summary>Вызывает подписчиков независимо и записывает их ошибки в диагностику.</summary>
        /// <param name="e">Результаты обработки заказа.</param>
        private void OnOrderProcessed(OrderProcessedEventArgs e)
        {
            var handlers = OrderProcessed;
            if (handlers is null)
            {
                return;
            }

            foreach (EventHandler<OrderProcessedEventArgs> handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(this, e);
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Ошибка подписчика {handler.Method.Name}: {ex}");
                }
            }
        }
    }
}
