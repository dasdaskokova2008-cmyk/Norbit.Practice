namespace Norbit.Practice
{
    /// <summary>
    /// Позиция заказа.
    /// </summary>
    public sealed record OrderItem(
        int ProductId,
        int Quantity,
        decimal UnitPrice);
}
