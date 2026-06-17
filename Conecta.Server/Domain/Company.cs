namespace Conecta.Server.Domain
{
    public class Company : User
    {
        private string CNPJ { get; set; } = string.Empty;
        private DateOnly CreationDate { get; set; }
        private string? Description { get; set; } = null;
        private string? LogoUrl { get; set; } = null;
        private int NumberOfEmployees { get; set; } = 0;
        public Company(Guid id, string name, string email, string passwordHash, string cnpj, DateOnly creationDate, string? description = null, string? logoUrl = null, int numberOfEmployees = 0)
            : base(name, email, passwordHash, true)
        {
            CNPJ = cnpj;
            CreationDate = creationDate;
            Description = description;
            LogoUrl = logoUrl;
            NumberOfEmployees = numberOfEmployees;
        }
    }
}