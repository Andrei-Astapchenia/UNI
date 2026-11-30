using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelBookingSystem
{
    public class HotelManager
    {
        private readonly List<IRoom> _rooms = new();
        private readonly NotificationManager _notificationManager;

        public HotelManager(NotificationManager notificationManager)
        {
            _notificationManager = notificationManager;
        }

        public void AddRoom(IRoom room) => _rooms.Add(room);

        public List<IRoom> FindAvailableRooms() => _rooms.Where(r => r.IsAvailable).ToList();

        public List<IRoom> FindAvailableRooms(RoomType roomType) => _rooms.Where(r => r.IsAvailable && r.Type == roomType).ToList();

        public Booking CreateBooking(string roomNumber, string guestName, string guestEmail, DateTime checkIn, DateTime checkOut, IPriceStrategy priceStrategy)
        {
            var room = _rooms.FirstOrDefault(r => r.RoomNumber == roomNumber)  ?? throw new InvalidOperationException($"Номер {roomNumber} не найден.");

            if (!room.IsAvailable)
                throw new InvalidOperationException($"Номер {roomNumber} недоступен.");

            var booking = new Booking(room, guestName, guestEmail, checkIn, checkOut, priceStrategy);

            // Observer
            foreach (var n in _notificationManager.Notifications)
                booking.Subscribe(n);

            return booking;
        }

        public void ShowHotelStatus()
        {
            Console.WriteLine(" Статус по отелю");
            foreach (var r in _rooms)
            {
                Console.WriteLine($"{r.RoomNumber} | {r.Type} | {r.BasePrice} руб. | " +  $"{(r.IsAvailable ? "свободен" : "занят")}");
            }
        }

        public Dictionary<RoomType, int> GetRoomStatistics()
            => _rooms.GroupBy(r => r.Type).ToDictionary(g => g.Key, g => g.Count());
    }
}