using Microsoft.Data.SqlClient;

namespace mdo_test.Services;

public interface IConnectionManager
{
    public SqlConnection Connect();
    public void CloseConnection(SqlConnection connection);
}