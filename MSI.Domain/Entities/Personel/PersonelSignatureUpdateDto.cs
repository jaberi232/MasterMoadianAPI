using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.Entities.Personel
{
    public class PersonelSignatureUpdateDto
    {
        public string? EmployeeCode { get; set; }
        public string? SignatureImageCode { get; set; }
        public byte[]? SignatureImage { get; set; }
    }
}
