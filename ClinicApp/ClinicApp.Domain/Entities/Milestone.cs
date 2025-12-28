using System;
using ClinicApp.Domain.Entities.Common;

namespace ClinicApp.Domain.Entities
{
    public class Milestone : BaseEntity
    {
        public int MilestoneId { get; set; }
        public int TreatmentId { get; set; }
        
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public MilestoneType Type { get; set; }
        public int DaysFromSurgery { get; set; }
        public int PointsReward { get; set; } = 10;
        
        public bool IsCompleted { get; set; } = false;
        public DateTime? CompletedAt { get; set; }
        public bool NotificationSent { get; set; } = false;
        
        public string? VideoUrl { get; set; }
        public string? ImageUrl { get; set; }
        public Treatment Treatment { get; set; } = null!;
    }
}