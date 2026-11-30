using System;

namespace HotelBookingSystem
{
    public class PushNotification : INotification
    {
        public NotificationType Type => NotificationType.Push;
        public event Action<string>? Sent;

        public bool Send(string message, string recipient)
        {
            Console.WriteLine($" Push для {recipient}: {message}");
            Sent?.Invoke($"[Push] {recipient}: {message}");
            return true;
        }
    }
}