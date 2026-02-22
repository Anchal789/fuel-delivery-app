namespace FuelDelivery.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }

        public string UserName { get; private set; } = default!;
        public string Email { get; private set; } = default!;
        public bool EmailConfirmed { get; private set; }
        public bool IsActive { get; private set; }

        public string? FirstName { get; private set; }
        public string? LastName { get; private set; }

        public string? AuthProvider { get; private set; }
        public string? ProviderSubject { get; private set; }

        // Audit
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        private User() { }

        public static User Create(string userName, string email)
        {
            return new User
            {
                Id = Guid.NewGuid(),
                UserName = userName,
                Email = email,
                IsActive = false,
                EmailConfirmed = false,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
        }

        public void Activate()
        {
            EmailConfirmed = true;
            IsActive = true;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
