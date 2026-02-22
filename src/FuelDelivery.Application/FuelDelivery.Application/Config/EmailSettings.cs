namespace FuelDelivery.Application.Config
{
    public class EmailSettings
    {
        public string Host { get; init; } = default!;
        public int Port { get; init; }
        public string Username { get; init; } = default!;
        public string Password { get; init; } = default!;
        public string FromEmail { get; init; } = default!;
        public string FromName { get; init; } = default!;
        public bool UseSsl { get; init; }
    }
}
