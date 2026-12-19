namespace Norbit.Practice
{
    /// <summary>Рассчитывает стоимость одной позиции заказа.</summary>
    /// <param name="item">Исходная товарная позиция.</param>
    /// <param name="transformedUnitPrice">Цена единицы после преобразования.</param>
    /// <returns>Стоимость всей позиции.</returns>
    public delegate decimal ItemTotalCalculator(
        OrderItem item,
        decimal transformedUnitPrice);
}
