using System;
namespace Лаба_6
{
    /// <summary>
    /// Базовый декоратор. Оборачивает только объект с текстовой информацией.
    /// </summary>
    internal abstract class EmployeeInfoDecorator : IEmployeeInfo
    {
        private readonly IEmployeeInfo Info;

        protected EmployeeInfoDecorator(IEmployeeInfo info)
        {
            if (info == null)
                throw new ArgumentNullException("info");

            Info = info;
        }
        /// <summary>
        /// Возвращает информацию о сотруднике
        /// </summary>
        /// <returns> Возвращает строку с информацией о сотруднике</returns>
        public virtual string GetInfo()
        {
            return Info.GetInfo();
        }
    }
}
