using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingSystem
{
    public class SeasonalPriceStrategy : IPriceStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            decimal price = basePrice;
            switch (checkInDate.Month)
            {
                case 1:
                case 2:
                case 6:
                case 7:
                case 8: price *= 1.3m; break;
                default: break;
            }
            return price * days;
        }
    }
}
