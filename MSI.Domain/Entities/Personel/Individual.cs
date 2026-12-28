using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.Entities.Personel
{
    public class Individual
    {
        [Key]
        public Guid IndividualID { get; set; }

        [Required]
        [StringLength(500)]
        public string IndividualName { get; set; } = null!;

        [StringLength(500)]
        public string? IndividualCode { get; set; }

        public int IndividualType { get; set; }

        [StringLength(100)]
        public string? Password { get; set; }

        [StringLength(128)]
        public string? PasswordSalt { get; set; }

        public Guid? DepartmentID { get; set; }

        public bool IsActive { get; set; }

        public DateTime? InsertDate { get; set; }

        [StringLength(100)]
        public string? InsertUser { get; set; }

        public DateTime? UpdateDate { get; set; }

        [StringLength(100)]
        public string? UpdateUser { get; set; }

        [StringLength(1000)]
        public string? TokenThumbprint { get; set; }

        public bool? TokenIsNeeded { get; set; }

        public DateTime? TokenExpireDateTime { get; set; }

        [StringLength(50)]
        public string? ReferenceID { get; set; }

        public int? Headship { get; set; }

        public DateTime? PasswordExpiredDate { get; set; }

        public long? Status { get; set; }

        [StringLength(128)]
        public string? SignatureSalt { get; set; }

        public string? SignatureRec { get; set; }

        // Navigation Properties

        //public virtual Personel? Personel { get; set; }

        //public virtual Department? Department { get; set; }

        //public virtual IndividualType? IndividualTypeNavigation { get; set; }
    }
}
