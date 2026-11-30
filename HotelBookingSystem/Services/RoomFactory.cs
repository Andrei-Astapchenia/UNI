using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingSystem
{
    public static class RoomFactory
    {
        public static IRoom CreateStandardRoom(string roomNumber) => new StandardRoom(roomNumber);
        public static IRoom CreateDeluxeRoom(string roomNumber) => new DeluxeRoom(roomNumber);
        public static IRoom CreateSuite(string roomNumber) => new Suite(roomNumber);
        public static IRoom CreateFamilyRoom(string roomNumber) => new FamilyRoom(roomNumber);

        public static IRoom CreateRoom(RoomType type, string roomNumber) 
        {
            switch (type)
            {
                case RoomType.Standard:
                    return new StandardRoom(roomNumber);
                case RoomType.Deluxe:
                    return new DeluxeRoom(roomNumber);
                case RoomType.Suite:
                    return new Suite(roomNumber);
                case RoomType.Family:
                    return new FamilyRoom(roomNumber);
                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }
    }
}
