using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace MSI.Infra.Data.Oracle;

public class OracleConnectionFactory
{
    #region Constructor

    private readonly string _connectionString;

    public OracleConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    #endregion

    public IDbConnection Create() => new OracleConnection(_connectionString);
}
