namespace MasterAdmin.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Username { get; private set; }
    public string Password { get; private set; }
    public string FullName { get; private set; }
    public string? Email { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsActive { get; private set; }

    public User(string username, string password, string fullName, string? email)
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Password = password ?? throw new ArgumentNullException(nameof(password));
        FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
        Email = email; // Email can be null
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    // Private constructor for EF Core
    private User() { }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void UpdateFullName(string newFullName)
    {
        if (string.IsNullOrWhiteSpace(newFullName))
            throw new ArgumentException("Name cannot be empty or whitespace.", nameof(newFullName));

        FullName = newFullName;
    }
}