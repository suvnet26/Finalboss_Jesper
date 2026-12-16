namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;

// inte klar än, tänkt för att t.ex. låsa upp eller återställa lösenord för admins
public class AdminLoginManagementService : IAdminLoginManagementService
{
    private readonly IAdminLoginRepo _adminLoginRepo;
    private readonly IPasswordHasher _passwordHasher;

    public AdminLoginManagementService(IAdminLoginRepo adminLoginRepo, IPasswordHasher passwordHasher)
    {
        _adminLoginRepo = adminLoginRepo;
        _passwordHasher = passwordHasher;
    }

    public bool UnlockAccount(int adminId)
    {
        throw new NotImplementedException();
    }

    public bool SetActiveStatus(int adminId, bool isActive)
    {
        throw new NotImplementedException();
    }

    public bool ResetPassword(int adminId, string newPassword)
    {
        throw new NotImplementedException();
    }

    public AdminLogin? GetLoginStatus(int adminId)
    {
        throw new NotImplementedException();
    }
}
