namespace Internetbank.Infrastructure.Repositories;

using Dapper;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;

// hämtar och uppdaterar inloggningsinfo för kunder i CustomerLogin-tabellen
public class CustomerLoginRepo : BaseRepo, ICustomerLoginRepo
{
    public CustomerLoginRepo(string connectionString) : base(connectionString) { }

    public CustomerLogin? GetByCustomerId(int customerId)
    {
        const string sql = """
            SELECT CustomerId, PasswordHash, LastLogin, FailedAttempts, LockedUntil, IsActive
            FROM CustomerLogin
            WHERE CustomerId = @CustomerId;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<CustomerLogin>(sql, new { CustomerId = customerId });
    }

    // joinar med Customer-tabellen för att hitta inloggningen via personnummer
    public CustomerLogin? GetBySsn(string ssn)
    {
        const string sql = """
            SELECT cl.CustomerId, cl.PasswordHash, cl.LastLogin, cl.FailedAttempts, cl.LockedUntil, cl.IsActive
            FROM CustomerLogin cl
            INNER JOIN Customer c ON c.Id = cl.CustomerId
            WHERE c.SSN = @SSN;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<CustomerLogin>(sql, new { SSN = ssn });
    }

    // uppdaterar t.ex. antal felaktiga försök, låstid eller senaste inloggning
    public void Update(CustomerLogin login)
    {
        const string sql = """
            UPDATE CustomerLogin
            SET PasswordHash   = @PasswordHash,
                LastLogin      = @LastLogin,
                FailedAttempts = @FailedAttempts,
                LockedUntil    = @LockedUntil,
                IsActive       = @IsActive
            WHERE CustomerId = @CustomerId;
            """;

        using var connection = OpenConnection();
        connection.Execute(sql, login);
    }
}
