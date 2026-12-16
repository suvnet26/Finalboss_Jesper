namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using Internetbank.Core.Validation;

// sköter registrering och hämtning av administratörer
public class AdminService : IAdminService
{
    private readonly IAdminRepo _adminRepo;
    private readonly IPasswordHasher _passwordHasher;

    public AdminService(IAdminRepo adminRepo, IPasswordHasher passwordHasher)
    {
        _adminRepo = adminRepo;
        _passwordHasher = passwordHasher;
    }

    // kollar att alla fält är ifyllda och inte redan finns, hashar lösenordet och skapar adminen
    public Admin RegisterAdmin(string fName, string lName, string ssn, string email, string address, string password)
    {
        fName = fName?.Trim() ?? string.Empty;
        lName = lName?.Trim() ?? string.Empty;
        ssn = ssn?.Trim() ?? string.Empty;
        email = email?.Trim() ?? string.Empty;
        address = address?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(fName) || string.IsNullOrWhiteSpace(lName))
            throw new ArgumentException("För- och efternamn måste anges.");
        if (string.IsNullOrWhiteSpace(ssn))
            throw new ArgumentException("Personnummer måste anges.");

        // validerar och fixar personnumret till ÅÅÅÅMMDD-XXXX
        ssn = SsnValidator.NormalizeAndValidate(ssn);

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("E-postadress måste anges.");
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Adress måste anges.");
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            throw new ArgumentException("Lösenordet måste vara minst 6 tecken långt.");

        if (_adminRepo.GetBySsn(ssn) is not null)
            throw new InvalidOperationException("En administratör med det personnumret finns redan.");

        if (_adminRepo.GetByEmail(email) is not null)
            throw new InvalidOperationException("En administratör med den e-postadressen finns redan.");

        string passwordHash = _passwordHasher.HashPassword(password);

        // id är 0 för MySQL skapar ett eget id via AUTO_INCREMENT
        var admin = new Admin(0, fName, lName, ssn, email, address);
        int newId = _adminRepo.CreateWithLogin(admin, passwordHash);

        return new Admin(newId, fName, lName, ssn, email, address);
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
        return _adminRepo.GetById(adminId);
    }

    public Admin? GetBySsn(string ssn)
    {
        return _adminRepo.GetBySsn(SsnValidator.NormalizeForLookup(ssn));
    }

    public IEnumerable<Admin> GetAll()
    {
        throw new NotImplementedException();
    }
}
