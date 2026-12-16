namespace Internetbank.Infrastructure.Repositories;
using MySql.Data.MySqlClient;


// basklass som alla repos ärver från så vi slipper skriva kod för databaskopplingen i varje repo
public abstract class BaseRepo
{
    private readonly string _connectionString;

    protected BaseRepo(string connectionString)
    {
        _connectionString = connectionString;
    }

    // skapar och öppnar en ny koppling till MySQL-databasen
    protected MySqlConnection OpenConnection()
    {
        var connection = new MySqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
}