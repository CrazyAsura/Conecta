namespace Conecta.Server.Domain
{
    public class Document : Entity
    {

        protected string Title { get; set; } = string.Empty;
        protected string? URLCurriculum { get; set; }

        protected Document( string title, string? urlCurriculum)
        {
            Title = title;
            URLCurriculum = urlCurriculum;
        }
    }
}
