namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface ICustomerLoginManagementService
{
    bool UnlockAccount(int customerId);
    bool SetActiveStatus(int customerId, bool isActive);
    bool ResetPassword(int customerId, string newPassword);
    CustomerLogin? GetLoginStatus(int customerId);
}
