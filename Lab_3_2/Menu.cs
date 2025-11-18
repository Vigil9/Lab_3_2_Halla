using System;
using System.Collections.Generic;
using DAL;
using BLL;
using Entity;

namespace PL
{
    public static class Menu
    {
        public static void MainMenu()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Керування студентами ===");
            string path = "data.json"; // Автоматичний шлях до файлу
            var context = new EntityContext(path);
            var service = new EntityService(context);

            while (true)
            {
                Console.WriteLine("\n1. Додати студентів");
                Console.WriteLine("2. Показати всіх студентів");
                Console.WriteLine("3. Порахувати студентів 2-го курсу, які займаються спортом");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddStudents(service);
                            break;
                        case "2":
                            ShowStudents(service);
                            break;
                        case "3":
                            CountSportStudents(service);
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Невірний вибір!");
                            break;
                    }
                }
                catch (StudentException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
            }
        }

        private static void AddStudents(EntityService service)
        {
            var students = new List<Student>();

            Console.Write("Скільки студентів додати: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nСтудент {i + 1}:");
                var s = new Student();

                Console.Write("Прізвище: ");
                s.LastName = Console.ReadLine();

                Console.Write("Ім'я: ");
                s.FirstName = Console.ReadLine();

                Console.Write("Курс: ");
                s.Course = int.Parse(Console.ReadLine());

                Console.Write("Студентський квиток: ");
                s.StudentID = Console.ReadLine();

                Console.Write("Хобі: ");
                s.Hobby = Console.ReadLine();

                Console.Write("Ідентифікаційний код: ");
                s.IdentificationCode = Console.ReadLine();

                // ✅ Додаткові сутності (вміння / професії)
                Console.Write("Скільки додаткових вмінь додати: ");
                int m = int.Parse(Console.ReadLine());

                for (int j = 0; j < m; j++)
                {
                    var extra = new AdditionalEntity();
                    Console.Write($"  Професія {j + 1}: ");
                    extra.Profession = Console.ReadLine();

                    Console.Write($"  Вміння {j + 1}: ");
                    extra.Skill = Console.ReadLine();

                    s.ExtraEntities.Add(extra);
                }

                students.Add(s);
            }

            service.SaveAllStudents(students);
            Console.WriteLine("✅ Дані збережено у файл data.json.");
        }

        private static void ShowStudents(EntityService service)
        {
            var students = service.GetAllStudents();

            if (students.Count == 0)
            {
                Console.WriteLine("Список студентів порожній.");
                return;
            }

            Console.WriteLine("\n=== Список студентів ===");
            foreach (var s in students)
                Console.WriteLine(s);
        }

        private static void CountSportStudents(EntityService service)
        {
            int count = service.CountSecondCourseSportStudents();
            Console.WriteLine($"\nКількість студентів 2-го курсу, які займаються спортом: {count}");
        }
    }
}
