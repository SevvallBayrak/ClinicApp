using System;
using System.Collections.Generic;
using ClinicApp.Domain.enums;

namespace ClinicApp.Domain.Entities.Common
{
    public class ApplicationUser : BaseEntity
    {
        public int UserId { get; set; }
        public UserType UserType { get; set; }

        public int? ClinicId { get; set; }
        public int? DoctorId { get; set; }
        public string? RegistrationCode { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? Phone { get; set; }
        
        
        public bool IsVerified { get; set; } = false; 
        public bool IsActive { get; set; } = true;
        
        public Clinic? Clinic { get; set; }
        public Doctor? Doctor { get; set; }
        public ICollection<Treatment> Treatments { get; set; } = new List<Treatment>();
        public ICollection<PatientPhoto> Photos { get; set; } = new List<PatientPhoto>();

        public string FullName => $"{FirstName} {LastName}";
    }

   
}