using System;

namespace Norbit.Practice
{
    /// <summary>Бронирует места на мероприятие и обрабатывает результат оплаты.</summary>
    public sealed class BookingService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IPaymentService _paymentService;
        private readonly IClock _clock;
        private readonly IBookingIdGenerator _idGenerator;

        /// <summary>Создаёт сервис с переданными зависимостями.</summary>
        public BookingService(
            IEventRepository eventRepository,
            IBookingRepository bookingRepository,
            IPaymentService paymentService,
            IClock clock,
            IBookingIdGenerator idGenerator)
        {
            _eventRepository = eventRepository ?? throw new ArgumentNullException(nameof(eventRepository));
            _bookingRepository = bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
            _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _idGenerator = idGenerator ?? throw new ArgumentNullException(nameof(idGenerator));
        }

        /// <summary>Проверяет запрос, резервирует места и выполняет оплату.</summary>
        /// <param name="request">Мероприятие, покупатель, число мест и цена за место.</param>
        /// <returns>Сохранённое бронирование со статусом оплаты.</returns>
        /// <exception cref="ArgumentNullException">Запрос отсутствует.</exception>
        /// <exception cref="ArgumentException">Некорректный адрес покупателя.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Недопустимый код, цена или число мест.</exception>
        /// <exception cref="InvalidOperationException">Мероприятие отсутствует или мест недостаточно.</exception>
        public Booking CreateBooking(BookingRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.EventId);
            if (string.IsNullOrWhiteSpace(request.CustomerEmail) || !request.CustomerEmail.Contains('@'))
            {
                throw new ArgumentException("Укажите адрес покупателя с символом @.", nameof(request.CustomerEmail));
            }

            ArgumentOutOfRangeException.ThrowIfLessThan(request.SeatsCount, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(request.SeatsCount, 10);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.PricePerSeat);

            if (!_eventRepository.Exists(request.EventId))
            {
                throw new InvalidOperationException("Мероприятие не найдено.");
            }

            if (_eventRepository.GetAvailableSeats(request.EventId) < request.SeatsCount)
            {
                throw new InvalidOperationException("На мероприятие недостаточно свободных мест.");
            }

            decimal totalAmount = request.SeatsCount * request.PricePerSeat;
            Guid id = _idGenerator.Create();
            DateTimeOffset createdAt = _clock.UtcNow;

            _eventRepository.ReserveSeats(request.EventId, request.SeatsCount);

            bool paid;
            try
            {
                paid = _paymentService.Charge(request.CustomerEmail, totalAmount);
            }
            catch
            {
                _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
                throw;
            }

            if (!paid)
            {
                _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
            }

            var booking = new Booking(
                id, request.EventId, request.CustomerEmail, request.SeatsCount,
                totalAmount, createdAt, paid ? BookingStatus.Confirmed : BookingStatus.PaymentFailed);

            _bookingRepository.Save(booking);
            return booking;
        }
    }
}
