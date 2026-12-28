using Dapper;
using Microsoft.Data.SqlClient;
using MSI.Domain.DTOs.Personels;
using MSI.Domain.Entities.Personel;
using MSI.Domain.Entities.Was;
using MSI.Domain.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace MSI.Infra.Data.SqlServer.Repositories
{
    public class PersonelHistoryRepository : IPersonelHistoryRepository
    {
        #region Constructor

        private readonly SqlConnectionFactory _sqlConnectionFactory;
        public PersonelHistoryRepository(SqlConnectionFactory sqlConnectionFactory)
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

        public async Task ClearStagingPersonelsAsync(IDbConnection conn, IDbTransaction tx)
        {
            await conn.ExecuteAsync("TRUNCATE TABLE [MSI].[Staging_Personels]", transaction: tx);
        }

        public async Task BulkInsertToStagingPersonelsAsync(List<PersonelDto> data, SqlConnection conn, SqlTransaction tx)
        {
            var table = data.ToDataTable();
            using var bulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.Default, tx);
            bulkCopy.DestinationTableName = "[MSI].[Staging_Personels]";

            foreach (DataColumn col in table.Columns)
                bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);

            await bulkCopy.WriteToServerAsync(table);
        }

        public async Task MergePersonelsAsync(long logId, IDbConnection conn, IDbTransaction tx)
        {
            await conn.ExecuteAsync("[MSI].[sp_MergePersonelsFromStaging]",
                new { SyncLogId = logId },
                transaction: tx,
                commandType: CommandType.StoredProcedure);
        }

        #endregion

        #region 2. GetAllSignatureORImage

        public async Task ClearStagingPersonelsSignatureAsync(IDbConnection conn, IDbTransaction tx)
        {
            await conn.ExecuteAsync("TRUNCATE TABLE [MSI].[Staging_PersonelsSignature]", transaction: tx);
        }

        public async Task BulkInsertToStagingPersonelsSignatureAsync(List<PersonelDto> data, SqlConnection conn, SqlTransaction tx)
        {
            var table = data.ToDataTable();
            using var bulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.Default, tx);
            bulkCopy.DestinationTableName = "[MSI].[Staging_PersonelsSignature]";

            foreach (DataColumn col in table.Columns)
                bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);

            await bulkCopy.WriteToServerAsync(table);
        }

        public async Task ClearStagingPersonelsImageAsync(IDbConnection conn, IDbTransaction tx)
        {
            await conn.ExecuteAsync("TRUNCATE TABLE [MSI].[Staging_PersonelsImage]", transaction: tx);
        }

        public async Task BulkInsertToStagingPersonelsImageAsync(List<PersonelDto> data, SqlConnection conn, SqlTransaction tx)
        {
            var table = data.ToDataTable();
            using var bulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.Default, tx);
            bulkCopy.DestinationTableName = "[MSI].[Staging_PersonelsImage]";

            foreach (DataColumn col in table.Columns)
                bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);

            await bulkCopy.WriteToServerAsync(table);
        }

        public async Task<bool> UpdateEmployeeImageAsync(string personCode, byte[] imageBytes, SqlConnection conn, SqlTransaction tran)
        {
            const string query = @"
                                   UPDATE  WAS.Personel
                                   SET 
                                       PersonnelImage = (
                                                SELECT CAST(N'' AS XML)
                                                .value('xs:base64Binary(sql:variable(""@Image""))',
                                                'VARBINARY(MAX)')
                                                )
                                   WHERE EmployeeCode = @PersonCode";

            return await conn.ExecuteAsync(
                query,
                new
                {
                    PersonCode = personCode,
                    Image = imageBytes
                }, transaction: tran) > 0;
        }

        public async Task<bool> UpdateEmployeeSignatureAsync(string personCode, byte[] signatureBytes, string signatureImageCode, SqlConnection conn, SqlTransaction tran)
        {
            const string query = @"
                                   UPDATE  WAS.Personel
                                   SET 
                                       SignatureImage = (
                                                SELECT CAST(N'' AS XML)
                                                .value('xs:base64Binary(sql:variable(""@Signature""))',
                                                'VARBINARY(MAX)')
                                                ), SignatureImageCode = @SignatureImageCode
                                   WHERE EmployeeCode = @PersonCode";

            return await conn.ExecuteAsync(
                 query,
                 new
                 {
                     PersonCode = personCode,
                     Signature = signatureBytes,
                     SignatureImageCode = signatureImageCode
                 },
                 transaction: tran) > 0;
        }

        public async Task BulkUpdateEmployeeImagesAsync(List<PersonelImageUpdateDto> images, SqlConnection conn, SqlTransaction tran)
        {
            var table = new DataTable();

            table.Columns.Add("EmployeeCode", typeof(string));
            table.Columns.Add("PersonnelImage", typeof(byte[]));

            foreach (var item in images)
            {
                table.Rows.Add(
                    item.EmployeeCode,
                    item.PersonnelImage);
            }


            const string sql = """
                                UPDATE P
                                SET P.PersonnelImage = I.PersonnelImage,
                                    P.UpdateUser = 'Barsaam.WebAPI',
                                    P.UpdateDate = GETDATE()
                                FROM WAS.Personel P
                                INNER JOIN @Images I
                                    ON P.EmployeeCode = I.EmployeeCode
                                """;


            await conn.ExecuteAsync(
                sql,
                new
                {
                    Images = table.AsTableValuedParameter(
                        "dbo.PersonelImageUpdateType")
                },
                tran);
        }

        public async Task BulkUpdateEmployeeSignatureAsync(List<PersonelSignatureUpdateDto> signatures, SqlConnection conn, SqlTransaction tran)
        {
            if (signatures == null || signatures.Count == 0)
                return;


            var table = new DataTable();

            table.Columns.Add("EmployeeCode", typeof(string));
            table.Columns.Add("SignatureImageCode", typeof(string));
            table.Columns.Add("SignatureImage", typeof(byte[]));


            foreach (var item in signatures)
            {
                table.Rows.Add(
                    item.EmployeeCode,
                    item.SignatureImageCode,
                    item.SignatureImage);
            }


            const string sql = """
                                  UPDATE P
                                  SET 
                                      P.SignatureImage = S.SignatureImage,
                                      P.UpdateUser = 'Barsaam.WebAPI',
                                      P.SignatureImageCode = S.SignatureImageCode,
                                      P.UpdateDate = GETDATE()
                                  FROM WAS.Personel P
                                  INNER JOIN @Signatures S
                                      ON P.EmployeeCode = S.EmployeeCode;
                                  """;


            await conn.ExecuteAsync(
                sql,
                new
                {
                    Signatures = table.AsTableValuedParameter(
                        "dbo.PersonelSignatureUpdateType")
                },
                tran);
        }

        #endregion

        #region 3. General Operations (Outside Transaction)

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

        #region 4.GetAllPersonelsAsync

        public async Task<List<PersonelToServicesDto>> GetAllPersonelServiceAsync(HrisSession session)
        {
            //System.Net.ServicePointManager.Expect100Continue = true;
            //System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            var client = new RestClient(new RestClientOptions("https://webapi.hris.bm")
            {
                CookieContainer = session.CookieContainer,
                Timeout = TimeSpan.FromMinutes(20)
            });

            var request = new RestRequest("/api/RhbnDataPublish/Call", Method.Get);

            request.AddQueryParameter("serviceName", "getEmployeeSpecGroup");
            request.AddQueryParameter("authToken", session.Token);
            request.AddQueryParameter("paramsJSON", "{}");
            request.AddQueryParameter("modeCode", "61");

            var response = await client.ExecuteAsync(request);

            if (response.ErrorException != null)
            {
                throw response.ErrorException;
            }

            if (!response.IsSuccessful)
            {
                throw new Exception($@"
                                       StatusCode : {response.StatusCode}
                                       Error      : {response.ErrorMessage}
                                       Content    : {response.Content}");
            }

            try
            {
                return JsonConvert.DeserializeObject<List<PersonelToServicesDto>>(
                           response.Content ?? "[]")
                       ?? new List<PersonelToServicesDto>();
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Deserialize Error:{Environment.NewLine}{response.Content}",
                    ex);
            }
        }

        public async Task<PersonelToServicesDto?> GetPersonelServiceAsync(HrisSession session, string DpCode)
        {
            var client = new RestClient(new RestClientOptions("https://webapi.hris.bm")
            {
                CookieContainer = session.CookieContainer,
                Timeout = TimeSpan.FromMinutes(20)
            });

            var request = new RestRequest("/api/RhbnDataPublish/Call", Method.Get);

            request.AddQueryParameter("serviceName", "getEmployeeSpec");
            request.AddQueryParameter("authToken", session.Token);
            request.AddQueryParameter("modeCode", "30");

            var paramsJson = $"{{\"employeecode\":\"{DpCode}\"}}";

            request.AddQueryParameter("paramsJSON", paramsJson);

            var response = await client.ExecuteAsync(request);

            if (!response.IsSuccessful)
            {
                throw new Exception(
                    $"StatusCode={response.StatusCode}{Environment.NewLine}" +
                    $"Error={response.ErrorMessage}{Environment.NewLine}" +
                    $"Content={response.Content}");
            }

            var result = JsonConvert.DeserializeObject<List<PersonelToServicesDto>>(
                         response.Content ?? "[]");

            return result?.FirstOrDefault();
        }

        public async Task<List<PersonelToServicesDto>> GetAllPersonelsAsync()
        {
            using var connection = _sqlConnectionFactory.Create();

            const string sql = @"
                                 SELECT PersonCode,
                                        FName,
                                        LName,
                                        DPCode,
                                        DepTitle,
                                        NoePostName,
                                        IDN_NoePostCode,
                                        JobCode,
                                        JobTitle,
                                        PrsVazKhedmaTCode,
                                        PrsVazKhedmatName
                                 FROM OPENJSON(
                                 (
                                     SELECT BulkColumn
                                     FROM OPENROWSET(
                                         BULK 'D:\All.json',
                                         SINGLE_NCLOB
                                     ) AS x
                                 ))
                                 WITH (
                                     PersonCode NVARCHAR(20),
                                 	FName NVARCHAR(300),
                                 	LName NVARCHAR(400),
                                     DPCode NVARCHAR(20),
                                 	DepTitle NVARCHAR(200),
                                 	NoePostName NVARCHAR(500),
                                     IDN_NoePostCode NVARCHAR(20),
                                     JobCode NVARCHAR(50),
                                     JobTitle NVARCHAR(300),
                                     PrsVazKhedmaTCode NVARCHAR(20),
                                     PrsVazKhedmatName NVARCHAR(300)
                                 ) WHERE PrsVazKhedmaTCode IN (73,79,82)";


            var result = await connection.QueryAsync<PersonelToServicesDto>(sql);

            return result.ToList();
        }

        public async Task<List<PersonelServiceDto>> GetPersonelAsync(string DPCode)
        {
            using var connection = _sqlConnectionFactory.Create();

            const string sql = @"
                                 SELECT PersonCode,
                                 NationalCode,
                                 FName,
                                 LName,
                                 DPCode,
                                 DepTitle,
                                 UnitCode,
                                 UnitName,
                                 JobCode,
                                 JobTitle,
                                 Ceretificate_number,
                                 FatherName
                          FROM OPENJSON(
                          (
                              SELECT BulkColumn
                              FROM OPENROWSET(
                                  BULK 'D:\All.json',
                                  SINGLE_NCLOB
                              ) AS x
                          ))
                          WITH (
                              PersonCode NVARCHAR(20),
                              NationalCode NVARCHAR(20),
                              FName NVARCHAR(100),
                              LName NVARCHAR(100),
                              DPCode NVARCHAR(20),
                              DepTitle NVARCHAR(200),
                              UnitCode NVARCHAR(200),
                              UnitName NVARCHAR(200),
                              JobCode NVARCHAR(50),
                              JobTitle NVARCHAR(200),
                              Ceretificate_number NVARCHAR(50),
                              FatherName NVARCHAR(100)
                          )
                          WHERE DPCode = @DPCode AND PrsVazKhedmaTCode IN (73,79,82)";


            var result = await connection.QueryAsync<PersonelServiceDto>(sql, new { DPCode });

            return result.ToList();
        }

        public async Task<List<PersonelDto>> GetAllAmvalPersonelsAsync()
        {
            using var connection = _sqlConnectionFactory.Create();

            const string sql = @"
                                 SELECT PersonnelID,
                                        PersonnelImage,
                                        SignatureImage FROM WAS.Personel";


            var result = await connection.QueryAsync<PersonelDto>(sql);

            return result.ToList();
        }

        public async Task<List<PersonelCodeDto>> GetAllPersonelCodeAsync()
        {
            using var connection = _sqlConnectionFactory.Create();

            const string sql = @"
                                SELECT EmployeeCode,
                                       PersonnelImage,
                                       SignatureImage
                                FROM WAS.Personel";

            var result = await connection.QueryAsync<PersonelCodeDto>(sql);

            return result.ToList();
        }

        public async Task<List<EmployeeImageDto>> GetEmployeeImageMockAsync()
        {
            using var connection = _sqlConnectionFactory.Create();

            const string sql = @"
                                 SELECT PersonCode,
                                 PImage
                          FROM OPENJSON(
                          (
                              SELECT BulkColumn
                              FROM OPENROWSET(
                                  BULK 'D:\Image.json',
                                  SINGLE_NCLOB
                              ) AS x
                          ))
                          WITH (
                              PersonCode NVARCHAR(20),
                              PImage NVARCHAR(MAX)
                          )";

            var result = await connection.QueryAsync<EmployeeImageDto>(sql);

            return result.ToList();
        }

        public async Task<EmployeeImageDto?> GetEmployeeImageAsync(HrisSession session, string emplCode)
        {
            var client = new RestClient(new RestClientOptions("https://webapi.hris.bm")
            {
                CookieContainer = session.CookieContainer,
                Timeout = TimeSpan.FromMinutes(20)
            });

            var request = new RestRequest("/api/RhbnDataPublish/Call", Method.Get);

            request.AddQueryParameter("serviceName", "getEmployeeImage");
            request.AddQueryParameter("authToken", session.Token);

            var paramsJson = $"{{\"emplCode\":\"{emplCode}\"}}";

            request.AddQueryParameter("paramsJSON", paramsJson);

            var response = await client.ExecuteAsync(request);

            if (!response.IsSuccessful)
            {
                throw new Exception(
                    $"StatusCode={response.StatusCode}{Environment.NewLine}" +
                    $"Error={response.ErrorMessage}{Environment.NewLine}" +
                    $"Content={response.Content}");
            }

            var result = JsonConvert.DeserializeObject<List<EmployeeImageDto>>(
                         response.Content ?? "[]");

            return result?.FirstOrDefault();
        }

        public async Task<EmployeeSignatureDto?> GetEmployeeSignatureAsync(HrisSession session, string emplCode)
        {
            var client = new RestClient(new RestClientOptions("https://webapi.hris.bm")
            {
                CookieContainer = session.CookieContainer,
                Timeout = TimeSpan.FromMinutes(20)
            });

            var request = new RestRequest("/api/RhbnDataPublish/Call", Method.Get);

            request.AddQueryParameter("serviceName", "getEmployeeSignature");
            request.AddQueryParameter("authToken", session.Token);

            var paramsJson = $"{{\"emplCode\":\"{emplCode}\"}}";

            request.AddQueryParameter("paramsJSON", paramsJson);

            var response = await client.ExecuteAsync(request);

            if (!response.IsSuccessful)
            {
                throw new Exception(
                    $"StatusCode={response.StatusCode}{Environment.NewLine}" +
                    $"Error={response.ErrorMessage}{Environment.NewLine}" +
                    $"Content={response.Content}");
            }

            var result = JsonConvert.DeserializeObject<List<EmployeeSignatureDto>>(
                         response.Content ?? "[]");

            return result?.FirstOrDefault();
        }

        // مورد استفاده ماک سرویس
        public async Task<List<EmployeeSignatureDto>> GetEmployeeSignatureMockAsync()
        {
            using var connection = _sqlConnectionFactory.Create();

            const string sql = @"
                                 SELECT PersonCode,
                                 SGN_114,
                                 missgn_112,
                                 signatureno,
                                 smg_112,
                                 active,
                                 enddate
                          FROM OPENJSON(
                          (
                              SELECT BulkColumn
                              FROM OPENROWSET(
                                  BULK 'D:\Signature.json',
                                  SINGLE_NCLOB
                              ) AS x
                          ))
                          WITH (
                              PersonCode NVARCHAR(20),
                              SGN_114 NVARCHAR(20),
                              missgn_112 NVARCHAR(500),
                              signatureno NVARCHAR(100),
                              smg_112 NVARCHAR(MAX),
                              active NVARCHAR(10),
                              enddate NVARCHAR(100)
                          )";

            var result = await connection.QueryAsync<EmployeeSignatureDto>(sql);

            return result.ToList();
        }

        #endregion

        #region GetUnitMappingAsync

        public async Task<Dictionary<string, Guid>> GetPersonelsMappingAsync()
        {
            using var conn = _sqlConnectionFactory.Create();

            var sql = "SELECT DpCode,DepartmentID FROM [MSI].[PersonelMapping] WHERE DepartmentCode IS NOT NULL AND DpCode IS NOT NULL";

            var result = await conn.QueryAsync<(string DpCode, Guid DepartmentID)>(sql);

            return result.ToDictionary(x => x.DpCode, x => x.DepartmentID);
        }

        #endregion

        #region Token

        public async Task<HrisSession> GetTokenAsync()
        {
            // حالت قدیم
            //var client = new RestClient();

            //var request = new RestRequest(
            //    "https://webapi.hris.bm/api/User/Login",
            //    Method.Get);

            //request.AddQueryParameter("userName", "amvalanbar");
            //request.AddQueryParameter("passwd", "A123456");

            //var response = await client.ExecuteAsync(request);

            //if (!response.IsSuccessful)
            //{
            //    throw new Exception(
            //        $"Login failed. StatusCode: {response.StatusCode}, Error: {response.ErrorMessage}");
            //}

            //if (string.IsNullOrWhiteSpace(response.Content))
            //{
            //    throw new Exception("Token is empty.");
            //}

            //return response.Content.Trim('"');

            //حالت جدید
            try
            {
                var handler = new HttpClientHandler
                {
                    CookieContainer = new CookieContainer()
                };

                using var client = new HttpClient(handler);

                var response = await client.GetAsync(
                    "https://webapi.hris.bm/api/User/Login?userName=amvalanbar&passwd=A123456");

                response.EnsureSuccessStatusCode();

                var token = (await response.Content.ReadAsStringAsync()).Trim('"');

                return new HrisSession
                {
                    Token = token,
                    CookieContainer = handler.CookieContainer
                };
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion
    }
}
