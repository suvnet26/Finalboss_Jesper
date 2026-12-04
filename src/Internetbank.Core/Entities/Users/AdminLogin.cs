namespace Internetbank.Core.Entities.Users;

public class AdminLogin
{
    public int AdminId { get; private set; }
    public string PasswordHash { get; private set; }
    public DateTime? LastLogin { get; private set; }
    public int FailedAttempts { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public bool IsActive { get; private set; }
    private AdminLogin(){}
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

    public void RecordSuccessfulLogin()
    {
        LastLogin = DateTime.UtcNow;
        FailedAttempts = 0;
        LockedUntil = null;
    }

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