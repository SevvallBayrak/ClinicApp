using System;
using System.Collections.Generic;
using ClinicApp.Domain.Entities.Common;

namespace ClinicApp.Domain.Entities
{
    public class Treatment : BaseEntity
    {
        public int TreatmentId { get; set; }
        public int UserId { get; set; }
        public int ClinicId { get; set; }
        public int? DoctorId { get; set; }
        
        public DateTime SurgeryDate { get; set; }
        public int? GraftCount { get; set; }
        public TreatmentArea? Area { get; set; }
        public TreatmentTechnique? Technique { get; set; }
        public TreatmentStatus Status { get; set; } = TreatmentStatus.Scheduled;
        
        public int TotalPoints { get; set; } = 0;
        public decimal CompletionPercentage { get; set; } = 0;
        
        public DateTime? CompletedAt { get; set; }
        public string? Notes { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public Clinic Clinic { get; set; } = null!;
        public Doctor? Doctor { get; set; }
        public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
        public ICollection<PatientPhoto> Photos { get; set; } = new List<PatientPhoto>();
    }

    public enum TreatmentArea
    {
        Frontal,
        Crown,
        Full,
        Beard,
        Eyebrow
    }

    public enum TreatmentTechnique
    {
        FUE,
        DHI,
        SapphireFUE,
        Other
    }

    public enum TreatmentStatus
    {
        Scheduled,
        Ongoing,
        Completed,
        Cancelled
    }
}