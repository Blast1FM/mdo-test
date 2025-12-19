using System.Data;
using Microsoft.Data.SqlClient;

namespace mdo_test.Services;

public class ConnectionManager : IConnectionManager
{
    private readonly string _connectionString;
    private readonly ILogger<IConnectionManager> _logger;
    public ConnectionManager(IConfiguration configuration, ILogger<IConnectionManager> logger)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new ArgumentNullException("Connection string not found.");

        _logger = logger;
    }

    /// <summary>
    /// Factory method that returns a new SqlConnection. You will need to open the connection you receive
    /// </summary>
    /// <returns></returns>
    public SqlConnection Connect()
    {
        try
        {
            return new SqlConnection(_connectionString);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError($"ArgumentException:{ex.Message}\nStack trace:{ex.StackTrace}");
            throw;
        }
    }

    public void CloseConnection(SqlConnection connection)
    {
        try
        {
            connection.Close();
        }
        catch(SqlException ex)
        {
            _logger.LogError($"{ex.Class}:{ex.Message}\nStack trace:{ex.StackTrace}");
            throw;
        }
    }
}