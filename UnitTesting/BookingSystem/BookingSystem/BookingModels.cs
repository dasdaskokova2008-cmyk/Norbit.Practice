using System;

namespace Norbit.Practice
{
    /// <summary>Результат попытки бронирования.</summary>
    public enum BookingStatus
    {
        Confirmed,
        PaymentFailed
    }

    /// <summary>Данные, которые передаёт покупатель.</summary>
    public sealed record BookingRequest(
        int EventId,
        string CustomerEmail,
        int SeatsCount,
        decimal PricePerSeat);

    /// <summary>Сохранённый результат бронирования.</summary>
    public sealed record Booking(
        Guid Id,
        int EventId,
        string CustomerEmail,
        int SeatsCount,
        decimal TotalAmount,
        DateTimeOffset CreatedAt,
        BookingStatus Status);
}
