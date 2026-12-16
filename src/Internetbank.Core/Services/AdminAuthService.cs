namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using Internetbank.Core.Validation;

// sköter inloggning för admins (funkar i princip likadant som CustomerAuthService)
public class AdminAuthService : IAdminAuthService
{
    private readonly IAdminLoginRepo _adminLoginRepo;
    private readonly IAdminRepo _adminRepo;
    private readonly IPasswordHasher _passwordHasher;

    public AdminAuthService(IAdminLoginRepo adminLoginRepo, IAdminRepo adminRepo, IPasswordHasher passwordHasher)
    {
        _adminLoginRepo = adminLoginRepo;
        _adminRepo = adminRepo;
        _passwordHasher = passwordHasher;
    }

    public Admin? Login(string ssn, string password)
    {
        if (string.IsNullOrWhiteSpace(ssn) || string.IsNullOrWhiteSpace(password))
            return null;

        // hämtar admin-inloggningen med personnumret
        AdminLogin? login = _adminLoginRepo.GetBySsn(SsnValidator.NormalizeForLookup(ssn));
        if (login is null)
            return null;

        if (!login.IsActive)
            throw new InvalidOperationException("Det här kontot är inaktiverat.");

        if (login.IsLocked())
            throw new InvalidOperationException($"Kontot är låst till {login.LockedUntil?.ToLocalTime():yyyy-MM-dd HH:mm}.");

        // testar lösenordet mot hashen, misslyckas det så räknas det som ett fel-försök
        bool isValid = _passwordHasher.VerifyPassword(login.PasswordHash, password);
        if (!isValid)
        {
            login.RecordFailedLogin();
            _adminLoginRepo.Update(login);
            return null;
        }

        // lyckad inloggning, uppdaterar i databasen och skickar tillbaka admin-objektet
        login.RecordSuccessfulLogin();
        _adminLoginRepo.Update(login);

        return _adminRepo.GetById(login.AdminId);
    }

    public bool ChangePassword(int adminId, string currentPassword, string newPassword)
    {
        throw new NotImplementedException();
    }
}
