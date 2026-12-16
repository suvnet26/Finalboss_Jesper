namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface IAdminAuthService
{
    Admin? Login(string ssn, string password);
    bool ChangePassword(int adminId, string currentPassword, string newPassword);
}