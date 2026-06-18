namespace Conecta.Server.Domain
{
    public class Curriculum : Document
    {

        private Curriculum(string title, string? urlCurriculum, Candidate candidate)
            : base(title, urlCurriculum)
        {
            Title = title;
            URLCurriculum = urlCurriculum;

        }

        public Curriculum CreateCurriculum(string title, string? urlCurriculum, Candidate candidate)
        {
            return new Curriculum(title, urlCurriculum, candidate);
        }

        public void UpdateCurriculum(string title, string? urlCurriculum)
        {
            Title = title;
            URLCurriculum = urlCurriculum;
            new Curriculum(title, urlCurriculum, null);
            return;
        }

        
    }
}
