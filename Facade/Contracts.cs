using System;

namespace AppProduct.Module_9.Prak9.Facade
{
    public interface IRoomBookingSystem
    {
        int BookRoom(string guestName, DateTime from, DateTime to);
        bool CancelRoom(int bookingId);
    }

    public interface IRestaurantSystem
    {
        int ReserveTable(string guestName, DateTime dateTime, int peopleCount);
        void OrderRoomService(string guestName, string[] dishes);
    }

    public interface IEventManagementSystem
    {
        int BookHall(string organizer, DateTime date, int attendees);
        void OrderEquipment(int eventId, string equipmentList);
    }

    public interface ICleaningService
    {
        int PlanDailyCleaning(int roomNumber);
        void RequestCleaning(int roomNumber);
    }

    public interface ITaxiService
    {
        void OrderTaxi(string guestName, DateTime dateTime, string address);
    }
}
