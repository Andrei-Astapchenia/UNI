using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingSystem
{
    public interface INotification
    {
        bool Send(string message, string recipient);
        NotificationType Type { get; }
        event Action<string>? Sent;
    }
}
