using System;
using System.Collections.Generic;

namespace HotelBookingSystem
{
    public class NotificationManager
    {
        private List<INotification> _notifications = new();

        public event Action<string>? NotificationSent;

        public IReadOnlyList<INotification> Notifications => _notifications;

        public void AddNotification(INotification notification)
        {
            _notifications.Add(notification);
        }

        public void Broadcast(string message, string recipient)
        {
            foreach (var n in _notifications)
            {
                n.Send(message, recipient);
                NotificationSent?.Invoke($"[{n.Type}] {recipient}: {message}");
            }
        }
    }
}