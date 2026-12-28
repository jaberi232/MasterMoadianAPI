using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.Entities.Personel
{
    public class PersonelCodeDto
    {
        public string? EmployeeCode { get; set; }
        public byte[]? PersonnelImage { get; set; }
        public byte[]? SignatureImage { get; set; }
    }
}
