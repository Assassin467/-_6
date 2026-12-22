namespace Лаба_6
{
    /// <summary>
    /// Декоратор, добавляющий сведения о сертификате английского языка.
    /// </summary>
    internal class IntermediateEnglishCertificate : EmployeeInfoDecorator
    {
        public IntermediateEnglishCertificate(IEmployeeInfo info, string examinationTitle, int yearOfCertificate) : base(info)
        {
            ExaminationTitle = examinationTitle;
            YearOfCertificate = yearOfCertificate;
        }

        public string ExaminationTitle { get; private set; }
        public int YearOfCertificate { get; private set; }
        /// <summary>
        /// Дополняет информацию обёрнутого объекта сведениями о сертификате английского языка.
        /// </summary>
        /// <returns>Расширенная информация о сотруднике.</returns>
        public override string GetInfo()
        {
            return base.GetInfo() + "\nСертификат английского: " + ExaminationTitle + ", год получения: " + YearOfCertificate + ", уровень: Intermediate";
        }
    }
}
