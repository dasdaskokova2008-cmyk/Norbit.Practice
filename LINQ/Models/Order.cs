using System;
using System.Collections.Generic;

namespace Norbit.Practice
{
    /// <summary>
    /// Заказ покупателя.
    /// </summary>
    public sealed record Order(
        int Id,
        int CustomerId,
        DateTime CreatedAt,
        IReadOnlyList<OrderItem> Items);
}
