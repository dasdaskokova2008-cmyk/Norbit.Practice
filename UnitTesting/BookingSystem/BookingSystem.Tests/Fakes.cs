using System;
using System.Collections.Generic;

namespace Norbit.Practice.Tests
{
    /// <summary>Хранит места одного тестового мероприятия и журнал обращений.</summary>
    internal sealed class FakeEventRepository(List<string> calls) : IEventRepository
    {
        public bool EventExists { get; set; } = true;
        public int AvailableSeats { get; set; } = 10;
        public int ReserveCalls { get; private set; }
        public int ReleaseCalls { get; private set; }

        /// <inheritdoc/>
        public bool Exists(int eventId)
        {
            calls.Add($"Exists({eventId})");
            return EventExists;
        }

        /// <inheritdoc/>
        public int GetAvailableSeats(int eventId)
        {
            calls.Add($"Available({eventId})");
            return AvailableSeats;
        }

        /// <inheritdoc/>
        public void ReserveSeats(int eventId, int seatsCount)
        {
            calls.Add($"Reserve({eventId},{seatsCount})");
            ReserveCalls++;
            AvailableSeats -= seatsCount;
        }

        /// <inheritdoc/>
        public void ReleaseSeats(int eventId, int seatsCount)
        {
            calls.Add($"Release({eventId},{seatsCount})");
            ReleaseCalls++;
            AvailableSeats += seatsCount;
        }
    }

    /// <summary>Сохраняет бронирования в памяти теста.</summary>
    internal sealed class FakeBookingRepository(List<string> calls) : IBookingRepository
    {
        public List<Booking> SavedBookings { get; } = [];

        /// <inheritdoc/>
        public void Save(Booking booking)
        {
            calls.Add("Save");
            SavedBookings.Add(booking);
        }
    }

    /// <summary>Воспроизводит ответ или исключение платёжного сервиса.</summary>
    internal sealed class FakePaymentService(List<string> calls) : IPaymentService
    {
        public bool Result { get; set; } = true;
        public Exception? Error { get; set; }
        public int ChargeCalls { get; private set; }
        public decimal ChargedAmount { get; private set; }
        public string? ChargedEmail { get; private set; }

        /// <inheritdoc/>
        public bool Charge(string customerEmail, decimal amount)
        {
            calls.Add("Charge");
            ChargeCalls++;
            ChargedAmount = amount;
            ChargedEmail = customerEmail;

            if (Error is not null)
            {
                throw Error;
            }

            return Result;
        }
    }

    /// <summary>Возвращает заданное тестом время.</summary>
    internal sealed class FakeClock(DateTimeOffset time, List<string> calls) : IClock
    {
        public DateTimeOffset UtcNow
        {
            get
            {
                calls.Add("Clock");
                return time;
            }
        }
    }

    /// <summary>Возвращает заданный тестом идентификатор.</summary>
    internal sealed class FakeBookingIdGenerator(Guid id, List<string> calls) : IBookingIdGenerator
    {
        /// <inheritdoc/>
        public Guid Create()
        {
            calls.Add("Id");
            return id;
        }
    }
}
