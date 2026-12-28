using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MSI.Domain.DTOs.Personels
{
    public class PersonelServiceDto
    {
        public string? PersonCode { get; set; }

        public string? NationalCode { get; set; }

        public string? FName { get; set; }

        public string? LName { get; set; }

        public string? DPCode { get; set; }

        public string? DepTitle { get; set; }

        public string? UnitCode { get; set; }

        public string? UnitName { get; set; }

        public string? JobCode { get; set; }

        public string? JobTitle { get; set; }

        [JsonPropertyName("Ceretificate_number")]
        public string? CertificateNumber { get; set; }

        public string? FatherName { get; set; }
    }
}
