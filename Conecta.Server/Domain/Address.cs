namespace Conecta.Server.Domain
{
    internal class Address : Entity
    {
        private string ZipCode { get; set; }
        private int Number { get; set; }
        private string Street { get; set; }
        private string Neighborhood { get; set; }
        private string City { get; set; }
        private string State { get; set; }
        private string Country { get; set; }

        protected Address( string zipCode, int number, string street, string neighborhood, string city, string state, string country)
        {
            ZipCode = zipCode;
            Number = number;
            Street = street;
            Neighborhood = neighborhood;
            City = city;
            State = state;
            Country = country;
        }

        public static Address CreateAddress(string zipCode, int number, string street, string neighborhood, string city, string state, string country)
        {
            if (string.IsNullOrWhiteSpace(zipCode))
                throw new ArgumentException("CEP não pode ser nulo ou vazio.", nameof(zipCode));
            if (number <= 0)
                throw new ArgumentException("Número deve ser um inteiro positivo.", nameof(number));
            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Rua não pode ser nula ou vazia.", nameof(street));
            if (string.IsNullOrWhiteSpace(neighborhood))
                throw new ArgumentException("Bairro não pode ser nulo ou vazio.", nameof(neighborhood));
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("Cidade não pode ser nula ou vazia.", nameof(city));
            if (string.IsNullOrWhiteSpace(state))
                throw new ArgumentException("Estado não pode ser nulo ou vazio.", nameof(state));
            if (string.IsNullOrWhiteSpace(country))
                throw new ArgumentException("País não pode ser nulo ou vazio.", nameof(country));

            return new Address( zipCode, number, street, neighborhood, city, state, country);
        }

        public static void UpdateAddress(Address address, string zipCode, int number, string street, string neighborhood, string city, string state, string country)
        {
            if (address == null)
                throw new ArgumentNullException(nameof(address), "Endereço não pode ser nulo.");
            if (string.IsNullOrWhiteSpace(zipCode))
                throw new ArgumentException("CEP não pode ser nulo ou vazio.", nameof(zipCode));
            if (number <= 0)
                throw new ArgumentException("Número deve ser um inteiro positivo.", nameof(number));
            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Rua não pode ser nula ou vazia.", nameof(street));
            if (string.IsNullOrWhiteSpace(neighborhood))
                throw new ArgumentException("Bairro não pode ser nulo ou vazio.", nameof(neighborhood));
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("Cidade não pode ser nula ou vazia.", nameof(city));
            if (string.IsNullOrWhiteSpace(state))
                throw new ArgumentException("Estado não pode ser nulo ou vazio.", nameof(state));
            if (string.IsNullOrWhiteSpace(country))
                throw new ArgumentException("País não pode ser nulo ou vazio.", nameof(country));

            address.ZipCode = zipCode;
            address.Number = number;
            address.Street = street;
            address.Neighborhood = neighborhood;
            address.City = city;
            address.State = state;
            address.Country = country;
        }
    }
}