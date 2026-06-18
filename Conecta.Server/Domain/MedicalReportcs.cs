namespace Conecta.Server.Domain
{
    public class MedicalReportcs : Document
    {
        private bool IsPCD { get; set; }

        public MedicalReportcs(bool isPCD, string title, string? urlCurriculum) : base(title, urlCurriculum)
        {
            IsPCD = isPCD;
            Title = title;
            URLCurriculum = urlCurriculum;
        }

        public MedicalReportcs CreateMedicalReport(bool isPCD, string title, string? urlCurriculum)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Titulo não pode ser vazio.", nameof(title));

            if (urlCurriculum != null && !Uri.IsWellFormedUriString(urlCurriculum, UriKind.Absolute))
                throw new ArgumentException("URL do currículo não é válida.", nameof(urlCurriculum));
            return new MedicalReportcs(isPCD, title, urlCurriculum);
        }

        public void UpdateMedicalReport(bool isPCD, string title, string? urlCurriculum)
        {
            IsPCD = isPCD;
            Title = title;
            URLCurriculum = urlCurriculum;
            new MedicalReportcs(isPCD, title, urlCurriculum);
            return;
        }
    }
}
