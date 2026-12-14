namespace Internetbank.Infrastructure.Repositories;
using MySql.Data.MySqlClient;


public abstract class BaseRepo
{
    private readonly string _connectionString;

    protected BaseRepo(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected MySqlConnection OpenConnection()
    {
        var connection = new MySqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
}