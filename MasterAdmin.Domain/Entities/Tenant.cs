using MasterAdmin.Domain.Exceptions;

namespace MasterAdmin.Domain.Entities
{
    public class Tenant
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Type { get; private set; }
        public string Server { get; private set; }
        public string DatabaseName { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        public Tenant(string name, string type, string server, string databaseName, string username, string password)
        {
            if (!new[] { "ADM", "CON", "NOM" }.Contains(type))
                throw new DomainException("Connection type must be ADM, CON, or NOM.");

            Name = name ?? throw new ArgumentNullException(nameof(name));
            Type = type;
            Server = server ?? throw new ArgumentNullException(nameof(server));
            DatabaseName = databaseName ?? throw new ArgumentNullException(nameof(databaseName));
            Username = username ?? throw new ArgumentNullException(nameof(username));
            Password = password ?? throw new ArgumentNullException(nameof(password));
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        // Constructor privado para EF Core
        private Tenant() { }

        // Métodos de comportamiento
        public void Update(string name, string server, string databaseName, string username, string password)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Server = server ?? throw new ArgumentNullException(nameof(server));
            DatabaseName = databaseName ?? throw new ArgumentNullException(nameof(databaseName));
            Username = username ?? throw new ArgumentNullException(nameof(username));
            Password = password ?? throw new ArgumentNullException(nameof(password));
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public string BuildConnectionString()
        {
            return $"Server={Server};Database={DatabaseName};User Id={Username};Password={Password};TrustServerCertificate=True;";
        }
    }
}