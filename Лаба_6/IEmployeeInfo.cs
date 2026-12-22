namespace Лаба_6
{
    /// <summary>
    /// Общий интерфейс для формирования текстовой информации о сотруднике.
    /// </summary>
    internal interface IEmployeeInfo
    {
        /// <summary>
        /// Возвращает информацию о сотруднике
        /// </summary>
        /// <returns> Возвращает строку с должностью сотрудника</returns>
        string GetInfo();
    }
}
