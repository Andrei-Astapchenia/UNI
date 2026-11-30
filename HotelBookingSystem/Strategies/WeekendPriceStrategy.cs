using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingSystem
{
    public class WeekendPriceStrategy : IPriceStrategy
    {
        private decimal WeekendCoefficient = 1.2m;

        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            int weekendDays = 0;
            for (int i = 0; i < days; i++)
            {
                DateTime date = checkInDate.AddDays(i);
                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                    weekendDays++;
            }
            int regularDays = days - weekendDays;
            return regularDays * basePrice + weekendDays * basePrice * WeekendCoefficient;
        }
    }
}
