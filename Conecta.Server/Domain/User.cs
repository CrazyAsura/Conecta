namespace Conecta.Server.Domain
{
    public class User : Entity
    {
        protected string Name { get; set; }
        protected string Email { get; set; }
        protected string Password { get; set; }
        protected bool IsActive { get; set; } = false;
        protected List<Address> Addresses { get; set; }
        protected List<Phone> Phones { get; set; }


        protected User(string name, string email, string password, bool active)
        {
            Name = name;
            Email = email;
            Password = password;
            IsActive = true;
            Addresses = new List<Address>();
            Phones = new List<Phone>();
        }

        public static User Create(string name, string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or whitespace.", nameof(email));

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash cannot be null or whitespace.", nameof(passwordHash));

            return new User(name, email, passwordHash, true);
        }

        public void Update(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or whitespace.", nameof(email));

            Name = name;
            Email = email;
            RegisterUpdate();
        }

        public void ChangePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
                throw new ArgumentException("New password hash cannot be null or whitespace.", nameof(newPasswordHash));
            Password = newPasswordHash;
            RegisterUpdate();
        }

        public void Deactivate()
        {
            IsActive = false;
            RegisterUpdate();
        }
    }
}