using System;
using System.Collections.Generic;
namespace Лаба_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeRegistry registry = new EmployeeRegistry();
            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu();
                Console.Write("Команда: ");

                if (!int.TryParse(Console.ReadLine(), out int command))
                {
                    Console.WriteLine("Введите номер команды.\n");
                    continue;
                }

                switch (command)
                {
                    case 1:
                        CreateEmployee(registry);
                        break;
                    case 2:
                        DeleteEmployee(registry);
                        break;
                    case 3:
                        ShowEmployees(registry);
                        break;
                    case 4:
                        ChangeEmployeeBank(registry);
                        break;
                    case 5:
                        AddAcademicDegree(registry);
                        break;
                    case 6:
                        AddEnglishCertificate(registry);
                        break;
                    case 0:
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда.\n");
                        break;
                }
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("1 — Добавить сотрудника");
            Console.WriteLine("2 — Удалить сотрудника");
            Console.WriteLine("3 — Показать сотрудников");
            Console.WriteLine("4 — Изменить банк сотрудника");
            Console.WriteLine("5 — Добавить учёную степень");
            Console.WriteLine("6 — Добавить сертификат английского");
            Console.WriteLine("0 — Выход");
        }

        private static void CreateEmployee(EmployeeRegistry registry)
        {
            Console.Write("Имя сотрудника: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не должно быть пустым.\n");
                return;
            }

            Console.Write("Базовая зарплата: ");
            if (!double.TryParse(Console.ReadLine(), out double salary) || salary < 0)
            {
                Console.WriteLine("Некорректная зарплата.\n");
                return;
            }

            Console.WriteLine("Выберите должность:");
            Console.WriteLine("1 — Инженер");
            Console.WriteLine("2 — Менеджер");
            Console.WriteLine("3 — Учёный");
            Console.Write("Ваш выбор: ");

            if (!int.TryParse(Console.ReadLine(), out int position))
            {
                Console.WriteLine("Некорректный номер должности.\n");
                return;
            }

            if (position < 1 || position > 3)
            {
                Console.WriteLine("Такой должности нет.\n");
                return;
            }

            IBankService bank = SelectBank();
            if (bank == null)
                return;

            Employee employee;

            switch (position)
            {
                case 1:
                    employee = new Engineer(name, salary, bank);
                    break;
                case 2:
                    employee = new Manager(name, salary, bank);
                    break;
                case 3:
                    employee = new Scientist(name, salary, bank);
                    break;
                default:
                    return;
            }

            registry.Add(employee);
            Console.WriteLine("Сотрудник добавлен.\n");
        }

        private static void DeleteEmployee(EmployeeRegistry registry)
        {
            Employee employee = SelectEmployee(registry);
            if (employee == null)
                return;

            if (registry.Remove(employee))
                Console.WriteLine("Сотрудник удалён.\n");
            else
                Console.WriteLine("Не удалось удалить сотрудника.\n");
        }

        private static void ShowEmployees(EmployeeRegistry registry)
        {
            List<Employee> employees = registry.GetAll();

            if (employees.Count == 0)
            {
                Console.WriteLine("Список сотрудников пуст.\n");
                return;
            }

            for (int i = 0; i < employees.Count; i++)
            {
                Employee employee = employees[i];

                Console.WriteLine("\n" + (i + 1) + ". " + employee.Name);
                Console.WriteLine("Информация: " + employee.GetInfo());
                Console.WriteLine("Банк: " + employee.BankService.Name);
                Console.WriteLine("Базовая зарплата: " + employee.BaseSalary.ToString("F2"));
                Console.WriteLine("К выплате: " + employee.CalculateSalary().ToString("F2"));
            }

            Console.WriteLine();
        }

        private static void ChangeEmployeeBank(EmployeeRegistry registry)
        {
            Employee employee = SelectEmployee(registry);
            if (employee == null)
                return;

            IBankService bank = SelectBank();
            if (bank == null)
                return;

            registry.ChangeBank(employee, bank);
            Console.WriteLine("Банк сотрудника изменён.\n");
        }

        private static void AddAcademicDegree(EmployeeRegistry registry)
        {
            Employee employee = SelectEmployee(registry);
            if (employee == null)
                return;

            Console.Write("Название диссертации: ");
            string title = Console.ReadLine();

            Console.Write("Год защиты: ");
            if (!int.TryParse(Console.ReadLine(), out int year) || year <= 0)
            {
                Console.WriteLine("Некорректный год.\n");
                return;
            }

            Console.Write("Область науки: ");
            string scienceArea = Console.ReadLine();

            registry.AddAcademicDegree(employee, title, year, scienceArea);
            Console.WriteLine("Учёная степень добавлена.\n");
        }

        private static void AddEnglishCertificate(EmployeeRegistry registry)
        {
            Employee employee = SelectEmployee(registry);
            if (employee == null)
                return;

            Console.Write("Название экзамена: ");
            string examTitle = Console.ReadLine();

            Console.Write("Год получения сертификата: ");
            if (!int.TryParse(Console.ReadLine(), out int year) || year <= 0)
            {
                Console.WriteLine("Некорректный год.\n");
                return;
            }

            registry.AddEnglishCertificate(employee, examTitle, year);
            Console.WriteLine("Сертификат добавлен.\n");
        }

        private static Employee SelectEmployee(EmployeeRegistry registry)
        {
            List<Employee> employees = registry.GetAll();

            if (employees.Count == 0)
            {
                Console.WriteLine("Список сотрудников пуст.\n");
                return null;
            }

            Console.WriteLine("Выберите сотрудника:");
            for (int i = 0; i < employees.Count; i++)
                Console.WriteLine((i + 1) + " — " + employees[i].Name);

            Console.Write("Номер сотрудника: ");
            if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 || number > employees.Count)
            {
                Console.WriteLine("Некорректный номер сотрудника.\n");
                return null;
            }

            return employees[number - 1];
        }

        private static IBankService SelectBank()
        {
            Console.WriteLine("Выберите банк:");
            Console.WriteLine("1 - Сбербанк (комиссия 1%)");
            Console.WriteLine("2 - Газпромбанк (комиссия 1,5%)");
            Console.Write("Ваш выбор: ");

            if (!int.TryParse(Console.ReadLine(), out int bankChoice))
            {
                Console.WriteLine("Некорректный номер банка.\n");
                return null;
            }

            switch (bankChoice)
            {
                case 1:
                    return new Sberbank();
                case 2:
                    return new Gazprombank();
                default:
                    Console.WriteLine("Неизвестный банк.\n");
                    return null;
            }
        }
    }
}
