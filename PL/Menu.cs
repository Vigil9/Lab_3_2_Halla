using System;
using System.Linq;
using BLL;
using DAL;
using BLL.Models;

namespace PL
{
    public static class Menu
    {
        private static EntityService svc;
        private static EntityContext ctx;


        public static void MainMenu()
        {
            ctx = new EntityContext();
            ctx.SeedDemoData();
            svc = new EntityService(ctx);


            while (true)
            {
                Console.WriteLine("--- Головне меню ---");
                Console.WriteLine("1. Список студентів");
                Console.WriteLine("2. Додати студента");
                Console.WriteLine("3. Список кур'єрів");
                Console.WriteLine("4. Додати кур'єра");
                Console.WriteLine("5. Список пожежників");
                Console.WriteLine("6. Додати пожежника");
                Console.WriteLine("7. Зберегти всі дані");
                Console.WriteLine("8. Завантажити дані");
                Console.WriteLine("0. Вихід");
                Console.Write("Вибір: ");
                var key = Console.ReadLine();
                Console.WriteLine();
                try
                {
                    switch (key)
                    {
                        case "1": ShowStudents(); break;
                        case "2": AddStudent(); break;
                        case "3": ShowCouriers(); break;
                        case "4": AddCourier(); break;
                        case "5": ShowFiremen(); break;
                        case "6": AddFireman(); break;
                        case "7": SaveAll(); break;
                        case "8": LoadAll(); break;
                        case "0": return;
                        default: Console.WriteLine("Невірний вибір"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка: " + ex.Message);
                }
                Console.WriteLine();
            }
        }
        private static void ShowStudents()
        {
            var list = svc.GetAllStudents().ToList();
            Console.WriteLine($"Студенти ({list.Count}):");
            foreach (var s in list)
            {
                Console.WriteLine($"{s.Id} | {s.FullName} | Вік: {s.Age} | Курс: {s.Course} | Хобі: {s.Hobby} | Навички: {string.Join(',', s.Skills)}");
            }
        }
        private static void AddStudent()
        {
            Console.Write("ПІБ: "); var name = Console.ReadLine();
            Console.Write("Вік: "); var age = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Курс: "); var course = Console.ReadLine();
            Console.Write("Номер студентського: "); var sc = Console.ReadLine();
            Console.Write("Хобі: "); var hobby = Console.ReadLine();
            Console.Write("Ідентифікаційний код: "); var idcode = Console.ReadLine();
            var model = new StudentModel { FullName = name, Age = age, Course = course, StudentCard = sc, Hobby = hobby, IdentificationCode = idcode };
            model.Skills.Add("Грати на гітарі");
            svc.AddStudent(model);
            Console.WriteLine("Студента додано.");
        }


        private static void ShowCouriers()
        {
            var list = svc.GetAllCouriers().ToList();
            Console.WriteLine($"Кур'єри ({list.Count}):");
            foreach (var c in list)
            {
                Console.WriteLine($"{c.Id} | {c.FullName} | Вік: {c.Age} | Компанія: {c.Company} | Досвід: {c.DeliveryExperienceYears}");
            }
        }
        private static void AddCourier()
        {
            Console.Write("ПІБ: "); var name = Console.ReadLine();
            Console.Write("Вік: "); var age = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Компанія: "); var comp = Console.ReadLine();
            Console.Write("Роки досвіду: "); var years = int.Parse(Console.ReadLine() ?? "0");
            var model = new CourierModel { FullName = name, Age = age, Company = comp, DeliveryExperienceYears = years };
            svc.AddCourier(model);
            Console.WriteLine("Кур'єра додано.");
        }


        private static void ShowFiremen()
        {
            var list = svc.GetAllFiremen().ToList();
            Console.WriteLine($"Пожежники ({list.Count}):");
            foreach (var f in list)
            {
                Console.WriteLine($"{f.Id} | {f.FullName} | Вік: {f.Age} | Звання: {f.Rank} | Стаж: {f.YearsOfService}");
            }
        }
        private static void AddFireman()
        {
            Console.Write("ПІБ: "); var name = Console.ReadLine();
            Console.Write("Вік: "); var age = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Звання: "); var rank = Console.ReadLine();
            Console.Write("Роки служби: "); var years = int.Parse(Console.ReadLine() ?? "0");
            var model = new FiremanModel { FullName = name, Age = age, Rank = rank, YearsOfService = years };
            svc.AddFireman(model);
            Console.WriteLine("Пожежника додано.");
        }


        private static string AskProvider()
        {
            Console.WriteLine("Виберіть тип серіалізації: json | xml | bin | csv");
            Console.Write("Тип: ");
            var p = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(p)) p = "json";
            return p.ToLower();
        }


        private static string AskFileName(string defaultName)
        {
            Console.WriteLine($"Введіть ім'я файлу (без шляху). Якщо пусто — буде використано '{defaultName}':");
            Console.Write("Ім'я файлу: ");
            var name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = defaultName;
            return name;
        }


        private static void SaveAll()
        {
            var provider = AskProvider();
            var studentFile = AskFileName("students." + provider);
            var courierFile = AskFileName("couriers." + provider);
            var firemanFile = AskFileName("firemen." + provider);
            svc.SaveAll(provider, studentFile, courierFile, firemanFile);
            Console.WriteLine($"Дані збережено як: {studentFile}, {courierFile}, {firemanFile}");
        }


        private static void LoadAll()
        {
            var provider = AskProvider();
            var studentFile = AskFileName("students." + provider);
            var courierFile = AskFileName("couriers." + provider);
            var firemanFile = AskFileName("firemen." + provider);
            svc.LoadAll(provider, studentFile, courierFile, firemanFile);
            Console.WriteLine($"Дані завантажено з: {studentFile}, {courierFile}, {firemanFile}");
        }
    }
}