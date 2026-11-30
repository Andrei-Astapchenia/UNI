using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HotelBookingSystem
{
    public class EmailNotification : INotification
    {
        public NotificationType Type => NotificationType.Email;
        public event Action<string>? Sent;

        public bool Send(string message, string recipient)
        {
            Console.WriteLine($"Email для {recipient}: {message}");
            Sent?.Invoke($"[Email] {recipient}: {message}");
            return true;
        }
    }
}