using System;
using AppProduct.Module_9.Prak9.Facade;
using AppProduct.Module_9.Prak9.Composite;

namespace AppProduct.Module_9.Prak9
{
    class Program
    {
        static void Main()
        {
            RunFacadeDemo();
            Console.WriteLine();
            RunCompositeDemo();
        }

        private static void RunFacadeDemo()
        {
            var facade = new HotelFacade(
                new RoomBookingSystem(),
                new RestaurantSystem(),
                new EventManagementSystem(),
                new CleaningService(),
                new TaxiService()
            );

            Console.WriteLine("Фасад: отель");
            int bookingId = facade.BookRoomWithOptions("Анна", DateTime.Today, DateTime.Today.AddDays(2), true, true);
            int eventId = facade.OrganizeEventWithStay("Компания Х", DateTime.Today.AddDays(7), 3);
            int tableId = facade.BookRestaurantWithTaxi("Иван", DateTime.Today.AddHours(19), 4, true);
            facade.RequestExtraCleaning(bookingId);
            facade.CancelRoomBooking(bookingId);
        }

        private static void RunCompositeDemo()
        {
            Console.WriteLine("Компоновщик: компания");
            var root = new Department("Головной офис");
            var it = new Department("ИТ");
            var hr = new Department("HR");

            it.Add(new Employee("Алия", "Разработчик", 300000));
            it.Add(new Employee("Дастан", "Тестировщик", 220000));
            hr.Add(new Employee("Ольга", "HR-менеджер", 200000));
            hr.Add(new Employee("Максим", "Рекрутер", 180000, isContractor: true));

            root.Add(it);
            root.Add(hr);

            root.Print(0);

            Console.WriteLine();
            var found = root.FindByName("Алия") as Employee;
            if (found != null)
            {
                Console.WriteLine("Найден сотрудник:");
                found.Print(0);
                found.ChangeSalary(320000);
            }

            Console.WriteLine();
            root.Print(0);

            Console.WriteLine();
            Console.WriteLine("Все сотрудники отдела ИТ и его подчинённых:");
            foreach (var e in it.GetAllEmployees())
                e.Print(2);
        }
    }
}
