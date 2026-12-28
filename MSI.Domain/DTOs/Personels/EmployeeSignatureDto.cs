using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.DTOs.Personels
{
    public class EmployeeSignatureDto
    {
        public string? PersonCode { get; set; }
        public string? SGN_114 { get; set; }
        public string? missgn_112 { get; set; }
        public string? signatureno { get; set; }
        public string? smg_112 { get; set; }
        public string? active { get; set; }
        public string? enddate { get; set; }
    }
}
