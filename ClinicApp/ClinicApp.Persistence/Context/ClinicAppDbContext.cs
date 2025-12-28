using Microsoft.EntityFrameworkCore;
using ClinicApp.Domain.Entities;
using ClinicApp.Domain.Entities.Common;

namespace ClinicApp.Persistence.Context 
{
    public class ClinicAppDbContext : DbContext
    {
        public ClinicAppDbContext(DbContextOptions<ClinicAppDbContext> options) 
            : base(options)
        {
        }
        public DbSet<ApplicationUser> Users { get; set; }

        public DbSet<Clinic> Clinics { get; set; } 
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<PatientPhoto> PatientPhotos { get; set; }
        public DbSet<Treatment> Treatments { get; set; }
        public DbSet<MilestoneTemplate> MilestoneTemplates { get; set; }
        public DbSet<Milestone> Milestones { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ✅ Treatment Configuration
        modelBuilder.Entity<Treatment>(entity =>
        {
            entity.HasKey(t => t.TreatmentId);
            entity.Property(t => t.Status).HasConversion<string>();
            entity.Property(t => t.Area).HasConversion<string>();
            entity.Property(t => t.Technique).HasConversion<string>();
            
            entity.HasOne(t => t.User)
                .WithMany(u => u.Treatments)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(t => t.Clinic)
                .WithMany(c => c.Treatments)
                .HasForeignKey(t => t.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(t => t.Doctor)
                .WithMany(d => d.Treatments)
                .HasForeignKey(t => t.DoctorId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ✅ MilestoneTemplate Configuration
        modelBuilder.Entity<MilestoneTemplate>(entity =>
        {
            entity.HasKey(mt => mt.TemplateId);
            entity.Property(mt => mt.Type).HasConversion<string>();
            
            entity.HasOne(mt => mt.Clinic)
                .WithMany(c => c.MilestoneTemplates)
                .HasForeignKey(mt => mt.ClinicId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ✅ Milestone Configuration
        modelBuilder.Entity<Milestone>(entity =>
        {
            entity.HasKey(m => m.MilestoneId);
            entity.Property(m => m.Type).HasConversion<string>();
            
            entity.HasOne(m => m.Treatment)
                .WithMany(t => t.Milestones)
                .HasForeignKey(m => m.TreatmentId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasIndex(m => new { m.TreatmentId, m.DaysFromSurgery });
        });

        // ✅ PatientPhoto Configuration Update
        modelBuilder.Entity<PatientPhoto>(entity =>
        {
            entity.HasKey(p => p.PhotoId);
            entity.Property(p => p.PhotoType).HasConversion<string>();
            
            entity.HasOne(p => p.Treatment)
                .WithMany(t => t.Photos)
                .HasForeignKey(p => p.TreatmentId)
                .OnDelete(DeleteBehavior.SetNull);
                
            entity.HasOne(p => p.ApprovedByDoctor)
                .WithMany()
                .HasForeignKey(p => p.ApprovedByDoctorId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
    }
}