namespace DriveNow.Services;

public class AuthService
{
    private record DemoUser(string Username, string Password, string FullName, string Role);

    private static readonly List<DemoUser> _users =
    [
        new("admin", "DriveNow123", "Alex Morgan", "Manager"),
        new("staff", "Rentals123", "Jamie Taylor", "Rental Staff")
    ];

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(CurrentUsername);
    public string? CurrentUsername { get; private set; }
    public string? CurrentFullName { get; private set; }
    public string? CurrentRole { get; private set; }

    public event Action? OnAuthStateChanged;

    public bool Login(string username, string password)
    {
        var cleanUsername = username.Trim();
        var match = _users.FirstOrDefault(u =>
            u.Username.Equals(cleanUsername, StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);

        if (match is null)
        {
            return false;
        }

        CurrentUsername = match.Username;
        CurrentFullName = match.FullName;
        CurrentRole = match.Role;
        OnAuthStateChanged?.Invoke();
        return true;
    }

    public void Logout()
    {
        CurrentUsername = null;
        CurrentFullName = null;
        CurrentRole = null;
        OnAuthStateChanged?.Invoke();
    }
}