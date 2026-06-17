namespace Conecta.Server.Domain
{
    public class Curriculum
    {
        private Guid Id { get; set; } = Guid.NewGuid();
        private string? URLCurriculum { get; set; }
        private DateTime CreatedAt { get; set; }
        private DateTime UpdateAt { get; set; }
    }
}
