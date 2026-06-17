namespace Conecta.Server.Domain
{
    public class JobVacancy : Entity
    {
        private string Title { get; set; }
        private string Description { get; set; }
        private Job Job { get; set; }
        private DateTime ExpirationDate { get; set; } = DateTime.UtcNow;
        public static JobVacancy CreateJobVacancy(string title, DateTime expirationDate)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Título da vaga não pode ser nulo ou vazio.", nameof(title));
            if (expirationDate == DateTime.MinValue)
                throw new ArgumentException("Data de expiração não pode ser inválida.", nameof(expirationDate));
            return new JobVacancy
            {
                Title = title,
                ExpirationDate = expirationDate
            };
        }

    }
}
