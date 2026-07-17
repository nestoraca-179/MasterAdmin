namespace MasterAdmin.Domain.Entities
{
    public class AuditLog
    {
        public int Id { get; private set; }
        public string Username { get; private set; }
        public string Action { get; private set; }
        public string? Details { get; private set; }
        public DateTime Timestamp { get; private set; }
        public string IpAddress { get; private set; }

        public AuditLog(string username, string action, string? details, string ipAddress)
        {
            Username = username ?? throw new ArgumentNullException(nameof(username));
            Action = action ?? throw new ArgumentNullException(nameof(action));
            Details = details;
            IpAddress = ipAddress ?? throw new ArgumentNullException(nameof(ipAddress));
            Timestamp = DateTime.UtcNow;
        }

        private AuditLog() { } // Para EF Core
    }
}