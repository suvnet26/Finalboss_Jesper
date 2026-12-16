namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using Internetbank.Core.Validation;

// sköter kund-grejer som att registrera nya kunder och hämta kunder
public class CustomerService : ICustomerService
{
    private readonly ICustomerRepo _customerRepo;
    private readonly IPasswordHasher _passwordHasher;

    public CustomerService(ICustomerRepo customerRepo, IPasswordHasher passwordHasher)
    {
        _customerRepo = customerRepo;
        _passwordHasher = passwordHasher;
    }

    // validerar all info, hashar lösenordet och sparar kunden + inloggningen i databasen
    public Customer RegisterCustomer(string fName, string lName, string ssn, string email, string address, string phoneNr, string password)
    {
        // tar bort extra mellanslag i början och slutet på allt man skrivit in
        fName = fName?.Trim() ?? string.Empty;
        lName = lName?.Trim() ?? string.Empty;
        ssn = ssn?.Trim() ?? string.Empty;
        email = email?.Trim() ?? string.Empty;
        address = address?.Trim() ?? string.Empty;
        phoneNr = phoneNr?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(fName) || string.IsNullOrWhiteSpace(lName))
            throw new ArgumentException("För- och efternamn måste anges.");
        if (string.IsNullOrWhiteSpace(ssn))
            throw new ArgumentException("Personnummer måste anges.");

        // kollar att personnumret är giltigt och formaterar det rätt
        ssn = SsnValidator.NormalizeAndValidate(ssn);

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("E-postadress måste anges.");
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Adress måste anges.");
        if (string.IsNullOrWhiteSpace(phoneNr))
            throw new ArgumentException("Telefonnummer måste anges.");
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            throw new ArgumentException("Lösenordet måste vara minst 6 tecken långt.");

        // kollar så ingen redan har samma personnummer eller mejl
        if (_customerRepo.GetBySsn(ssn) is not null)
            throw new InvalidOperationException("En kund med det personnumret finns redan.");

        if (_customerRepo.GetByEmail(email) is not null)
            throw new InvalidOperationException("En kund med den e-postadressen finns redan.");

        // hashar lösenordet med BCrypt så vi aldrig sparar det i klartext
        string passwordHash = _passwordHasher.HashPassword(password);

        // id är 0 här för databasen fixar id själv med AUTO_INCREMENT
        var customer = new Customer(0, fName, lName, ssn, email, address, phoneNr);
        int newId = _customerRepo.CreateWithLogin(customer, passwordHash);

        return new Customer(newId, fName, lName, ssn, email, address, phoneNr);
    }

    public bool UpdateContactInfo(int customerId, string email, string address, string phoneNr)
    {
        throw new NotImplementedException();
    }

    public bool UpdateCustomer(int customerId, string fName, string lName, string email, string address, string phoneNr)
    {
        throw new NotImplementedException();
    }

    public Customer? GetById(int customerId)
    {
        return _customerRepo.GetById(customerId);
    }

    public Customer? GetBySsn(string ssn)
    {
        return _customerRepo.GetBySsn(SsnValidator.NormalizeForLookup(ssn));
    }

    public IEnumerable<Customer> GetAll()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Customer> Search(string searchTerm)
    {
        throw new NotImplementedException();
    }
}
