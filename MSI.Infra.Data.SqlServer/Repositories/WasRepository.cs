using Dapper;
using Microsoft.Data.SqlClient;
using MSI.Domain.DTOs;
using MSI.Domain.Entities.Was;
using MSI.Domain.Interfaces;
using System.Data;

namespace MSI.Infra.Data.SqlServer.Repositories
{
    public class WasRepository : IWasRepository
    {
        #region Constructor

        private readonly SqlConnectionFactory _sqlConnectionFactory;

        public WasRepository(SqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        #endregion

        #region 1. Transactional Operations (Atomic)

        public async Task ExecuteInTransactionAsync(Func<SqlConnection, SqlTransaction, Task> action)
        {
            using var conn = (SqlConnection)_sqlConnectionFactory.Create();
            conn.Open();
            using var transaction = conn.BeginTransaction();
            try
            {
                await action(conn, transaction);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task ClearStagingGoodsAsync(IDbConnection conn, IDbTransaction tx)
        {
            await conn.ExecuteAsync("TRUNCATE TABLE [MSI].[Staging_Goods]", transaction: tx);
        }

        public async Task ClearStagingUnitTypesAsync(IDbConnection conn, IDbTransaction tx)
        {
            await conn.ExecuteAsync("TRUNCATE TABLE [MSI].[Staging_UnitTypes]", transaction: tx);
        }

        public async Task MergeGoodsAsync(long logId, IDbConnection conn, IDbTransaction tx)
        {
            await conn.ExecuteAsync("[MSI].[sp_MergeGoodsFromStaging]",
                new { SyncLogId = logId },
                transaction: tx,
                commandType: CommandType.StoredProcedure);
        }

        public async Task MergeUnitTypesAsync(long logId, IDbConnection conn, IDbTransaction tx)
        {
            await conn.ExecuteAsync("[MSI].[sp_MergeUnitTypesWithMapping]",
                new { SyncLogId = logId },
                transaction: tx,
                commandType: CommandType.StoredProcedure);
        }
        #endregion

        #region 2. General Operations (Outside Transaction)

        public async Task<bool> AcquireLockAsync(string syncName, string user)
        {
            using var conn = _sqlConnectionFactory.Create();
            const string sql = @"UPDATE [MSI].[SyncLocks] 
                             SET IsLocked = 1, LockedAt = GETDATE(), LockedBy = @user 
                             WHERE SyncName = @syncName AND IsLocked = 0";
            return await conn.ExecuteAsync(sql, new { syncName, user }) > 0;
        }

        public async Task ReleaseLockAsync(string syncName)
        {
            using var conn = _sqlConnectionFactory.Create();
            await conn.ExecuteAsync("UPDATE [MSI].[SyncLocks] SET IsLocked = 0 WHERE SyncName = @syncName", new { syncName });
        }

        public async Task<long> CreateSyncLogAsync(SyncLog log)
        {
            using var conn = _sqlConnectionFactory.Create();
            const string sql = @"INSERT INTO [MSI].[SyncLogs] (SyncName, StartTime, Status, Message) 
                             VALUES (@SyncName, @StartTime, @Status, @Message);
                             SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
            return await conn.ExecuteScalarAsync<long>(sql, log);
        }

        public async Task FinalizeSyncLogAsync(long id, string status, int read, DateTime endTime, string msg = null)
        {
            using var conn = _sqlConnectionFactory.Create();
            await conn.ExecuteAsync(@"UPDATE [MSI].[SyncLogs] 
                                 SET Status = @status, RecordsRead = @read, EndTime = @endTime, Message = @msg 
                                 WHERE Id = @id", new { id, status, read, endTime, msg });
        }

        public async Task LogSyncErrorAsync(SyncError error)
        {
            using var conn = _sqlConnectionFactory.Create();
            await conn.ExecuteAsync(@"INSERT INTO [MSI].[SyncErrors] (SyncName, ErrorMessage, StackTrace, CreatedAt) 
                                 VALUES (@SyncName, @ErrorMessage, @StackTrace, @CreatedAt)", error);
        }

        public async Task UpdateSyncStateAsync(string syncName, string status, int count, int duration, string error = null)
        {
            using var conn = _sqlConnectionFactory.Create();
            await conn.ExecuteAsync(@"UPDATE [MSI].[SyncState] 
                                 SET LastSyncDate = GETDATE(), LastSyncStatus = @status, 
                                     LastSyncCount = @count, LastRunDuration = @duration, LastError = @error 
                                 WHERE SyncName = @syncName", new { syncName, status, count, duration, error });
        }
        #endregion

        #region GetUnitMappingAsync

        public async Task<Dictionary<int, int>> GetUnitMappingAsync()
        {
            using var conn = _sqlConnectionFactory.Create();

            var sql = "SELECT OracleId, SqlUnitTypeCode FROM [MSI].[UnitMapping]";

            var result = await conn.QueryAsync<(int OracleId, int SqlUnitTypeCode)>(sql);

            return result.ToDictionary(x => x.OracleId, x => x.SqlUnitTypeCode);
        }

        #endregion
    }
}
