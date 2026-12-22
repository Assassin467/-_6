namespace Лаба_6
{
    internal class Engineer : Employee
    {
        public Engineer(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService, new EmployeeInfo("Инженер"))
        {
        }
    }
}
