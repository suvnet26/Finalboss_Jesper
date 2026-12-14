namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;

public class AdminAuthService : IAdminAuthService
{
    private readonly IAdminLoginRepo _adminLoginRepo;
    private readonly IAdminRepo _adminRepo;
    private readonly IPasswordHasher _passwordHasher;

    public AdminAuthService(IAdminLoginRepo adminLoginRepo, IAdminRepo adminRepo, IPasswordHasher passwordHasher)
    {
        _adminLoginRepo = adminLoginRepo;
        _adminRepo = adminRepo;
        _passwordHasher = passwordHasher;
    }

    public Admin? Login(string ssn, string password)
    {
        throw new NotImplementedException();
    }

    public bool ChangePassword(int adminId, string currentPassword, string newPassword)
    {
        throw new NotImplementedException();
    }
}
