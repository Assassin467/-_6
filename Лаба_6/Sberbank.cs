namespace Лаба_6
{
    internal class Sberbank : IBankService
    {
        private const double Commission = 0.01;

        public string Name
        {
            get
            {
                return "Сбербанк";
            }
        }
        /// <summary>
        /// Реализует стратегию расчёта зарплаты с комиссией Сбербанка в размере 1%
        /// </summary>
        /// <param name="baseSalary"></param>
        /// <returns></returns>
        public double CalculateSalary(double baseSalary)
        {
            return baseSalary * (1 - Commission);
        }
    }
}
