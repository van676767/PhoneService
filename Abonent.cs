using System;
using System.Collections.Generic;

namespace PhoneService
{
    public class Abonent
    {
        public string Name { get; private set; }
        public string PhoneNumber { get; private set; }
        public string CardCode { get; private set; }
        public decimal Balance { get; private set; }
        public List<Service> Services { get; private set; }
        public Bill Account { get; set; }
        public bool IsBlocked { get; set; }

        public Abonent(string name, string phoneNumber, string cardCode, decimal initialBalance = 400m)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            CardCode = cardCode;
            Balance = initialBalance;
            Services = new List<Service>();
            IsBlocked = false;
        }

        public void SelectService(Service service)
        {
            if (Services.Contains(service))
            {
                Console.WriteLine($"Услуга «{service.Name}» уже выбрана.");
                return;
            }
            Services.Add(service);
            Console.WriteLine($"Абонент {Name} выбрал услугу «{service.Name}».");
        }

        public void UnselectService(Service service)
        {
            if (Services.Remove(service))
            {
                Console.WriteLine($"Абонент {Name} отказался от услуги «{service.Name}».");
            }
            else
            {
                Console.WriteLine($"Услуга «{service.Name}» не была подключена.");
            }
        }

        public bool PayBill(Bill bill)
        {
            if (bill.IsPaid)
            {
                Console.WriteLine("Счет уже оплачен.");
                return true;
            }

            if (Balance >= bill.TotalAmount)
            {
                Balance -= bill.TotalAmount;
                bill.Pay();
                Console.WriteLine($"Оплата произведена успешно! С карты ({CardCode}) списано {bill.TotalAmount:C}.");
                return true;
            }
            else
            {
                Console.WriteLine($"Банк отклонил и заблокировал операцию по карте ({CardCode}): недостаточно средств.");
                return false;
            }
        }
    }
}
