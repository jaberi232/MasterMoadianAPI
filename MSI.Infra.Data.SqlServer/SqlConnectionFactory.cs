using Microsoft.Data.SqlClient;
using System.Data;

namespace MSI.Infra.Data.SqlServer;

public class SqlConnectionFactory
{
    #region Constructor

    private readonly string _connectionString;

    public SqlConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    #endregion

    public IDbConnection Create() => new SqlConnection(_connectionString);

}
