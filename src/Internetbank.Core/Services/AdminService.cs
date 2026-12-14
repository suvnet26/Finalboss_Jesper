namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;

public class AdminService : IAdminService
{
    private readonly IAdminRepo _adminRepo;
    private readonly IPasswordHasher _passwordHasher;

    public AdminService(IAdminRepo adminRepo, IPasswordHasher passwordHasher)
    {
        _adminRepo = adminRepo;
        _passwordHasher = passwordHasher;
    }

    public Admin RegisterAdmin(string fName, string lName, string ssn, string email, string address, string password)
    {
        throw new NotImplementedException();
    }

    public bool UpdateContactInfo(int adminId, string email, string address)
    {
        throw new NotImplementedException();
    }

    public bool UpdateAdmin(int adminId, string fName, string lName, string email, string address)
    {
        throw new NotImplementedException();
    }

    public Admin? GetById(int adminId)
    {
        throw new NotImplementedException();
    }

    public Admin? GetBySsn(string ssn)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Admin> GetAll()
    {
        throw new NotImplementedException();
    }
}
