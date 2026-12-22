namespace Лаба_6
{
    internal class Gazprombank : IBankService
    {
        private const double Commission = 0.015;

        public string Name
        {
            get
            {
                return "Газпромбанк";
            }
        }
        /// <summary>
        /// Реализует стратегию расчёта зарплаты с комиссией Газпромбанка в размере 1.5%
        /// </summary>
        /// <param name="baseSalary"></param>
        /// <returns></returns>
        public double CalculateSalary(double baseSalary)
        {
            return baseSalary * (1 - Commission);
        }
    }
}
