namespace Лаба_6
{
    internal class Scientist : Employee
    {
        public Scientist(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService, new EmployeeInfo("Учёный"))
        {
        }
    }
}
