namespace Conecta.Server.Domain
{
    public class Protocol : Entity
    {
        private string ProtocolName;
        private string RandomProtocol;
        private Subscription Subscription;
        public Protocol( string protocolName, string randomProtocol, Subscription subscription )
        {
            ProtocolName = protocolName;
            RandomProtocol = randomProtocol;
            Subscription = subscription;
        }

        public static Protocol CreateProtocol(string protocolName, string randomProtocol, Subscription subscription)
        {
            if (string.IsNullOrWhiteSpace(protocolName))
                throw new ArgumentException("Nome do protocolo não pode ser nulo ou vazio.", nameof(protocolName));
            if (string.IsNullOrWhiteSpace(randomProtocol))
                throw new ArgumentException("Protocolo aleatório não pode ser nulo ou vazio.", nameof(randomProtocol));
            if (subscription == null)
                throw new ArgumentNullException(nameof(subscription), "Assinatura não pode ser nula.");
            return new Protocol(protocolName, randomProtocol, subscription);
        }

        public static void UpdateProtocol(Protocol protocol, string protocolName, string randomProtocol, Subscription subscription)
        {
            if (protocol == null)
                throw new ArgumentNullException(nameof(protocol), "Protocolo não pode ser nulo.");
            if (string.IsNullOrWhiteSpace(protocolName))
                throw new ArgumentException("Nome do protocolo não pode ser nulo ou vazio.", nameof(protocolName));
            if (string.IsNullOrWhiteSpace(randomProtocol))
                throw new ArgumentException("Protocolo aleatório não pode ser nulo ou vazio.", nameof(randomProtocol));
            if (subscription == null)
                throw new ArgumentNullException(nameof(subscription), "Assinatura não pode ser nula.");
            protocol.ProtocolName = protocolName;
            protocol.RandomProtocol = randomProtocol;
            protocol.Subscription = subscription;
        }

        public static Protocol CreateRandomProtocol()
        {
            var random = new Random();
            var protocolName = $"Protocol-{random.Next(1000, 9999)}";
            var randomProtocol = $"RP-{random.Next(100000, 999999)}";
            var subscription = Subscription.CreateSubscription($"Subscription-{random.Next(1000, 9999)}", DateTime.Now.AddDays(random.Next(1, 365)));
            return CreateProtocol(protocolName, randomProtocol, subscription);   
        }

    }
}