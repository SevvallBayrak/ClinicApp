using System;
using ClinicApp.Domain.Entities.Common;

namespace ClinicApp.Domain.Entities
{
    public class MilestoneTemplate : BaseEntity
    {
        public int TemplateId { get; set; }
        public int? ClinicId { get; set; }
        
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public MilestoneType Type { get; set; }
        public int DaysFromSurgery { get; set; }
        public int PointsReward { get; set; } = 10;
        
        public string? VideoUrl { get; set; }
        public string? ImageUrl { get; set; }
        
        public bool IsActive { get; set; } = true;
        public bool IsDefault { get; set; } = false;
        public Clinic? Clinic { get; set; }
    }

    public enum MilestoneType
    {
        PreOp,
        OperationDay,
        PostOp,
        Washing,
        ShockLoss,
        Growth,
        Final
    }
}