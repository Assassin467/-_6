namespace Лаба_6
{
    /// <summary>
    /// Базовая информация о сотруднике — его должность.
    /// </summary>
    internal class EmployeeInfo : IEmployeeInfo
    {
        public EmployeeInfo(string position)
        {
            Position = position;
        }

        public string Position { get; private set; }

        public string GetInfo()
        {
            return Position;
        }
    }
}
