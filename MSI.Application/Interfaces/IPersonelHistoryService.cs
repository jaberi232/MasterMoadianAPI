using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Application.Interfaces
{
    public interface IPersonelHistoryService
    {
        Task GetEmployeeSpecGroupAsync();
        Task GetEmployeeSpecGroupAsyncMock();

        Task GetEmployeeSpecAsync(string dpCode);

        Task GetEmployeeSignatureAsync(string dpCode);
        Task GetEmployeeSignatureAsyncMock(string dpCode);

        Task GetEmployeeImageAsync(string dpCode);
        Task GetEmployeeImageAsyncMock(string dpCode);
        //Task<string?> GetTokenAsync();
        Task SyncEmployeeImagesJobAsync();
        Task SyncEmployeeSignatureJobAsync();
        Task GetEmployeeInformationAsync(string dpCode);

    }
}
