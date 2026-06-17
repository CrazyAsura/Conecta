namespace Conecta.Server.Domain
{
    public class Curriculum : Entity
    {
        private string? URLCurriculum { get; set; }
        private Candidate Candidate { get; set; }
    }
}
