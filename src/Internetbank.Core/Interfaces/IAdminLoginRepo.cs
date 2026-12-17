namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface IAdminLoginRepo
{
    AdminLogin? GetBySsn(string ssn);
    void Update(AdminLogin login);
}