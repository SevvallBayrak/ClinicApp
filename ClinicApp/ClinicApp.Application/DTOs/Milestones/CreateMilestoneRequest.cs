using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicApp.Domain.Entities;

namespace ClinicApp.Application.DTOs.Milestones
{
    public class CreateMilestoneRequest
    {
        public string Title { get; set; } = default!;

        public string? Description { get; set; }= default!;

        public MilestoneType Type { get; set; }= default!;

        public int DaysFromSurgery { get; set; }= default!;

        public int PointsReward { get; set; } = 10;
        
        public bool IsCompleted { get; set; } = false;
        public DateTime? CompletedAt { get; set; }= default!;

        public bool NotificationSent { get; set; } = false;
        
        public string? VideoUrl { get; set; }= default!;

        public string? ImageUrl { get; set; }= default!;

    }
}