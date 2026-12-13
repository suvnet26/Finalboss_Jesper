namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;

public class CustomerAuthService : ICustomerAuthService
{
    ICustomerLoginRepo _customerLoginRepo;
    ICustomerRepo _customerRepo;
    IPasswordHasher _passwordHasher;

    public CustomerAuthService(ICustomerLoginRepo customerLoginRepo, ICustomerRepo customerRepo, IPasswordHasher passwordHasher)
    {
        _customerLoginRepo = customerLoginRepo;
        _customerRepo = customerRepo;
        _passwordHasher = passwordHasher;
    }

    public Customer? Login(string ssn, string password)
    {
        throw new NotImplementedException();
    }

    
    public bool ChangePassword(int customerId, string currentPassword, string newPassword)
    {
        throw new NotImplementedException();
    }

}

