using MSI.Domain.DTOs.Personels;
using MSI.Domain.Entities.Personel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Application.Mapper
{
    public static class PersonelMapper
    {
        public static PersonelDto ToPersonelDto(this PersonelToServicesDto s, Dictionary<string, Guid> PersonelMapping)
        {
            var id = Guid.NewGuid();
            PersonelMapping.TryGetValue(s.DPCode ?? string.Empty, out var departmentId);

            return new PersonelDto
            {
                PersonnelID = id,

                FirstName = s.FName,
                LastName = s.LName,
                EmploymentType = s.PrsVazKhedmatName,
                //FatherName = s.FatherName,
                //NationalCode = s.NationalCode,
                EmployeeCode = s.PersonCode,
                EmployeePost = s.NoePostName,
                ServiceLocation = s.DepTitle,
                OrganizationPosition = s.JobTitle,
                //EmploymentStatus = s.PrsVazKhedmatName,
                InsertUser = "Barsaam.WebAPI",
                InsertDate = DateTime.Now,
                IsActive = 0,
                DepartmentID = departmentId == Guid.Empty ? null : departmentId

                //Individual = new Individual
                //{
                //    IndividualID = id,
                //    IndividualName = $"{s.FName} {s.LName}",
                //    IndividualCode = s.PersonCode,
                //    IndividualType = 1,
                //    //DepartmentID = null,
                //    IsActive = true,
                //    InsertDate = DateTime.Now,
                //    InsertUser = "Barsaam.WebAPI",
                //    ReferenceID = s.NationalCode
                //}
            };
        }
    }
}
