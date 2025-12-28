using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicApp.Domain.Entities;
using ClinicApp.Domain.Entities.Common;

namespace ClinicApp.Application.DTOs.PatientPhotos
{
    public class CreatePatientPhotoRequest
    {
        public PhotoType PhotoType { get; set; } = default!;
        public string PhotoUrl { get; set; }  = default!;
        public int DaysAfterSurgery { get; set; } = default!;
        
        public bool IsApproved { get; set; } = false;
        public int? ApprovedByDoctorId { get; set; } = default!;
        public DateTime? ApprovalDate { get; set; } = default!;
        public string? DoctorNotes { get; set; } = default!;
        
        public DateTime PhotoDate { get; set; } = default!;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
    }
}