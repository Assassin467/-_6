namespace Лаба_6
{
    internal class Manager : Employee
    {
        public Manager(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService, new EmployeeInfo("Менеджер"))
        {
        }
    }
}
