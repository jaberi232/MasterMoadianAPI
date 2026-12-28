using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.DTOs.Personels
{
    public class PersonelDto
    {
        public Guid? PersonnelID { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? FatherName { get; set; }

        public int? Sexuality { get; set; }

        public int? IdentityNumber { get; set; }

        public string? NationalCode { get; set; }

        public string? EmployeeCode { get; set; }

        public string? EmployeePost { get; set; }

        public string? EmailAddress { get; set; }

        public string? CellPhone { get; set; }

        public string? Description { get; set; }

        public string? InsertUser { get; set; } = null!;

        public DateTime? InsertDate { get; set; }

        public string? UpdateUser { get; set; }

        public DateTime? UpdateDate { get; set; }

        public long? ClientID { get; set; }

        public string? BirthPlace { get; set; }

        public string? BirthDate { get; set; }

        public string? EmploymentStatus { get; set; }

        public string? EducationDegree { get; set; }

        public string? ServiceLocation { get; set; }

        public string? HireDate { get; set; }

        public string? EmploymentType { get; set; }

        public string? OrganizationPosition { get; set; }

        public int? IsActive { get; set; } = 1;

        public byte[]? PersonnelImage { get; set; }

        public byte[]? SignatureImage { get; set; }

        public Guid? DepartmentID { get; set; }
    }
}
