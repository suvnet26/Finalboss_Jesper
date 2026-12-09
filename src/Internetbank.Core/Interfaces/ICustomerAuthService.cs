namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface ICustomerAuthService
{
    Customer? Login(string ssn, string password);
    bool ChangePassword(int customerId, string currentPassword, string newPassword);
}