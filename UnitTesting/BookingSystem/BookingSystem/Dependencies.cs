using System;

namespace Norbit.Practice
{
    /// <summary>Предоставляет сведения о мероприятиях и управляет местами.</summary>
    public interface IEventRepository
    {
        /// <summary>Проверяет существование мероприятия.</summary>
        bool Exists(int eventId);

        /// <summary>Возвращает число свободных мест.</summary>
        int GetAvailableSeats(int eventId);

        /// <summary>Резервирует места для покупателя.</summary>
        void ReserveSeats(int eventId, int seatsCount);

        /// <summary>Возвращает зарезервированные места в продажу.</summary>
        void ReleaseSeats(int eventId, int seatsCount);
    }

    /// <summary>Хранит результаты бронирования.</summary>
    public interface IBookingRepository
    {
        /// <summary>Сохраняет бронирование с его итоговым статусом.</summary>
        void Save(Booking booking);
    }

    /// <summary>Выполняет оплату бронирования.</summary>
    public interface IPaymentService
    {
        /// <summary>Возвращает true при успешном списании и false при отказе.</summary>
        bool Charge(string customerEmail, decimal amount);
    }

    /// <summary>Предоставляет время создания бронирования.</summary>
    public interface IClock
    {
        DateTimeOffset UtcNow { get; }
    }

    /// <summary>Выдаёт идентификаторы бронирований.</summary>
    public interface IBookingIdGenerator
    {
        /// <summary>Возвращает идентификатор нового бронирования.</summary>
        Guid Create();
    }
}
