using Microsoft.Data.SqlClient;

namespace mdo_test.Services;

public class MSSQLVersionService : IDbVersionService
{
    private readonly IConnectionManager _connectionManager;
    private readonly ILogger<IDbVersionService> _logger;

    public MSSQLVersionService(IConnectionManager connectionManager, ILogger<IDbVersionService> logger)
    {
        _connectionManager = connectionManager;
        _logger = logger;
    }

    public string GetVersion()
    {
        SqlConnection connection = _connectionManager.Connect();
        
        try
        {
            connection.Open();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError($"InvalidOperationException:{ex.Message}\nStack trace:{ex.StackTrace}");
            throw;
        }
        catch (SqlException ex)
        {
            _logger.LogError($"{ex.Class}:{ex.Message}\nStack trace:{ex.StackTrace}");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Unknown exception:{ex.Message}\nStack trace:{ex.StackTrace}");
            throw;
        }

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT @@VERSION";

        var result = (string)command.ExecuteScalar() ?? "Failed to get version.";

        _connectionManager.CloseConnection(connection);
        return result;
    }
}