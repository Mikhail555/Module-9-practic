using System;
using System.Collections.Generic;

namespace DesignPatterns
{
    // фасад
 

   
    class RoomBookingSystem
    {
        public void BookRoom(string guest)
        {
            Console.WriteLine($"[RoomBooking] Номер забронирован для {guest}");
        }

        public void CancelBooking(string guest)
        {
            Console.WriteLine($"[RoomBooking] Бронирование для {guest} отменено");
        }
    }

   
    class RestaurantSystem
    {
        public void BookTable(string guest)
        {
            Console.WriteLine($"[Restaurant] Стол забронирован для {guest}");
        }

        public void OrderFood(string guest, string dish)
        {
            Console.WriteLine($"[Restaurant] {guest} заказал: {dish}");
        }
    }

   
    class EventManagementSystem
    {
        public void BookHall(string eventName)
        {
            Console.WriteLine($"[Event] Конференц-зал забронирован для '{eventName}'");
        }

        public void OrderEquipment(string eventName, string equipment)
        {
            Console.WriteLine($"[Event] Заказано оборудование: {equipment} для '{eventName}'");
        }
    }

   
    class CleaningService
    {
        public void ScheduleCleaning(int room)
        {
            Console.WriteLine($"[Cleaning] Уборка запланирована для комнаты {room}");
        }

        public void CleanNow(int room)
        {
            Console.WriteLine($"[Cleaning] Уборка выполнена в комнате {room}");
        }
    }

    class TaxiService
    {
        public void OrderTaxi(string guest)
        {
            Console.WriteLine($"[Taxi] Такси заказано для {guest}");
        }
    }

    // фасад
    class HotelFacade
    {
        private RoomBookingSystem room = new RoomBookingSystem();
        private RestaurantSystem restaurant = new RestaurantSystem();
        private EventManagementSystem events = new EventManagementSystem();
        private CleaningService cleaning = new CleaningService();
        private TaxiService taxi = new TaxiService();

        public void BookRoomWithServices(string guest, int roomNum, string dish)
        {
            Console.WriteLine("\n Бронирование номера с услугами ");
            room.BookRoom(guest);
            restaurant.OrderFood(guest, dish);
            cleaning.ScheduleCleaning(roomNum);
        }

        public void OrganizeEvent(string eventName, string guest, string equipment)
        {
            Console.WriteLine("\n Организация мероприятия ");
            room.BookRoom(guest);
            events.BookHall(eventName);
            events.OrderEquipment(eventName, equipment);
        }

        public void BookTableWithTaxi(string guest)
        {
            Console.WriteLine("\n Бронирование стола и вызов такси ");
            restaurant.BookTable(guest);
            taxi.OrderTaxi(guest);
        }

        public void CancelBooking(string guest)
        {
            Console.WriteLine("\n Отмена бронирования ");
            room.CancelBooking(guest);
        }

        public void RequestCleaning(int roomNum)
        {
            Console.WriteLine("\n Уборка по запросу ");
            cleaning.CleanNow(roomNum);
        }
    }


    // компоновщик


    abstract class OrganizationComponent
    {
        public abstract string Name { get; }
        public abstract int GetSalary();
        public abstract void ShowStructure(string indent = "");
    }

    class Employee : OrganizationComponent
    {
        public override string Name { get; }
        public string Position { get; set; }
        public int Salary { get; set; }

        public Employee(string name, string position, int salary)
        {
            Name = name;
            Position = position;
            Salary = salary;
        }

        public override int GetSalary() => Salary;

        public override void ShowStructure(string indent = "")
        {
            Console.WriteLine($"{indent}- {Position}: {Name} ({Salary}$)");
        }
    }

    class Department : OrganizationComponent
    {
        public override string Name { get; }
        private List<OrganizationComponent> components = new List<OrganizationComponent>();

        public Department(string name)
        {
            Name = name;
        }

        public void Add(OrganizationComponent c) => components.Add(c);

        public override int GetSalary()
        {
            int total = 0;
            foreach (var c in components)
                total += c.GetSalary();
            return total;
        }

        public int CountEmployees()
        {
            int count = 0;
            foreach (var c in components)
            {
                if (c is Employee) count++;
                if (c is Department d) count += d.CountEmployees();
            }
            return count;
        }

        public override void ShowStructure(string indent = "")
        {
            Console.WriteLine($"{indent}[Отдел] {Name}");
            foreach (var c in components)
                c.ShowStructure(indent + "   ");
        }
    }


    // мэйн
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Фасад");
            var hotel = new HotelFacade();
            hotel.BookRoomWithServices("Анна", 101, "Паста");
            hotel.OrganizeEvent("TechConf", "Гриша", "Проектор");
            hotel.BookTableWithTaxi("Иосиф");
            hotel.CancelBooking("Михаил");
            hotel.RequestCleaning(101);

            Console.WriteLine("\n Компоновщик ");
            var mainDept = new Department("Главный отдел");
            var devDept = new Department("Разработка");

            var e1 = new Employee("Владлен", "Стажер", 1500);
            var e2 = new Employee("Инесса", "Разработчик приложении", 2000);
            var e3 = new Employee("Лиза", "Тестер", 1200);

            devDept.Add(e2);
            devDept.Add(e3);
            mainDept.Add(e1);
            mainDept.Add(devDept);

            mainDept.ShowStructure();
            Console.WriteLine($"\nОбщий бюджет: {mainDept.GetSalary()}$");
            Console.WriteLine($"Всего сотрудников: {mainDept.CountEmployees()}");
        }
    }
}


// Вывод

// Фасад объединяет работу систем

// Клиент вызывает простые методы без знания работы кода

// Компоновщик формирует систему из отделов и сотрудников

// код демонстрирует работу обоих паттернов