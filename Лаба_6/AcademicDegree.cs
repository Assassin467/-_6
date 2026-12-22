namespace Лаба_6
{
    /// <summary>
    /// Декоратор, добавляющий сведения об учёной степени.
    /// </summary>
    internal class AcademicDegree : EmployeeInfoDecorator
    {
        public AcademicDegree(IEmployeeInfo info, string dissertationTitle, int year, string scienceArea) : base(info)
        {
            DissertationTitle = dissertationTitle;
            Year = year;
            ScienceArea = scienceArea;
        }

        public string DissertationTitle { get; private set; }
        public int Year { get; private set; }
        public string ScienceArea { get; private set; }
        /// <summary>
        /// Дополняет информацию обёрнутого объекта сведениями об ученой степени.
        /// </summary>
        /// <returns>Дополненная информация о сотруднике.</returns>
        public override string GetInfo()
        {
            return base.GetInfo() + "\nУчёная степень: диссертация '" + DissertationTitle + "', год защиты: " + Year + ", область науки: " + ScienceArea;
        }
    }
}
