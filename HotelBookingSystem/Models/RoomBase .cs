using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingSystem
{
    public abstract class RoomBase : IRoom
    {
        public string RoomNumber { get; protected set; } = string.Empty;
        public abstract RoomType Type { get; }
        public abstract decimal BasePrice { get; }
        public abstract int Capacity { get; }
        public bool IsAvailable { get; set; } = true;

        public abstract string GetDescription();

        public virtual decimal CalculateTotalPrice(int days) => BasePrice * days;
        public override string ToString() => $"{RoomNumber} | {Type} | {BasePrice} руб. | мест: {Capacity} | {GetDescription()}";
    }
}
