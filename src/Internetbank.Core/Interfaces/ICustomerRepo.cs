namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface ICustomerRepo
{
    int CreateWithLogin(Customer customer, string passwordHash);
    Customer? GetById(int id);
    Customer? GetBySsn(string ssn);
    Customer? GetByEmail(string email);
}