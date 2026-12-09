namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface IAdminRepo
{
    int CreateWithLogin(Admin admin, string passwordHash);
    Admin? GetById(int id);
    Admin? GetBySsn(string ssn);
    Admin? GetByEmail(string email);
    IEnumerable<Admin> GetAll();
    void Update(Admin admin);
}