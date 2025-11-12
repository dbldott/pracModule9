using System;
using System.Collections.Generic;

namespace AppProduct.Module_9.Prak9.Facade
{
    public class RoomBookingSystem : IRoomBookingSystem
    {
        private int _nextId = 1;
        private readonly HashSet<int> _active = new();

        public int BookRoom(string guestName, DateTime from, DateTime to)
        {
            int id = _nextId++;
            _active.Add(id);
            Console.WriteLine($"Номер забронирован: #{id} для {guestName} с {from:d} по {to:d}");
            return id;
        }

        public bool CancelRoom(int bookingId)
        {
            if (_active.Remove(bookingId))
            {
                Console.WriteLine($"Бронирование номера #{bookingId} отменено");
                return true;
            }
            Console.WriteLine($"Не найдено бронирование номера #{bookingId}");
            return false;
        }
    }

    public class RestaurantSystem : IRestaurantSystem
    {
        private int _nextTableId = 100;

        public int ReserveTable(string guestName, DateTime dateTime, int peopleCount)
        {
            int id = _nextTableId++;
            Console.WriteLine($"Стол #{id} забронирован для {guestName} на {peopleCount} человек, время {dateTime:g}");
            return id;
        }

        public void OrderRoomService(string guestName, string[] dishes)
        {
            var menu = dishes == null ? "" : string.Join(", ", dishes);
            Console.WriteLine($"Заказ в номер для {guestName}: {menu}");
        }
    }

    public class EventManagementSystem : IEventManagementSystem
    {
        private int _nextEventId = 1000;

        public int BookHall(string organizer, DateTime date, int attendees)
        {
            int id = _nextEventId++;
            Console.WriteLine($"Зал для мероприятия #{id} забронирован организатором {organizer} на {date:d} для {attendees} участников");
            return id;
        }

        public void OrderEquipment(int eventId, string equipmentList)
        {
            Console.WriteLine($"Для мероприятия #{eventId} заказано оборудование: {equipmentList}");
        }
    }

    public class CleaningService : ICleaningService
    {
        private readonly HashSet<int> _dailyRooms = new();

        public int PlanDailyCleaning(int roomNumber)
        {
            _dailyRooms.Add(roomNumber);
            Console.WriteLine($"Для номера {roomNumber} назначена ежедневная уборка");
            return roomNumber;
        }

        public void RequestCleaning(int roomNumber)
        {
            Console.WriteLine($"Разовая уборка в номере {roomNumber} запланирована");
        }
    }

    public class TaxiService : ITaxiService
    {
        public void OrderTaxi(string guestName, DateTime dateTime, string address)
        {
            Console.WriteLine($"Такси для {guestName} заказано к {dateTime:t}, адрес: {address}");
        }
    }
}
