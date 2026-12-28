using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.DTOs.Personels
{
    public class PersonelToServicesDto
    {
        public string? PersonCode { get; set; }

        public string? FName { get; set; }

        public string? LName { get; set; }

        public string? DPCode { get; set; }

        public string? DepTitle { get; set; }

        public string? NoePostName { get; set; }

        public string? IDN_NoePostCode { get; set; }

        public string? JobCode { get; set; }

        public string? JobTitle { get; set; }

        public string? PrsVazKhedmatCode { get; set; }

        public string? PrsVazKhedmatName { get; set; }
    }
}
