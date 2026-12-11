using System;
using System.Collections.Generic;
using System.Linq;

namespace PhoneService
{
    public class Admin
    {
        public string Name { get; private set; }

        public Admin(string name)
        {
            Name = name;
        }

        public void ConnectAbonent(Abonent abonent)
        {
            Console.WriteLine($"Абонент {abonent.Name} (Тел: {abonent.PhoneNumber}, Карта: {abonent.CardCode}) подключен.");
        }

        public void DisconnectAbonent(Abonent abonent)
        {
            Console.WriteLine($"Абонент {abonent.Name} отключен от сети.");
        }

        public void SendForServiceActivation(Abonent abonent, Service service)
        {
            if (abonent.IsBlocked)
            {
                Console.WriteLine("Операция отклонена: абонент заблокирован.");
                return;
            }

            PhoneService.ActivateService(abonent, service);
        }

        public void SendForServiceDeactivation(Abonent abonent, Service service)
        {
            PhoneService.DeactivateService(abonent, service);
        }

        public Bill CreateBill(Abonent abonent, decimal callCharges)
        {
            decimal serviceCharges = abonent.Services.Sum(s => s.Price);
            Bill bill = new Bill(1, callCharges, serviceCharges);
            abonent.Account = bill;
            return bill;
        }

        public void BlockAbonent(Abonent abonent)
        {
            abonent.IsBlocked = true;
            Console.WriteLine($"Абонент {abonent.Name} заблокирован.");
        }
    }
}
