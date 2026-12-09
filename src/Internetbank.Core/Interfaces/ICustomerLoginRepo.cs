namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Users;

public interface ICustomerLoginRepo
{
    CustomerLogin? GetByCustomerId(int customerId);
    CustomerLogin? GetBySsn(string ssn);
    void Update(CustomerLogin login);
}