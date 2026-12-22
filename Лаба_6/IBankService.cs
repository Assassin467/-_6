namespace Лаба_6
{
    /// <summary>
    /// Интерфейс стратегии расчёта зарплаты с учётом комиссии банка.
    /// </summary>
    internal interface IBankService
    {
        string Name { get; }

        /// <summary>
        /// Рассчитывает зарплату после вычета банковской комиссии.
        /// </summary>
        /// <param name="baseSalary">Базовая зарплата сотрудника.</param>
        /// <returns>Зарплата после вычета комиссии.</returns>
        double CalculateSalary(double baseSalary);
    }
}
