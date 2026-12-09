namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface ICustomerService
{
    Customer RegisterCustomer(string fName, string lName, string ssn, string email, string address, string phoneNr, string password);
    bool UpdateContactInfo(int customerId, string email, string address, string phoneNr);
    bool UpdateCustomer(int customerId, string fName, string lName, string email, string address, string phoneNr);
    Customer? GetById(int customerId);
    Customer? GetBySsn(string ssn);
    IEnumerable<Customer> GetAll();
    IEnumerable<Customer> Search(string searchTerm);
}