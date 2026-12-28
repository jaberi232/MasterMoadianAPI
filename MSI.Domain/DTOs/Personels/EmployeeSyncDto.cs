using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.DTOs.Personels
{
    public class EmployeeSyncDto
    {
        public PersonelToServicesDto? Personel { get; set; }

        public EmployeeImageDto? Image { get; set; }

        public EmployeeSignatureDto? Signature { get; set; }
    }
}
