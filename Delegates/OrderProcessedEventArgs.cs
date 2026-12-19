using System;

namespace Norbit.Practice
{
    /// <summary>Передаёт подписчикам результаты обработки заказа.</summary>
    public sealed class OrderProcessedEventArgs : EventArgs
    {
        public int OrderId { get; }
        public decimal Total { get; }
        public int ProcessedItemsCount { get; }
        public DateTimeOffset ProcessedAt { get; }

        /// <summary>Сохраняет результаты завершённого расчёта.</summary>
        /// <param name="orderId">Номер заказа.</param>
        /// <param name="total">Сумма к оплате.</param>
        /// <param name="processedItemsCount">Число учтённых позиций.</param>
        /// <param name="processedAt">Время завершения обработки.</param>
        public OrderProcessedEventArgs(
            int orderId, decimal total, int processedItemsCount, DateTimeOffset processedAt)
        {
            OrderId = orderId;
            Total = total;
            ProcessedItemsCount = processedItemsCount;
            ProcessedAt = processedAt;
        }
    }
}
