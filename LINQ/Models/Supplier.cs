namespace Norbit.Practice
{
    /// <summary>
    /// Поставщик товаров.
    /// </summary>
    public sealed record Supplier(
        int Id,
        string Name,
        decimal Rating);
}
