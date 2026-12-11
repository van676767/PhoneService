using System;

namespace PhoneService
{
    public static class PhoneService
    {
        public static void ActivateService(Abonent abonent, Service service)
        {
            abonent.SelectService(service);
            Console.WriteLine($"Услуга {service.Name} обработана системой для абонента {abonent.Name}.");
        }

        public static void DeactivateService(Abonent abonent, Service service)
        {
            abonent.UnselectService(service);
            Console.WriteLine($"Запрос на отключение {service.Name} обработан для абонента {abonent.Name}.");
        }
    }
}
