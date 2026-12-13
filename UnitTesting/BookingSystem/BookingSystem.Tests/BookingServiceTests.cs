using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Norbit.Practice.Tests
{
    /// <summary>Проверяет результат бронирования и взаимодействие с зависимостями.</summary>
    [TestClass]
    public sealed class BookingServiceTests
    {
        private static readonly Guid s_id = new("11111111-2222-3333-4444-555555555555");
        private static readonly DateTimeOffset s_time = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

        private List<string> _calls = null!;
        private FakeEventRepository _events = null!;
        private FakeBookingRepository _bookings = null!;
        private FakePaymentService _payment = null!;
        private BookingService _service = null!;
        private BookingRequest _request = null!;

        /// <summary>Готовит новый сервис и пять независимых подмен перед каждым запуском.</summary>
        [TestInitialize]
        public void Initialize()
        {
            _calls = [];
            _events = new FakeEventRepository(_calls);
            _bookings = new FakeBookingRepository(_calls);
            _payment = new FakePaymentService(_calls);
            _service = new BookingService(
                _events, _bookings, _payment,
                new FakeClock(s_time, _calls), new FakeBookingIdGenerator(s_id, _calls));
            _request = new BookingRequest(42, "buyer@example.com", 2, 125.50m);
        }

        /// <summary>Успешная оплата подтверждает бронь на все оставшиеся места.</summary>
        [TestMethod("Оплата прошла — бронь на 2 места подтверждена и сохранена")]
        public void CreateBooking_PaymentSucceeds_SavesConfirmedBooking()
        {
            // Arrange
            _events.AvailableSeats = 2;
            var expected = new Booking(s_id, 42, "buyer@example.com", 2, 251m, s_time, BookingStatus.Confirmed);

            // Act
            Booking result = _service.CreateBooking(_request);

            // Assert
            Assert.AreEqual(expected, result);
            Assert.AreEqual(0, _events.AvailableSeats);
            Assert.AreEqual(1, _events.ReserveCalls);
            Assert.AreEqual(0, _events.ReleaseCalls);
            Assert.AreEqual(1, _payment.ChargeCalls);
            Assert.AreEqual(251m, _payment.ChargedAmount);
            Assert.AreEqual(_request.CustomerEmail, _payment.ChargedEmail);
            Assert.AreEqual(1, _bookings.SavedBookings.Count);
            Assert.AreSame(result, _bookings.SavedBookings[0]);
            CollectionAssert.AreEqual(
                new[] { "Exists(42)", "Available(42)", "Id", "Clock", "Reserve(42,2)", "Charge", "Save" },
                _calls);
        }

        /// <summary>Отказ оплаты освобождает места до сохранения результата.</summary>
        [TestMethod("Отказ оплаты — оба места освобождены, бронь сохранена со статусом PaymentFailed")]
        public void CreateBooking_PaymentFails_ReleasesReservedSeats()
        {
            // Arrange
            _payment.Result = false;

            // Act
            Booking result = _service.CreateBooking(_request);

            // Assert
            Assert.AreEqual(BookingStatus.PaymentFailed, result.Status);
            Assert.AreEqual(10, _events.AvailableSeats);
            Assert.AreEqual(1, _events.ReleaseCalls);
            Assert.AreEqual(1, _bookings.SavedBookings.Count);
            Assert.AreSame(result, _bookings.SavedBookings[0]);
            CollectionAssert.AreEqual(
                new[] { "Exists(42)", "Available(42)", "Id", "Clock", "Reserve(42,2)", "Charge", "Release(42,2)", "Save" },
                _calls);
        }

        /// <summary>Ошибка платёжного сервиса отменяет резерв и передаётся вызывающему коду.</summary>
        [TestMethod("Ошибка платёжного сервиса — места освобождены, бронь не сохранена, исключение передано дальше")]
        public void CreateBooking_PaymentThrows_ReleasesSeatsAndRethrowsOriginalException()
        {
            // Arrange
            var expected = new InvalidOperationException("Платёжный сервис недоступен.");
            _payment.Error = expected;

            // Act
            var actual = Assert.ThrowsException<InvalidOperationException>(
                () => _service.CreateBooking(_request));

            // Assert
            Assert.AreSame(expected, actual);
            Assert.AreEqual(10, _events.AvailableSeats);
            Assert.AreEqual(0, _bookings.SavedBookings.Count);
            CollectionAssert.AreEqual(
                new[] { "Exists(42)", "Available(42)", "Id", "Clock", "Reserve(42,2)", "Charge", "Release(42,2)" },
                _calls);
        }

        /// <summary>Недопустимое количество мест отклоняется до обращения к зависимостям.</summary>
        [DataTestMethod]
        [DataRow(0, DisplayName = "0 мест — запрос отклонён")]
        [DataRow(-1, DisplayName = "−1 место — запрос отклонён")]
        [DataRow(11, DisplayName = "11 мест — запрос отклонён")]
        [DataRow(100, DisplayName = "100 мест — запрос отклонён")]
        public void CreateBooking_InvalidSeatsCount_RejectsRequest(int seatsCount)
        {
            // Arrange
            BookingRequest request = _request with { SeatsCount = seatsCount };

            // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _service.CreateBooking(request));

            // Assert
            Assert.AreEqual(0, _calls.Count);
        }

        /// <summary>Отсутствующее мероприятие нельзя забронировать.</summary>
        [TestMethod("Мероприятие не найдено — резервирования, оплаты и сохранения нет")]
        public void CreateBooking_EventDoesNotExist_StopsBeforeCheckingSeats()
        {
            // Arrange
            _events.EventExists = false;

            // Act
            Assert.ThrowsException<InvalidOperationException>(() => _service.CreateBooking(_request));

            // Assert
            CollectionAssert.AreEqual(new[] { "Exists(42)" }, _calls);
        }

        /// <summary>Сервис не резервирует места при нехватке билетов.</summary>
        [TestMethod("Запрошено 2 места, свободно 1 — резервирования, оплаты и сохранения нет")]
        public void CreateBooking_NotEnoughSeats_StopsBeforeReservation()
        {
            // Arrange
            _events.AvailableSeats = 1;

            // Act
            Assert.ThrowsException<InvalidOperationException>(() => _service.CreateBooking(_request));

            // Assert
            CollectionAssert.AreEqual(new[] { "Exists(42)", "Available(42)" }, _calls);
        }

        /// <summary>Проверяет стоимость брони, включая обе допустимые границы числа мест.</summary>
        [DataTestMethod]
        [DataRow(1, 100, 100, DisplayName = "Расчёт суммы — 1 × 100 = 100 руб.")]
        [DataRow(2, 500, 1000, DisplayName = "Расчёт суммы — 2 × 500 = 1 000 руб.")]
        [DataRow(3, 1250, 3750, DisplayName = "Расчёт суммы — 3 × 1 250 = 3 750 руб.")]
        [DataRow(10, 150, 1500, DisplayName = "Расчёт суммы — 10 × 150 = 1 500 руб.")]
        public void CreateBooking_ValidPrices_ReturnsExpectedTotal(int seatsCount, int price, int expected)
        {
            // Arrange
            BookingRequest request = _request with { SeatsCount = seatsCount, PricePerSeat = price };

            // Act
            Booking result = _service.CreateBooking(request);

            // Assert
            Assert.AreEqual((decimal)expected, result.TotalAmount);
        }

        /// <summary>Проверяет отсутствие запроса.</summary>
        [TestMethod("Запрос отсутствует — обращений к сервисам нет")]
        public void CreateBooking_NullRequest_RejectsRequest()
        {
            // Arrange
            BookingRequest? request = null;

            // Act
            Assert.ThrowsException<ArgumentNullException>(() => _service.CreateBooking(request!));

            // Assert
            Assert.AreEqual(0, _calls.Count);
        }

        /// <summary>Проверяет обязательность положительного номера мероприятия.</summary>
        [DataTestMethod]
        [DataRow(0, DisplayName = "Номер мероприятия 0 — запрос отклонён")]
        [DataRow(-1, DisplayName = "Номер мероприятия −1 — запрос отклонён")]
        public void CreateBooking_InvalidEventId_RejectsRequest(int eventId)
        {
            // Arrange
            BookingRequest request = _request with { EventId = eventId };

            // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _service.CreateBooking(request));

            // Assert
            Assert.AreEqual(0, _calls.Count);
        }

        /// <summary>Проверяет пустой адрес и отсутствие символа @.</summary>
        [DataTestMethod]
        [DataRow(null, DisplayName = "Адрес почты отсутствует — запрос отклонён")]
        [DataRow("", DisplayName = "Пустой адрес почты — запрос отклонён")]
        [DataRow("   ", DisplayName = "В адресе только пробелы — запрос отклонён")]
        [DataRow("buyer.example.com", DisplayName = "В адресе нет @ — запрос отклонён")]
        public void CreateBooking_InvalidEmail_RejectsRequest(string? email)
        {
            // Arrange
            BookingRequest request = _request with { CustomerEmail = email! };

            // Act
            Assert.ThrowsException<ArgumentException>(() => _service.CreateBooking(request));

            // Assert
            Assert.AreEqual(0, _calls.Count);
        }

        /// <summary>Нулевая и отрицательная цена недопустимы.</summary>
        [DataTestMethod]
        [DataRow(0, DisplayName = "Цена 0 руб. — запрос отклонён")]
        [DataRow(-1, DisplayName = "Цена −1 руб. — запрос отклонён")]
        public void CreateBooking_InvalidPrice_RejectsRequest(int price)
        {
            // Arrange
            BookingRequest request = _request with { PricePerSeat = price };

            // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _service.CreateBooking(request));

            // Assert
            Assert.AreEqual(0, _calls.Count);
        }
    }
}
