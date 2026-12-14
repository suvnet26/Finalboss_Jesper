namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using Internetbank.Core.Validation;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepo _customerRepo;
    private readonly IPasswordHasher _passwordHasher;

    public CustomerService(ICustomerRepo customerRepo, IPasswordHasher passwordHasher)
    {
        _customerRepo = customerRepo;
        _passwordHasher = passwordHasher;
    }

    public Customer RegisterCustomer(string fName, string lName, string ssn, string email, string address, string phoneNr, string password)
    {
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

        ssn = SsnValidator.NormalizeAndValidate(ssn);

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("E-postadress måste anges.");
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Adress måste anges.");
        if (string.IsNullOrWhiteSpace(phoneNr))
            throw new ArgumentException("Telefonnummer måste anges.");
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            throw new ArgumentException("Lösenordet måste vara minst 6 tecken långt.");

        if (_customerRepo.GetBySsn(ssn) is not null)
            throw new InvalidOperationException("En kund med det personnumret finns redan.");

        if (_customerRepo.GetByEmail(email) is not null)
            throw new InvalidOperationException("En kund med den e-postadressen finns redan.");

        string passwordHash = _passwordHasher.HashPassword(password);

        // Id is 0 because MySQL generates it via AUTO_INCREMENT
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
