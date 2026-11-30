using System;
using System.Collections.Generic;

namespace HotelBookingSystem
{
    public class Booking
    {
        private readonly List<INotification> _notifications = new();

        public int BookingId { get; }
        public IRoom Room { get; }
        public string GuestName { get; }
        public string GuestEmail { get; }
        public DateTime CheckIn { get; }
        public DateTime CheckOut { get; }
        public decimal TotalPrice { get; }
        public bool IsConfirmed { get; private set; }

        public Booking(IRoom room, string guestName, string guestEmail, DateTime checkIn, DateTime checkOut, IPriceStrategy priceStrategy)
        {
            if (checkOut <= checkIn)
                throw new ArgumentException("Дата выезда должна быть позже даты заезда.");

            BookingId = Random.Shared.Next(1000, 9999);
            Room = room;
            GuestName = guestName;
            GuestEmail = guestEmail;
            CheckIn = checkIn;
            CheckOut = checkOut;

            int days = (checkOut - checkIn).Days;
            TotalPrice = priceStrategy.CalculatePrice(room.BasePrice, days, checkIn);
            room.IsAvailable = false;
        }

        public void Subscribe(INotification notification) => _notifications.Add(notification);

        public void Confirm()
        {
            IsConfirmed = true;
            Notify($"Бронирование #{BookingId} подтверждено. Номер {Room.RoomNumber}, " +
                   $"гость {GuestName}, {CheckIn:dd.MM.yyyy}–{CheckOut:dd.MM.yyyy}, " +
                   $"итого {TotalPrice:F2} руб.");
        }

        public void Cancel()
        {
            IsConfirmed = false;
            Room.IsAvailable = true;
            Notify($"Бронирование #{BookingId} отменено. Номер {Room.RoomNumber} снова доступен.");
        }

        private void Notify(string message)
        {
            foreach (var n in _notifications)
                n.Send(message, GuestEmail);
        }
    }
}