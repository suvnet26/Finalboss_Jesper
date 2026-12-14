namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using Internetbank.Core.Validation;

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

    public Customer? Login(string ssn, string password)
    {
        if (string.IsNullOrWhiteSpace(ssn) || string.IsNullOrWhiteSpace(password))
            return null;

        CustomerLogin? login = _customerLoginRepo.GetBySsn(SsnValidator.NormalizeForLookup(ssn));
        if (login is null)
            return null;

        if (!login.IsActive)
            throw new InvalidOperationException("Det här kontot är inaktiverat.");

        if (login.IsLocked())
            throw new InvalidOperationException($"Kontot är låst till {login.LockedUntil?.ToLocalTime():yyyy-MM-dd HH:mm}.");

        bool isValid = _passwordHasher.VerifyPassword(login.PasswordHash, password);
        if (!isValid)
        {
            login.RecordFailedLogin();
            _customerLoginRepo.Update(login);
            return null;
        }

        login.RecordSuccessfulLogin();
        _customerLoginRepo.Update(login);

        return _customerRepo.GetById(login.CustomerId);
    }

    
    public bool ChangePassword(int customerId, string currentPassword, string newPassword)
    {
        throw new NotImplementedException();
    }

}

