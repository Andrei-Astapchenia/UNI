using System;

namespace HotelBookingSystem
{
    public class SMSNotification : INotification
    {
        public NotificationType Type => NotificationType.SMS;
        public event Action<string>? Sent;

        public bool Send(string message, string recipient)
        {
            Console.WriteLine($" SMS для {recipient}: {message}");
            Sent?.Invoke($"[SMS] {recipient}: {message}");
            return true;
        }
    }
}