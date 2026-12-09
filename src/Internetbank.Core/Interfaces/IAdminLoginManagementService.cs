namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface IAdminLoginManagementService
{
    bool UnlockAccount(int adminId);
    bool SetActiveStatus(int adminId, bool isActive);
    bool ResetPassword(int adminId, string newPassword);
    AdminLogin? GetLoginStatus(int adminId);
}
