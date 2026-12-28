using MSI.Application.Interfaces;
using MSI.Application.Mapper;
using MSI.Domain.DTOs.Personels;
using MSI.Domain.Entities.Personel;
using MSI.Domain.Entities.Was;
using MSI.Domain.Interfaces;
using MSI.Infra.Data.SqlServer.Repositories;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Application.Services
{
    public class PersonelHistoryService : IPersonelHistoryService
    {
        #region Constructor

        private readonly IPersonelHistoryRepository _personelHistoryRepository;
        private const string AppName = "MSI.WebAPI";
        private readonly SemaphoreSlim _tokenLock = new(1, 1);

        private HrisSession? _session;
        private DateTime _expiresAt = DateTime.MinValue;

        public PersonelHistoryService(IPersonelHistoryRepository personelHistoryRepository)
        {
            _personelHistoryRepository = personelHistoryRepository;
        }
        #endregion

        #region SyncSignatureORImage

        // در شرکت استفاده می شود
        public Task GetEmployeeImageAsyncMock(string dpCode) => ExecuteSyncAsync<List<EmployeeImageDto>>("PersonelsImageSync", async () =>
        {
            return await _personelHistoryRepository.GetEmployeeImageMockAsync();
        },
        async (data, logId) =>
        {
            await _personelHistoryRepository.ExecuteInTransactionAsync(async (conn, tran) =>
            {
                foreach (var employee in data)
                {
                    byte[] imageBytes = Convert.FromBase64String(employee.PImage);

                    await _personelHistoryRepository.UpdateEmployeeImageAsync(employee.PersonCode!, imageBytes, conn, tran);
                }
            });
        });

        // در شرکت استفاده می شود
        public Task GetEmployeeSignatureAsyncMock(string dpCode) => ExecuteSyncAsync<List<EmployeeSignatureDto>>("PersonelsSignatureSync", async () =>
        {
            return await _personelHistoryRepository.GetEmployeeSignatureMockAsync();
        },
        async (data, logId) =>
        {
            await _personelHistoryRepository.ExecuteInTransactionAsync(async (conn, tran) =>
            {
                foreach (var employee in data)
                {
                    byte[] signatureBytes = Convert.FromBase64String(employee.smg_112);

                    await _personelHistoryRepository.UpdateEmployeeSignatureAsync(
                        employee.PersonCode!,
                        signatureBytes,
                        employee.signatureno,
                        conn,
                        tran);
                }
            });
        });

        // در بانک استفاده می شود
        public Task GetEmployeeSignatureAsync(string dpCode) => ExecuteSyncAsync<EmployeeSignatureDto>("PersonelsSignatureSync", async () =>
        {
            //var token = await _personelHistoryRepository.GetTokenAsync();
            var session = await GetValidSessionAsync();

            return await _personelHistoryRepository
                .GetEmployeeSignatureAsync(session, dpCode)
                ?? new EmployeeSignatureDto();
        },
        async (data, logId) =>
        {
            if (string.IsNullOrWhiteSpace(data.smg_112))
                return;

            await _personelHistoryRepository.ExecuteInTransactionAsync(async (conn, tran) =>
            {
                var signatureBytes = Convert.FromBase64String(data.smg_112);

                await _personelHistoryRepository
                    .UpdateEmployeeSignatureAsync(
                        data.PersonCode!,
                        signatureBytes, data.signatureno, conn, tran);
            });
        });

        // در بانک استفاده می شود
        public Task GetEmployeeImageAsync(string dpCode) => ExecuteSyncAsync<EmployeeImageDto>("PersonelsImageSync", async () =>
        {
            //var token = await _personelHistoryRepository.GetTokenAsync();
            var session = await GetValidSessionAsync();

            return await _personelHistoryRepository
                .GetEmployeeImageAsync(session, dpCode)
                ?? new EmployeeImageDto();
        },
        async (data, logId) =>
        {
            await _personelHistoryRepository.ExecuteInTransactionAsync(async (conn, tran) =>
            {
                byte[] imageBytes = Convert.FromBase64String(data.PImage);

                await _personelHistoryRepository.UpdateEmployeeImageAsync(data.PersonCode!, imageBytes, conn, tran);
            });
        });


        // در بانک استفاده می شود
        public Task SyncEmployeeImagesJobAsync()
        {
            return ExecuteSyncAsync<List<PersonelImageUpdateDto>>(
                "PersonelsImageSync",
                async () =>
                {
                    var employees = await _personelHistoryRepository.GetAllPersonelCodeAsync();

                    if (employees == null || employees.Count == 0)
                        return new List<PersonelImageUpdateDto>();

                    var images = new ConcurrentBag<PersonelImageUpdateDto>();

                    await Parallel.ForEachAsync(
                        employees,
                        new ParallelOptions
                        {
                            MaxDegreeOfParallelism = 10
                        },
                        async (person, cancellationToken) =>
                        {
                            try
                            {
                                var session = await GetValidSessionAsync();

                                var result = await _personelHistoryRepository
                                    .GetEmployeeImageAsync(session, person.EmployeeCode);

                                if (result == null || string.IsNullOrWhiteSpace(result.PImage))
                                    return;

                                images.Add(new PersonelImageUpdateDto
                                {
                                    EmployeeCode = person.EmployeeCode,
                                    PersonnelImage = Convert.FromBase64String(result.PImage)
                                });
                            }
                            catch (FormatException)
                            {
                            }
                            catch (Exception ex)
                            {
                                //_logger.LogError(ex,
                                //    "Error while fetching image for {EmployeeCode}",
                                //    person.EmployeeCode);
                            }
                        });

                    return images.ToList();
                },
                async (images, logId) =>
                {
                    if (images.Count == 0)
                        return;

                    await _personelHistoryRepository.ExecuteInTransactionAsync(
                        async (conn, tran) =>
                        {
                            await _personelHistoryRepository.BulkUpdateEmployeeImagesAsync(
                                images,
                                conn,
                                tran);
                        });
                });
        }

        // در بانک استفاده می شود
        public Task SyncEmployeeSignatureJobAsync()
        {
            return ExecuteSyncAsync<List<PersonelSignatureUpdateDto>>(
                "PersonelsSignatureSync",
                async () =>
                {
                    var personels = await _personelHistoryRepository.GetAllPersonelCodeAsync();

                    if (personels == null || personels.Count == 0)
                        return new List<PersonelSignatureUpdateDto>();

                    var signatures = new ConcurrentBag<PersonelSignatureUpdateDto>();

                    await Parallel.ForEachAsync(
                        personels,
                        new ParallelOptions
                        {
                            MaxDegreeOfParallelism = 10
                        },
                        async (personel, cancellationToken) =>
                        {
                            try
                            {
                                var session = await GetValidSessionAsync();

                                var data = await _personelHistoryRepository
                                    .GetEmployeeSignatureAsync(session, personel.EmployeeCode);

                                if (data == null || string.IsNullOrWhiteSpace(data.smg_112))
                                    return;

                                signatures.Add(new PersonelSignatureUpdateDto
                                {
                                    EmployeeCode = personel.EmployeeCode,
                                    SignatureImageCode = data.signatureno,
                                    SignatureImage = Convert.FromBase64String(data.smg_112)
                                });
                            }
                            catch (FormatException)
                            {
                            }
                            catch (Exception ex)
                            {
                                //_logger.LogError(
                                //    ex,
                                //    "Error while fetching signature for employee {EmployeeCode}.",
                                //    personel.EmployeeCode);
                            }
                        });

                    return signatures.ToList();
                },
                async (signatures, logId) =>
                {
                    if (signatures.Count == 0)
                        return;

                    await _personelHistoryRepository.ExecuteInTransactionAsync(
                        async (conn, tran) =>
                        {
                            await _personelHistoryRepository.BulkUpdateEmployeeSignatureAsync(
                                signatures,
                                conn,
                                tran);
                        });
                });
        }

        #endregion

        #region SyncPersonelAsync

        // در شرکت استفاده می شود
        public Task GetEmployeeSpecGroupAsyncMock() => ExecuteSyncAsync("PersonelsSync", _personelHistoryRepository.GetAllPersonelsAsync, async (data, logId) =>
        {
            var PersonelMapping = await _personelHistoryRepository.GetPersonelsMappingAsync();

            var dtos = data.Select(s => s.ToPersonelDto(PersonelMapping)).ToList();


            await _personelHistoryRepository.ExecuteInTransactionAsync(async (conn, tran) =>
            {
                await _personelHistoryRepository.ClearStagingPersonelsAsync(conn, tran);
                await _personelHistoryRepository.BulkInsertToStagingPersonelsAsync(dtos, conn, tran);
                await _personelHistoryRepository.MergePersonelsAsync(logId, conn, tran);
            });
        });

        // در بانک استفاده می شود
        public Task GetEmployeeSpecGroupAsync() => ExecuteSyncAsync("PersonelsSync", async () =>
        {
            //var token = await _personelHistoryRepository.GetTokenAsync();
            var session = await GetValidSessionAsync();

            return await _personelHistoryRepository.GetAllPersonelServiceAsync(session);
        },
        async (data, logId) =>
        {
            var PersonelMapping = await _personelHistoryRepository.GetPersonelsMappingAsync();

            var dtos = data.Where(x => x.PrsVazKhedmatCode == "73" ||
                x.PrsVazKhedmatCode == "79" ||
                x.PrsVazKhedmatCode == "82").Select(s => s.ToPersonelDto(PersonelMapping)).DistinctBy(x => x.EmployeeCode).ToList();

            await _personelHistoryRepository.ExecuteInTransactionAsync(async (conn, tran) =>
            {
                await _personelHistoryRepository.ClearStagingPersonelsAsync(conn, tran);
                await _personelHistoryRepository.BulkInsertToStagingPersonelsAsync(dtos, conn, tran);
                await _personelHistoryRepository.MergePersonelsAsync(logId, conn, tran);
            });
        });

        //public Task GetEmployeeSpecAsync(string dpCode) => ExecuteSyncAsync("PersonelsSync", () => _personelHistoryRepository.GetPersonelAsync(dpCode), async (data, logId) =>
        //{
        //    var PersonelMapping = await _personelHistoryRepository.GetPersonelsMappingAsync();

        //    var dtos = data.Select(s => s.ToPersonelDto(PersonelMapping)).ToList();


        //    await _personelHistoryRepository.ExecuteInTransactionAsync(async (conn, tran) =>
        //    {
        //        await _personelHistoryRepository.ClearStagingPersonelsAsync(conn, tran);
        //        await _personelHistoryRepository.BulkInsertToStagingPersonelsAsync(dtos, conn, tran);
        //        await _personelHistoryRepository.MergePersonelsAsync(logId, conn, tran);
        //    });
        //});

        // در بانک استفاده می شود
        public Task GetEmployeeSpecAsync(string dpCode) => ExecuteSyncAsync("PersonelsSync", async () =>
        {
            //var token = await _personelHistoryRepository.GetTokenAsync();
            var session = await GetValidSessionAsync();

            return await _personelHistoryRepository.GetPersonelServiceAsync(session, dpCode);
        },
        async (data, logId) =>
        {
            if (data == null)
                return;

            var allowedCodes = new[] { "73", "79", "82" };

            if (!allowedCodes.Contains(data.PrsVazKhedmatCode))
                return;

            var PersonelMapping = await _personelHistoryRepository.GetPersonelsMappingAsync();

            var dtos = new List<PersonelDto>
            {
                data.ToPersonelDto(PersonelMapping)
            };

            await _personelHistoryRepository.ExecuteInTransactionAsync(
                async (conn, tran) =>
                {
                    await _personelHistoryRepository.ClearStagingPersonelsAsync(conn, tran);
                    await _personelHistoryRepository.BulkInsertToStagingPersonelsAsync(dtos, conn, tran);
                    await _personelHistoryRepository.MergePersonelsAsync(logId, conn, tran);
                });
        });



        #endregion

        #region tarkib 3 method

        public Task GetEmployeeInformationAsync(string dpCode) => ExecuteSyncAsync("PersonelsInformationSync",async () =>
        {
            var session = await GetValidSessionAsync();

            if (session == null || string.IsNullOrEmpty(session.Token))
            {
                throw new BusinessException("کاربر گرامی امکان دریافت توکن وجود ندارد لطفا 60 ثانیه دیگر امتحان نمایید.");
            }

            var personel = await ExecuteService(
                () => _personelHistoryRepository.GetPersonelServiceAsync(session, dpCode),
                "دریافت اطلاعات پرسنل");

            if (personel == null)
            {
                throw new BusinessException(
                    $"کاربر گرامی اطلاعات پرسنل با کد {dpCode} در سامانه برسام معتبر نمی باشد.");
            }


            var image = await ExecuteService(
                () => _personelHistoryRepository.GetEmployeeImageAsync(session, dpCode),
                "دریافت تصویر پرسنل");

            var signature = await ExecuteService(
                () => _personelHistoryRepository.GetEmployeeSignatureAsync(session, dpCode),
                "دریافت امضای پرسنل");

           // await Task.WhenAll(image, signature);

            return new EmployeeSyncDto
            {
                Personel = personel,
                Image = image,
                Signature = signature
            };
        },
        async (data, logId) =>
        {
            if (data.Personel == null)
            {
                throw new Exception(
                    $"کاربر گرامی اطلاعات پرسنل با کد {dpCode} یافت نشد.");
            }

            var PersonelMapping = await _personelHistoryRepository.GetPersonelsMappingAsync();
        
            var dtos = new List<PersonelDto>
            {
                data.Personel.ToPersonelDto(PersonelMapping)
            };


            await _personelHistoryRepository.ExecuteInTransactionAsync(async (conn, tran) =>
            {
                await _personelHistoryRepository.ClearStagingPersonelsAsync(conn, tran);
                await _personelHistoryRepository.BulkInsertToStagingPersonelsAsync(dtos, conn, tran);
                await _personelHistoryRepository.MergePersonelsAsync(logId, conn, tran);
                if (data.Image != null && !string.IsNullOrWhiteSpace(data.Image.PImage))
                {
                    byte[] imageBytes = Convert.FromBase64String(data.Image.PImage);
                    await _personelHistoryRepository.UpdateEmployeeImageAsync(data.Image.PersonCode, imageBytes, conn, tran); 
                }
                if (data.Signature != null && !string.IsNullOrWhiteSpace(data.Signature.smg_112))
                {
                    var signatureBytes = Convert.FromBase64String(data.Signature.smg_112);
                    await _personelHistoryRepository.UpdateEmployeeSignatureAsync(data.Signature.PersonCode, signatureBytes, data.Signature.signatureno, conn, tran); 
                }
            });
        });

        private async Task<T> ExecuteService<T>(Func<Task<T>> action,string serviceName)
        {
            try
            {
                return await action();
            }
            catch (Exception ex)
            {
                throw new BusinessException($"کاربر گرامی خطا در {serviceName}: {ex.Message}");
            }
        }

        #endregion

        #region ExecuteSyncAsync

        //private async Task ExecuteSyncAsync<T>(string syncName, Func<Task<List<T>>> fetchData, Func<List<T>, long, Task> processData)
        //{
        //    var startTime = DateTime.Now;
        //    long logId = 0;

        //    if (!await _personelHistoryRepository.AcquireLockAsync(syncName, AppName))
        //        throw new Exception($"عملیات {syncName} در حال اجراست.");

        //    try
        //    {
        //        logId = await _personelHistoryRepository.CreateSyncLogAsync(new SyncLog { SyncName = syncName, StartTime = startTime, Status = "Running" });

        //        var data = await fetchData();
        //        await processData(data, logId);

        //        var endTime = DateTime.Now;
        //        await _personelHistoryRepository.FinalizeSyncLogAsync(logId, "Success", data.Count, endTime);
        //        await _personelHistoryRepository.UpdateSyncStateAsync(syncName, "Success", data.Count, (int)(endTime - startTime).TotalSeconds);
        //    }
        //    catch (Exception ex)
        //    {
        //        await _personelHistoryRepository.LogSyncErrorAsync(new SyncError { SyncName = syncName, ErrorMessage = ex.Message, StackTrace = ex.StackTrace, CreatedAt = DateTime.Now });
        //        if (logId > 0) await _personelHistoryRepository.FinalizeSyncLogAsync(logId, "Failed", 0, DateTime.Now, ex.Message);
        //        await _personelHistoryRepository.UpdateSyncStateAsync(syncName, "Failed", 0, 0, ex.Message);
        //        throw;
        //    }
        //    finally
        //    {
        //        await _personelHistoryRepository.ReleaseLockAsync(syncName);
        //    }
        //}

        private async Task ExecuteSyncAsync<T>(string syncName, Func<Task<T>> fetchData, Func<T, long, Task> processData)
        {
            var startTime = DateTime.Now;
            long logId = 0;
            int recordCount = 0;

            if (!await _personelHistoryRepository.AcquireLockAsync(syncName, AppName))
                throw new Exception($"عملیات {syncName} در حال اجراست.");

            try
            {
                logId = await _personelHistoryRepository.CreateSyncLogAsync(
                    new SyncLog
                    {
                        SyncName = syncName,
                        StartTime = startTime,
                        Status = "Running"
                    });

                var data = await fetchData();

                await processData(data, logId);

                // محاسبه تعداد رکوردها
                if (data is System.Collections.ICollection collection)
                {
                    recordCount = collection.Count;
                }
                else if (data != null)
                {
                    recordCount = 1;
                }

                var endTime = DateTime.Now;

                await _personelHistoryRepository.FinalizeSyncLogAsync(
                    logId,
                    "Success",
                    recordCount,
                    endTime);

                await _personelHistoryRepository.UpdateSyncStateAsync(
                    syncName,
                    "Success",
                    recordCount,
                    (int)(endTime - startTime).TotalSeconds);
            }
            catch (Exception ex)
            {
                await _personelHistoryRepository.LogSyncErrorAsync(
                    new SyncError
                    {
                        SyncName = syncName,
                        ErrorMessage = ex.Message,
                        StackTrace = ex.StackTrace,
                        CreatedAt = DateTime.Now
                    });

                if (logId > 0)
                {
                    await _personelHistoryRepository.FinalizeSyncLogAsync(
                        logId,
                        "Failed",
                        0,
                        DateTime.Now,
                        ex.Message);
                }

                await _personelHistoryRepository.UpdateSyncStateAsync(
                    syncName,
                    "Failed",
                    0,
                    0,
                    ex.Message);

                throw;
            }
            finally
            {
                await _personelHistoryRepository.ReleaseLockAsync(syncName);
            }
        }


        #endregion

        #region Token

        //public async Task<string> GetTokenAsync()
        //{
        //    var client = new RestClient();

        //    var request = new RestRequest(
        //        "https://webapi.hris.bm/api/User/Login",
        //        Method.Get);

        //    request.AddQueryParameter("userName", "amvalanbar");
        //    request.AddQueryParameter("passwd", "A123456");

        //    var response = await client.ExecuteAsync(request);

        //    if (!response.IsSuccessful)
        //    {
        //        throw new Exception(
        //            $"Login failed. StatusCode: {response.StatusCode}, Error: {response.ErrorMessage}");
        //    }

        //    if (string.IsNullOrWhiteSpace(response.Content))
        //    {
        //        throw new Exception("Token is empty.");
        //    }

        //    return response.Content.Trim('"');
        //}

        private async Task<HrisSession> GetValidSessionAsync()
        {
            // حالت قبل
            //if (!string.IsNullOrEmpty(_token) &&
            //    DateTime.UtcNow < _expiresAt)
            //{
            //    return _token;
            //}

            //await _tokenLock.WaitAsync();

            //try
            //{
            //    // ممکن است Thread دیگری قبل از ما Refresh کرده باشد
            //    if (!string.IsNullOrEmpty(_token) &&
            //        DateTime.UtcNow < _expiresAt)
            //    {
            //        return _token;
            //    }

            //    _token = await _personelHistoryRepository.GetTokenAsync();

            //    // اگر توکن 10 دقیقه اعتبار دارد
            //    _expiresAt = DateTime.UtcNow.AddMinutes(9);

            //    return _token;
            //}
            //finally
            //{
            //    _tokenLock.Release();
            //}

            if (_session != null &&
                DateTime.UtcNow < _expiresAt)
            {
                return _session;
            }

            await _tokenLock.WaitAsync();

            try
            {
                if (_session != null &&
                    DateTime.UtcNow < _expiresAt)
                {
                    return _session;
                }

                _session = await _personelHistoryRepository.GetTokenAsync();

                _expiresAt = DateTime.UtcNow.AddMinutes(9);

                return _session;
            }
            finally
            {
                _tokenLock.Release();
            }
        }

        #endregion
    }
}
