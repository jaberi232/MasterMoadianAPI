using Microsoft.Data.SqlClient;
using MSI.Domain.DTOs;
using MSI.Domain.Entities.Was;
using System.Data; 

namespace MSI.Domain.Interfaces
{
    public interface IWasRepository
    {
        Task ExecuteInTransactionAsync(Func<SqlConnection, SqlTransaction, Task> action);

        Task ClearStagingGoodsAsync(IDbConnection conn, IDbTransaction tx);

        Task ClearStagingUnitTypesAsync(IDbConnection conn, IDbTransaction tx);

        Task MergeGoodsAsync(long logId, IDbConnection conn, IDbTransaction tx);

        Task MergeUnitTypesAsync(long logId, IDbConnection conn, IDbTransaction tx);

        Task<bool> AcquireLockAsync(string syncName, string user);

        Task ReleaseLockAsync(string syncName);

        Task<long> CreateSyncLogAsync(SyncLog log);

        Task FinalizeSyncLogAsync(long id, string status, int recordsRead, DateTime endTime, string? message = null);

        Task LogSyncErrorAsync(SyncError error);

        Task UpdateSyncStateAsync(string syncName, string status, int count, int durationSeconds, string? error = null);

        Task<Dictionary<int, int>> GetUnitMappingAsync();

    }
}
