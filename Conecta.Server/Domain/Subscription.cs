namespace Conecta.Server.Domain
{
    public class Subscription : Entity
    {
        private Protocol Protocol { get; set; }
        private string SubscriptionName { get; set; } = string.Empty;
        private JobVacancy JobVacancy { get; set; }


        public Subscription(string subscriptionName, JobVacancy jobVacancy)
        {
            SubscriptionName = subscriptionName;
            JobVacancy = jobVacancy;
        }

        public static Subscription CreateSubscription(string subscriptionName, DateTime expirationDate)
        {
            if (string.IsNullOrWhiteSpace(subscriptionName))
                throw new ArgumentException("Nome da assinatura não pode ser nulo ou vazio.", nameof(subscriptionName));
            if (expirationDate == DateTime.MinValue)
                throw new ArgumentException("Data de expiração não pode ser inválida.", nameof(expirationDate));
            var jobVacancy = JobVacancy.CreateJobVacancy($"JobVacancy-{new Random().Next(1000, 9999)}", expirationDate);
            return new Subscription(subscriptionName, jobVacancy);
        }

    }
}
