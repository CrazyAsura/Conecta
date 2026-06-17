namespace Conecta.Server.Domain
{
    internal class Phone : Entity
    {
        private string DDI { get; set; }
        private string DDD { get; set; }
        private string Number { get; set; }

        private Phone()
        {
            DDI = string.Empty;
            DDD = string.Empty;
            Number = string.Empty;
        }

        private Phone(string ddi, string ddd, string number)
        {
            DDI = ddi;
            DDD = ddd;
            Number = number;
        }

        public static Phone CreatePhone(string ddi, string ddd, string number)
        {
            if (string.IsNullOrWhiteSpace(ddi))
                throw new ArgumentException("DDI não pode ser nulo ou vazio.", nameof(ddi));
            if (string.IsNullOrWhiteSpace(ddd))
                throw new ArgumentException("DDD não pode ser nulo ou vazio.", nameof(ddd));
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Número não pode ser nulo ou vazio.", nameof(number));

            return new Phone(ddi, ddd, number);
        }

        public static void UpdatePhone(Phone phone, string ddi, string ddd, string number)
        {
            if (phone == null)
                throw new ArgumentNullException(nameof(phone), "Telefone não pode ser nulo.");
            if (string.IsNullOrWhiteSpace(ddi))
                throw new ArgumentException("DDI não pode ser nulo ou vazio.", nameof(ddi));
            if (string.IsNullOrWhiteSpace(ddd))
                throw new ArgumentException("DDD não pode ser nulo ou vazio.", nameof(ddd));
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Número não pode ser nulo ou vazio.", nameof(number));

            phone.DDI = ddi;
            phone.DDD = ddd;
            phone.Number = number;
        }
    }
}