using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicApp.Domain.Entities;

namespace ClinicApp.Application.DTOs.MilestoneTemplates
{
    public class CreateMilestoneTemplateRequest
    {
        
        public string Title { get; set; } = default!;
        public string? Description { get; set; }= default!;
        public MilestoneType Type { get; set; }= default!;
        public int DaysFromSurgery { get; set; }= default!;
        public int PointsReward { get; set; } = 10;
        
        public string? VideoUrl { get; set; }= default!;
        public string? ImageUrl { get; set; }= default!;
        
        public bool IsActive { get; set; } = true;
        public bool IsDefault { get; set; } = false;
    }
}