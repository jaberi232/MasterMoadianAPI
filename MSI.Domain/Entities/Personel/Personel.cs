using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.Entities.Personel
{
    public class Personel
    {
        [Key]
        public Guid PersonnelID { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        [StringLength(50)]
        public string? FatherName { get; set; }

        public int? Sexuality { get; set; }

        public int? IdentityNumber { get; set; }

        [StringLength(50)]
        public string? NationalCode { get; set; }

        [StringLength(50)]
        public string? EmployeeCode { get; set; }

        [StringLength(100)]
        public string? EmployeePost { get; set; }

        [StringLength(100)]
        public string? EmailAddress { get; set; }

        [StringLength(50)]
        public string? CellPhone { get; set; }

        public string? Description { get; set; }

        [Required]
        [StringLength(50)]
        public string InsertUser { get; set; } = null!;

        [Required]
        public DateTime InsertDate { get; set; }

        [StringLength(50)]
        public string? UpdateUser { get; set; }

        public DateTime? UpdateDate { get; set; }

        public long? ClientID { get; set; }

        [StringLength(200)]
        public string? BirthPlace { get; set; }

        [StringLength(100)]
        public string? BirthDate { get; set; }

        [StringLength(100)]
        public string? EmploymentStatus { get; set; }

        [StringLength(200)]
        public string? EducationDegree { get; set; }

        [StringLength(200)]
        public string? ServiceLocation { get; set; }

        [StringLength(100)]
        public string? HireDate { get; set; }

        [StringLength(100)]
        public string? EmploymentType { get; set; }

        [StringLength(200)]
        public string? OrganizationPosition { get; set; }

        [Required]
        public int IsActive { get; set; } = 1;

        public byte[]? PersonnelImage { get; set; }

        public byte[]? SignatureImage { get; set; }

        // Navigation Property
        //[ForeignKey(nameof(PersonnelID))]
        //public virtual Individual? Individual { get; set; }
    }
}
