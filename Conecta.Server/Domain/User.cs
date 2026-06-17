namespace Conecta.Server.Domain
{
    public class User : Entity
    {
        private string Name { get; set; }
        private string Email { get; set; }
        private string Password { get; set; }
        private bool IsActive { get; set; } = false;
        private Address[] Addresses { get; set; }
        private Phone[] Phones { get; set; }


        protected User(string name, string email, string password, bool active)
        {
            Name = name;
            Email = email;
            Password = password;
            IsActive = true;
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
        }

        public void ChangePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
                throw new ArgumentException("New password hash cannot be null or whitespace.", nameof(newPasswordHash));
            Password = newPasswordHash;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}