namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using Internetbank.Core.Validation;

// sköter inloggningen för kunder
public class CustomerAuthService : ICustomerAuthService
{
    private readonly ICustomerLoginRepo _customerLoginRepo;
    private readonly ICustomerRepo _customerRepo;
    private readonly IPasswordHasher _passwordHasher;

    public CustomerAuthService(ICustomerLoginRepo customerLoginRepo, ICustomerRepo customerRepo, IPasswordHasher passwordHasher)
    {
        _customerLoginRepo = customerLoginRepo;
        _customerRepo = customerRepo;
        _passwordHasher = passwordHasher;
    }

    // kollar personnummer och lösenord, returnerar kunden om det stämmer annars null
    public Customer? Login(string ssn, string password)
    {
        if (string.IsNullOrWhiteSpace(ssn) || string.IsNullOrWhiteSpace(password))
            return null;

        // fixar personnumret ifall man glömde bindestrecket och hämtar login-raden från databasen
        CustomerLogin? login = _customerLoginRepo.GetBySsn(SsnValidator.NormalizeForLookup(ssn));
        if (login is null)
            return null;

        // kollar om kontot är avstängt eller tillfälligt låst efter för många fel
        if (!login.IsActive)
            throw new InvalidOperationException("Det här kontot är inaktiverat.");

        if (login.IsLocked())
            throw new InvalidOperationException($"Kontot är låst till {login.LockedUntil?.ToLocalTime():yyyy-MM-dd HH:mm}.");

        // jämför lösenordet man skrev in med det hashade lösenordet i databasen
        bool isValid = _passwordHasher.VerifyPassword(login.PasswordHash, password);
        if (!isValid)
        {
            // fel lösenord -> räkna upp misslyckade försök och spara i databasen
            login.RecordFailedLogin();
            _customerLoginRepo.Update(login);
            return null;
        }

        // rätt lösenord -> nollställ fel och uppdatera senaste inloggning
        login.RecordSuccessfulLogin();
        _customerLoginRepo.Update(login);

        return _customerRepo.GetById(login.CustomerId);
    }

    
    public bool ChangePassword(int customerId, string currentPassword, string newPassword)
    {
        throw new NotImplementedException();
    }

}

