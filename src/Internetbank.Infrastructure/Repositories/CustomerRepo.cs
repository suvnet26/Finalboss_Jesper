namespace Internetbank.Infrastructure.Repositories;

using Dapper;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;

public class CustomerRepo : BaseRepo, ICustomerRepo
{
    public CustomerRepo(string connectionString) : base(connectionString) { }

    public int CreateWithLogin(Customer customer, string passwordHash)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            const string insertCustomerSql = """
                INSERT INTO Customer (FName, LName, SSN, Email, PhoneNr, Address)
                VALUES (@FName, @LName, @SSN, @Email, @PhoneNr, @Address);
                SELECT LAST_INSERT_ID();
                """;

            int customerId = connection.ExecuteScalar<int>(insertCustomerSql, customer, transaction);

            const string insertLoginSql = """
                INSERT INTO CustomerLogin (CustomerId, PasswordHash, LastLogin, FailedAttempts, LockedUntil, IsActive)
                VALUES (@CustomerId, @PasswordHash, NULL, 0, NULL, TRUE);
                """;

            connection.Execute(insertLoginSql, new { CustomerId = customerId, PasswordHash = passwordHash }, transaction);

            transaction.Commit();
            return customerId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public Customer? GetById(int id)
    {
        const string sql = """
            SELECT Id, FName, LName, SSN, Email, PhoneNr, Address
            FROM Customer
            WHERE Id = @Id;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Customer>(sql, new { Id = id });
    }

    public Customer? GetBySsn(string ssn)
    {
        const string sql = """
            SELECT Id, FName, LName, SSN, Email, PhoneNr, Address
            FROM Customer
            WHERE SSN = @SSN;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Customer>(sql, new { SSN = ssn });
    }

    public Customer? GetByEmail(string email)
    {
        const string sql = """
            SELECT Id, FName, LName, SSN, Email, PhoneNr, Address
            FROM Customer
            WHERE Email = @Email;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Customer>(sql, new { Email = email });
    }

    public IEnumerable<Customer> GetAll()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Customer> Search(string searchTerm)
    {
        throw new NotImplementedException();
    }

    public void Update(Customer customer)
    {
        throw new NotImplementedException();
    }
}
