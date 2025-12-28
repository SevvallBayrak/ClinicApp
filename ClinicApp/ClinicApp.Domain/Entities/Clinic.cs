using System;
using System.Collections.Generic;
using ClinicApp.Domain.Entities.Common;

namespace ClinicApp.Domain.Entities
{
    public class Clinic : BaseEntity
    {
        public int ClinicId { get; set; }
        public string ClinicName { get; set; } = string.Empty;
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public string Email { get; set; } = string.Empty;
        public string RegistrationCodePrefix { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public ICollection<Doctor>? Doctors { get; set; }
        public ICollection<ApplicationUser>? Patients { get; set; } 
        public ICollection<Treatment>? Treatments { get; set; } 
        public ICollection<MilestoneTemplate>?MilestoneTemplates { get; set; } 
        public ICollection<PatientPhoto>? Photos { get; set; }
    }
}