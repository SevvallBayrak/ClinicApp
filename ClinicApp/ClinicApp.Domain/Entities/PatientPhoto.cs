using System;
using System.ComponentModel.DataAnnotations;
using ClinicApp.Domain.Entities.Common;

namespace ClinicApp.Domain.Entities
{
    public class PatientPhoto : BaseEntity
    {
        [Key]
        public int PhotoId { get; set; }
        
        public int UserId { get; set; }
        public int? TreatmentId { get; set; }
        
        public PhotoType PhotoType { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
        public int DaysAfterSurgery { get; set; }
        
        public bool IsApproved { get; set; } = false;
        public int? ApprovedByDoctorId { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? DoctorNotes { get; set; }
        
        public DateTime PhotoDate { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        public ApplicationUser User { get; set; } = null!;
        public Treatment? Treatment { get; set; }
        public Doctor? ApprovedByDoctor { get; set; }
    }
    
    public enum PhotoType
    {
        Before,
        Progress,
        After
    }
}