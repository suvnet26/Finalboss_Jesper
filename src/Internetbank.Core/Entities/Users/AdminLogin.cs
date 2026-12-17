namespace Internetbank.Core.Entities.Users;

// inloggningsdata för admin (funkar på samma sätt som CustomerLogin)
public class AdminLogin
{
    public int AdminId { get; private set; }
    public string PasswordHash { get; private set; }
    public DateTime? LastLogin { get; private set; }
    public int FailedAttempts { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public bool IsActive { get; private set; }
    // tom konstruktor för Dapper
    private AdminLogin()
    {
        PasswordHash = string.Empty;
    }
    public AdminLogin(int adminId, string passwordHash)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(adminId);
        ArgumentException.ThrowIfNullOrEmpty(passwordHash);
        AdminId = adminId;
        LastLogin = null;
        FailedAttempts = 0;
        PasswordHash = passwordHash;
        LockedUntil = null;
        IsActive = true;
    }

    public void UpdatePassword(string newPasswordHash)
    {
        ArgumentException.ThrowIfNullOrEmpty(newPasswordHash);
        PasswordHash = newPasswordHash;
    }

    // lyckad inloggning -> nollställ fel och spara tiden
    public void RecordSuccessfulLogin()
    {
        LastLogin = DateTime.UtcNow;
        FailedAttempts = 0;
        LockedUntil = null;
    }

    // misslyckad inloggning -> låser kontot i 15 minuter efter 3 fel
    public void RecordFailedLogin()
    {
        FailedAttempts++;
        if (FailedAttempts >= 3)
        {
            LockedUntil = DateTime.UtcNow.AddMinutes(15);
        }
    }

    public bool IsLocked()
    {
        return LockedUntil.HasValue && LockedUntil.Value > DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}