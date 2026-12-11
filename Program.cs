using System;
using System.Collections.Generic;
using System.Threading;

namespace PhoneService
{
    class Program
    {
        static void Main(string[] args)
        {
            DatabaseHelper.InitializeDatabase();

            Admin admin = new Admin("Администратор");
            Abonent abonent = CreateAbonent();
            List<Service> availableServices = CreateServices();

            // Регистрация абонента
            admin.ConnectAbonent(abonent);
            int abonentId = DatabaseHelper.SaveAbonent(abonent);

            // Выбор любых услуг без ограничения по балансу
            ManageServices(admin, abonent, availableServices, isActivation: true);

            // Формирование итогового счета (100 за звонки + выбранные услуги)
            Bill bill = admin.CreateBill(abonent, 100m);
            Console.WriteLine($"\nИтоговая сумма к оплате (включая звонки 100,00 Br): {bill.TotalAmount:C}");
            Console.WriteLine("Вы согласны оплатить покупку? (да/нет):");
            string confirm = Console.ReadLine()?.Trim().ToLower() ?? "";

            if (confirm == "да")
            {
                Console.Write("Запрос в банк...");
                Thread.Sleep(1000);
                Console.WriteLine();

                abonent.PayBill(bill);
            }
            else
            {
                Console.WriteLine("Оплата отменена клиентом.");
            }

            // Сохранение результатов в базу данных
            DatabaseHelper.SaveBill(abonentId, abonent.Name, bill);
            DatabaseHelper.UpdateAbonentStatus(abonentId, abonent.Balance, abonent.IsBlocked);

            // Блокировка абонента
            Console.WriteLine("\nЗаблокировать абонента? (да/нет):");
            if (Console.ReadLine()?.Trim().ToLower() == "да")
            {
                admin.BlockAbonent(abonent);
                DatabaseHelper.UpdateAbonentStatus(abonentId, abonent.Balance, abonent.IsBlocked);
            }

            // Отключение услуг
            ManageServices(admin, abonent, availableServices, isActivation: false);

            Console.WriteLine("\nРабота завершена. Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ManageServices(Admin admin, Abonent abonent, List<Service> services, bool isActivation)
        {
            string actionText = isActivation ? "подключения" : "отключения";
            while (true)
            {
                Console.WriteLine($"\nДоступные услуги:");
                for (int i = 0; i < services.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {services[i].GetDetails()}");
                }

                Console.WriteLine($"\nВыберите номер услуги для {actionText} (или 0 для выхода):");
                if (!int.TryParse(Console.ReadLine(), out int choice) || choice == 0)
                    break;

                if (choice > 0 && choice <= services.Count)
                {
                    if (isActivation)
                        admin.SendForServiceActivation(abonent, services[choice - 1]);
                    else
                        admin.SendForServiceDeactivation(abonent, services[choice - 1]);
                }
                else
                {
                    Console.WriteLine("Неверный выбор.");
                }
            }
        }

        static Abonent CreateAbonent()
        {
            Console.WriteLine("Введите имя абонента:");
            string name = Console.ReadLine() ?? "Без имени";

            Console.WriteLine("Введите номер телефона абонента:");
            string phone = Console.ReadLine() ?? "Не указан";

            Console.WriteLine("Введите код банковской карты:");
            string cardCode = Console.ReadLine() ?? "0000";

            Console.WriteLine($"Карта [{cardCode}] успешно привязана.\n");

            return new Abonent(name, phone, cardCode, 400m);
        }

        static List<Service> CreateServices()
        {
            return new List<Service>()
            {
                new Service("Интернет", 150m),
                new Service("Телевидение", 200m),
                new Service("Мобильная связь", 100m),
                new Service("СМС пакет", 50m)
            };
        }
    }
}
