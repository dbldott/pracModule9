using System;

namespace AppProduct.Module_9.Prak9.Facade
{
    public class HotelFacade
    {
        private readonly IRoomBookingSystem _rooms;
        private readonly IRestaurantSystem _restaurant;
        private readonly IEventManagementSystem _events;
        private readonly ICleaningService _cleaning;
        private readonly ITaxiService _taxi;

        public HotelFacade(IRoomBookingSystem rooms, IRestaurantSystem restaurant, IEventManagementSystem events, ICleaningService cleaning, ITaxiService taxi)
        {
            _rooms = rooms;
            _restaurant = restaurant;
            _events = events;
            _cleaning = cleaning;
            _taxi = taxi;
        }

        public int BookRoomWithOptions(string guestName, DateTime from, DateTime to, bool orderDinner, bool dailyCleaning)
        {
            int roomId = _rooms.BookRoom(guestName, from, to);
            if (orderDinner)
                _restaurant.OrderRoomService(guestName, new[] { "Салат", "Основное блюдо", "Десерт" });
            if (dailyCleaning)
                _cleaning.PlanDailyCleaning(roomId);
            return roomId;
        }

        public int OrganizeEventWithStay(string organizer, DateTime date, int attendees)
        {
            int eventId = _events.BookHall(organizer, date, attendees);
            _events.OrderEquipment(eventId, "Проектор, микрофоны, экран");
            for (int i = 0; i < attendees; i++)
                _rooms.BookRoom($"{organizer}-гость-{i + 1}", date, date.AddDays(1));
            return eventId;
        }

        public int BookRestaurantWithTaxi(string guestName, DateTime dateTime, int peopleCount, bool needTaxi)
        {
            int tableId = _restaurant.ReserveTable(guestName, dateTime, peopleCount);
            if (needTaxi)
                _taxi.OrderTaxi(guestName, dateTime.AddMinutes(-15), "Отель");
            return tableId;
        }

        public bool CancelRoomBooking(int bookingId)
        {
            return _rooms.CancelRoom(bookingId);
        }

        public void RequestExtraCleaning(int roomNumber)
        {
            _cleaning.RequestCleaning(roomNumber);
        }
    }
}
