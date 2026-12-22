namespace Лаба_6
{
    internal abstract class Employee
    {
        protected Employee(string name, double baseSalary, IBankService bankService, IEmployeeInfo info)
        {
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService;
            Info = info;
        }

        public string Name { get; set; }

        public double BaseSalary { get; set; }

        public IBankService BankService { get; set; }

        public IEmployeeInfo Info { get; set; }

        /// <summary>
        /// Возвращает должность и дополнительные сведения о сотруднике.
        /// </summary>
        public string GetInfo()
        {
            return Info.GetInfo();
        }

        /// <summary>
        /// Делегирует расчёт зарплаты выбранной банковской стратегии.
        /// </summary>
        public double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
