using System.Collections.Generic;
namespace Лаба_6
{
    /// <summary>
    /// Хранит сотрудников и выполняет операции над ними.
    /// </summary>
    internal class EmployeeRegistry
    {
        private readonly List<Employee> _employees = new List<Employee>();
        /// <summary>
        /// Добавляет сотрудника в коллекцию.
        /// </summary>
        /// <param name="employee">Добавляемый сотрудник.</param>
        public void Add(Employee employee)
        {
            if (employee != null)
                _employees.Add(employee);
        }
        /// <summary>
        /// Удаляет сотрудника из коллекции.
        /// </summary>
        /// <param name="employee">Удаляемый сотрудник.</param>
        public bool Remove(Employee employee)
        {
            return _employees.Remove(employee);
        }

        /// <summary>
        /// Возвращает копию списка. Сами объекты Employee остаются теми же.
        /// </summary>
        /// <returns>Список сотрудников.</returns>
        public List<Employee> GetAll()
        {
            return new List<Employee>(_employees);
        }
        /// <summary>
        /// Изменяет банк сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник.</param>
        /// <param name="newBank">Новый банк.</param>
        public void ChangeBank(Employee employee, IBankService newBank)
        {
            if (employee != null && newBank != null)
                employee.BankService = newBank;
        }
        /// <summary>
        /// Оборачивает дополнительную информацию декоратором учёной степени
        /// и заменяет соответствующий элемент коллекции.
        /// </summary>
        /// <param name="employee">Сотрудник.</param>
        /// <param name="title">Название диссертации.</param>
        /// <param name="year">Год защиты диссертации.</param>
        /// <param name="scienceArea">Область науки.</param>
        public void AddAcademicDegree(Employee employee, string title, int year, string scienceArea)
        {
            if (employee == null)
                return;

            employee.Info = new AcademicDegree(employee.Info, title, year, scienceArea);
        }
        /// <summary>
        /// Оборачивает дополнительную информацию декоратором сертификата
        /// английского языка и заменяет соответствующий элемент коллекции.
        /// </summary>
        /// <param name="employee">Сотрудник.</param>
        /// <param name="examTitle">Название экзамена.</param>
        /// <param name="year">Год получения сертификата.</param>
        public void AddEnglishCertificate(Employee employee, string examTitle, int year)
        {
            if (employee == null)
                return;

            employee.Info = new IntermediateEnglishCertificate(employee.Info, examTitle, year);
        }
    }
}
