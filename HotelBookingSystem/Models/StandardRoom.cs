using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingSystem
{
    public class StandardRoom : RoomBase
    {
        public StandardRoom(string roomNumber)
        {
            RoomNumber = roomNumber;
        }

        public override RoomType Type => RoomType.Standard;

        public override decimal BasePrice
        {
            get
            {
                // TODO: Реализовать логику расчета базовой цены
                return 2500m;
            }
        }

        public override int Capacity
        {
            get
            {
                // TODO: Определить вместимость номера
                return 2;
            }
        }

        public override string GetDescription()
        {
            // TODO: Реализовать описание номера
            return $"Стандартный номер {RoomNumber}";
        }
    }
}
