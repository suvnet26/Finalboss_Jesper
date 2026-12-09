namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface IAdminService
{
    Admin RegisterAdmin(string fName, string lName, string ssn, string email, string address, string password);
    bool UpdateContactInfo(int adminId, string email, string address);
    bool UpdateAdmin(int adminId, string fName, string lName, string email, string address);
    Admin? GetById(int adminId);
    Admin? GetBySsn(string ssn);
    IEnumerable<Admin> GetAll();
}