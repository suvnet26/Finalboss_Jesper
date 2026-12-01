namespace Internetbank.Core;

public class CustomerLogin
{
    public int CustomerId { get; private set; }
    public string PasswordHash { get; private set; }
    public DateTime LastLogin { get; private set; }
    public int FailedAttempts { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public bool IsActive {get; private set; }

    public CustomerLogin(int customerId, string passwordHash)
    {
        CustomerId = customerId;
        LastLogin = DateTime.MinValue;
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