using System;
using Infastructure;
using Domain;

class Program
{
    static void Main()
    {
        AportmentService service = new AportmentService();

        while (true)
        {
            Console.WriteLine("\n===== МЕНЮ CRUD =====");
            Console.WriteLine("1. Создать таблицу");
            Console.WriteLine("2. Добавить квартиру");
            Console.WriteLine("3. Показать квартиры по площади");
            Console.WriteLine("4. Обновить цену по номеру");
            Console.WriteLine("5. Удалить по номеру");
            Console.WriteLine("6. Показать все квартиры");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    service.CreateTable();
                    Console.WriteLine("Таблица создана.");
                    break;

                case "2":
                    Aportment aport = new Aportment();
                    Console.Write("Введите площадь: ");
                    aport.Area = decimal.Parse(Console.ReadLine());
                    Console.Write("Введите этаж: ");
                    aport.Floor = int.Parse(Console.ReadLine());
                    Console.Write("Введите кол-во комнат: ");
                    aport.Bedrooms = int.Parse(Console.ReadLine());
                    Console.Write("Введите цену: ");
                    aport.Price = decimal.Parse(Console.ReadLine());
                    Console.Write("Введите номер квартиры: ");
                    aport.Num = int.Parse(Console.ReadLine());
                    Console.Write("Введите описание: ");
                    aport.desc = Console.ReadLine();

                    service.AddAport(aport);
                    Console.WriteLine("Квартира добавлена.");
                    break;

                case "3":
                    Console.Write("Введите площадь для фильтра: ");
                    decimal area = decimal.Parse(Console.ReadLine());
                    var result = service.ShowByArea(area);
                    Console.WriteLine("Фильтр выполнен, результаты получены.");
                    foreach (var item in result)
                    {
                        System.Console.WriteLine($"ID: {item.Id}\nArea: {item.Area}\nFloor: {item.Floor}\nBedrooms: {item.Bedrooms}\nPrice: {item.Price}$\nNumber: {item.Num}\nDescription: {item.desc}");
                    }
                    break;

                case "4":
                    Console.Write("Введите номер квартиры для обновления: ");
                    int upNum = int.Parse(Console.ReadLine());
                    service.UpdateByNum(upNum);
                    Console.WriteLine("Цена обновлена.");
                    break;

                case "5":
                    Console.Write("Введите номер квартиры для удаления: ");
                    int delNum = int.Parse(Console.ReadLine());
                    service.DeleteByNum(delNum);
                    Console.WriteLine("Квартира удалена.");
                    break;

                case "6":
                    service.ShowAll();
                    break;

                case "0":
                    Console.WriteLine("Выход...");
                    return;

                default:
                    Console.WriteLine("Неверный ввод. Попробуйте снова.");
                    break;
            }
        }
    }
}
