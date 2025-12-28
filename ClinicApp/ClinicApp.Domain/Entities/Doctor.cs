using System;
using System.Collections.Generic;
using ClinicApp.Domain.Entities.Common;

namespace ClinicApp.Domain.Entities
{
    public class Doctor : BaseEntity
    {
        public int DoctorId { get; set; }
        public int ClinicId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public bool IsActive { get; set; } = true;
        public Clinic Clinic { get; set; } = null!;
        public ICollection<ApplicationUser> Patients { get; set; } = new List<ApplicationUser>();
        public ICollection<Treatment> Treatments { get; set; } = new List<Treatment>(); // ✅ YENİ

        public string FullName => $"{FirstName} {LastName}";
    }
}