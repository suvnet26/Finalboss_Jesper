namespace Internetbank.Core;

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
        AdminId = adminId;
        LastLogin = null;
        FailedAttempts = 0;
        PasswordHash = passwordHash;
        LockedUntil = null;
        IsActive = true;
    }

    public void UpdatePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
    }
}