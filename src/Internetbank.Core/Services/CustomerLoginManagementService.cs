namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;

// inte klar än, tänkt för att kunna låsa upp kundkonton eller byta lösenord åt kunder
public class CustomerLoginManagementService : ICustomerLoginManagementService
{
    private readonly ICustomerLoginRepo _customerLoginRepo;
    private readonly IPasswordHasher _passwordHasher;

    public CustomerLoginManagementService(ICustomerLoginRepo customerLoginRepo, IPasswordHasher passwordHasher)
    {
        _customerLoginRepo = customerLoginRepo;
        _passwordHasher = passwordHasher;
    }

    public bool UnlockAccount(int customerId)
    {
        throw new NotImplementedException();
    }

    public bool SetActiveStatus(int customerId, bool isActive)
    {
        throw new NotImplementedException();
    }

    public bool ResetPassword(int customerId, string newPassword)
    {
        throw new NotImplementedException();
    }

    public CustomerLogin? GetLoginStatus(int customerId)
    {
        throw new NotImplementedException();
    }
}
