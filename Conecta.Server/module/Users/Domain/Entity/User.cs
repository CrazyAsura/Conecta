using System;
using Conecta.Server.Module.Common.Domain;

namespace Conecta.Server.Module.Users.Domain.Entities
{
    public class User : Entity
    {
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public bool IsActive { get; private set; }

        // Private constructor for EF Core / deserialization
        private User() : base() { }

        public User(string name, string email, string passwordHash) : base()
        {
            ValidateName(name);
            ValidateEmail(email);
            ValidatePasswordHash(passwordHash);

            Name = name;
            Email = email;
            PasswordHash = passwordHash;
            IsActive = true;
        }

        public static User Create(string name, string email, string passwordHash)
        {
            return new User(name, email, passwordHash);
        }

        public void UpdateName(string newName)
        {
            ValidateName(newName);
            Name = newName;
            SetUpdatedAt(DateTime.UtcNow);
        }

        public void UpdateEmail(string newEmail)
        {
            ValidateEmail(newEmail);
            Email = newEmail;
            SetUpdatedAt(DateTime.UtcNow);
        }

        public void UpdatePassword(string newPasswordHash)
        {
            ValidatePasswordHash(newPasswordHash);
            PasswordHash = newPasswordHash;
            SetUpdatedAt(DateTime.UtcNow);
        }

        public void Activate()
        {
            if (!IsActive)
            {
                IsActive = true;
                SetUpdatedAt(DateTime.UtcNow);
            }
        }

        public void Deactivate()
        {
            if (IsActive)
            {
                IsActive = false;
                SetUpdatedAt(DateTime.UtcNow);
            }
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));
            if (name.Length < 3)
                throw new ArgumentException("Name must be at least 3 characters long.", nameof(name));
        }

        private static void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));
            if (!email.Contains("@") || !email.Contains("."))
                throw new ArgumentException("Invalid email format.", nameof(email));
        }

        private static void ValidatePasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash cannot be null or empty.", nameof(passwordHash));
        }
    }
}
