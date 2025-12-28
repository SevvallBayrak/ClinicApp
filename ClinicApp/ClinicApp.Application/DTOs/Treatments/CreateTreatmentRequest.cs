using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicApp.Domain.Entities;
using ClinicApp.Domain.Entities.Common;

namespace ClinicApp.Application.DTOs.Treatments
{
    public class CreateTreatmentRequest
    {
        public DateTime SurgeryDate { get; set; }= default!;
        public int? GraftCount { get; set; }= default!;
        public TreatmentArea? Area { get; set; }= default!;
        public TreatmentTechnique? Technique { get; set; }= default!;
        public TreatmentStatus Status { get; set; } = TreatmentStatus.Scheduled;
        
        public int TotalPoints { get; set; } = 0;
        public decimal CompletionPercentage { get; set; } = 0;
        
        public DateTime? CompletedAt { get; set; }= default!;
        public string? Notes { get; set; }= default!;
    }
}