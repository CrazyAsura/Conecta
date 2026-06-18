namespace Conecta.Server.Domain
{
    public class CoverLetter : Document
    {
        private CoverLetter( string title, string? urlCurriculum) : base(title, urlCurriculum)
        {
            Title = title;
            URLCurriculum = urlCurriculum;
        }

        public CoverLetter CreateCoverLetter(string title, string? urlCurriculum)
        {
            return new CoverLetter(title, urlCurriculum);
        }

        public void UpdateCoverLetter(string title, string? urlCurriculum)
        {
            Title = title;
            URLCurriculum = urlCurriculum;
            new CoverLetter(title, urlCurriculum);
            return;
        }
    }
}
