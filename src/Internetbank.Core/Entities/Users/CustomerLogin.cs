namespace Internetbank.Core.Entities.Users;

// håller koll på inloggningsuppgifter för en kund (hashat lösenord, felaktiga försök och om kontot är låst)
public class CustomerLogin
{
    public int CustomerId { get; private set; }
    public string PasswordHash { get; private set; }
    public DateTime? LastLogin { get; private set; }
    public int FailedAttempts { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public bool IsActive { get; private set; }

    // tom konstruktor som Dapper behöver
    private CustomerLogin()
    {
        PasswordHash = string.Empty;
    }

    public CustomerLogin(int customerId, string passwordHash)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);
        ArgumentException.ThrowIfNullOrEmpty(passwordHash);
        CustomerId = customerId;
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

    // när man lyckas logga in nollställs felaktiga försök och låsningen tas bort
    public void RecordSuccessfulLogin()
    {
        LastLogin = DateTime.UtcNow;
        FailedAttempts = 0;
        LockedUntil = null;
    }

    // räknar upp felaktiga försök och låser kontot i 15 min om man skrivit fel 3 gånger
    public void RecordFailedLogin()
    {
        FailedAttempts++;
        if (FailedAttempts >= 3)
        {
            LockedUntil = DateTime.UtcNow.AddMinutes(15);
        }
    }

    // kollar om kontot fortfarande är låst just nu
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