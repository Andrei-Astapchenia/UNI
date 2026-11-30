using System;
using System.Collections.Generic;
using System.Text;

namespace HotelBookingSystem
{
    public record StrategyItem(string Name, IPriceStrategy Strategy);
}
