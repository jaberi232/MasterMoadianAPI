using Microsoft.Data.SqlClient;
using MSI.Domain.DTOs.Personels;
using MSI.Domain.Entities.Personel;
using MSI.Domain.Entities.Was;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.Interfaces
{
    public interface IPersonelHistoryRepository
    {
        Task ExecuteInTransactionAsync(Func<SqlConnection, SqlTransaction, Task> action);

        Task<bool> AcquireLockAsync(string syncName, string user);

        Task<HrisSession> GetTokenAsync();

        Task ReleaseLockAsync(string syncName);
        Task<List<EmployeeSignatureDto>> GetEmployeeSignatureMockAsync();
        Task<List<EmployeeImageDto>> GetEmployeeImageMockAsync();

        Task<long> CreateSyncLogAsync(SyncLog log);

        Task FinalizeSyncLogAsync(long id, string status, int recordsRead, DateTime endTime, string? message = null);

        Task LogSyncErrorAsync(SyncError error);

        Task UpdateSyncStateAsync(string syncName, string status, int count, int durationSeconds, string? error = null);

        Task<List<PersonelToServicesDto>> GetAllPersonelsAsync();

        Task<List<PersonelServiceDto>> GetPersonelAsync(string DPCode);

        Task<Dictionary<string, Guid>> GetPersonelsMappingAsync();

        Task ClearStagingPersonelsAsync(IDbConnection conn, IDbTransaction tx);

        Task BulkInsertToStagingPersonelsAsync(List<PersonelDto> data, SqlConnection conn, SqlTransaction tx);

        Task MergePersonelsAsync(long logId, IDbConnection conn, IDbTransaction tx);

        Task<List<PersonelDto>> GetAllAmvalPersonelsAsync();

        Task ClearStagingPersonelsSignatureAsync(IDbConnection conn, IDbTransaction tx);

        Task BulkInsertToStagingPersonelsSignatureAsync(List<PersonelDto> data, SqlConnection conn, SqlTransaction tx);

        Task ClearStagingPersonelsImageAsync(IDbConnection conn, IDbTransaction tx);

        Task BulkInsertToStagingPersonelsImageAsync(List<PersonelDto> data, SqlConnection conn, SqlTransaction tx);

        Task<bool> UpdateEmployeeSignatureAsync(string personCode, byte[] signatureBytes, string SignatureImageCode, SqlConnection conn, SqlTransaction tran);
        Task<bool> UpdateEmployeeImageAsync(string personCode, byte[] signatureBytes, SqlConnection conn, SqlTransaction tran);
        Task<List<PersonelToServicesDto>> GetAllPersonelServiceAsync(HrisSession session);

        Task<PersonelToServicesDto?> GetPersonelServiceAsync(HrisSession session, string DpCode);

        Task<EmployeeImageDto?> GetEmployeeImageAsync(HrisSession session, string emplCode);
        Task<EmployeeSignatureDto?> GetEmployeeSignatureAsync(HrisSession session, string emplCode);

        Task<List<PersonelCodeDto>> GetAllPersonelCodeAsync();
        Task BulkUpdateEmployeeImagesAsync(List<PersonelImageUpdateDto> images, SqlConnection conn, SqlTransaction tran);
        Task BulkUpdateEmployeeSignatureAsync(List<PersonelSignatureUpdateDto> signatures, SqlConnection conn, SqlTransaction tran);
    }
}
