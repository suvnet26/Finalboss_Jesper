namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface IAdminLoginRepo
{
    AdminLogin? GetByAdminId(int adminId);
    AdminLogin? GetBySsn(string ssn);
    void Update(AdminLogin login);
}