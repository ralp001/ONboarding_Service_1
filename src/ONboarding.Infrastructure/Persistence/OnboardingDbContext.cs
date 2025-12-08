using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;

namespace Onboarding.Infrastructure.Persistence
{
    // The DbContext represents a session with the database.
    public class OnboardingDbContext : DbContext, IOnboardingDbContext // Implementing an interface for testing later
    {
        // Define all entities as DbSet properties (these become tables in the database)
        public DbSet<ParentGuardian> ParentGuardians { get; set; } = default!;
        public DbSet<StaffProfile> StaffProfiles { get; set; } = default!;
        public DbSet<Student> Students { get; set; } = default!;
        public DbSet<AdmissionApplication> AdmissionApplications { get; set; } = default!;
        public DbSet<Document> Documents { get; set; } = default!;
        public DbSet<Interview> Interviews { get; set; } = default!;
        public DbSet<StudentParentLink> StudentParentLinks { get; set; } = default!;
        public DbSet<AdmissionApplicationHistoryRecord> AdmissionApplicationHistory { get; set; }


        public OnboardingDbContext(DbContextOptions<OnboardingDbContext> options)
            : base(options)
        {
        }

        // Configuration for the database schema, relationships, and constraints
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- 1. Primary Keys & Indices ---

            // Ensure StudentId is unique for login
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.StudentId)
                .IsUnique();

            // Ensure Email is unique for Parent/Staff login
            modelBuilder.Entity<ParentGuardian>()
                .HasIndex(p => p.Email)
                .IsUnique();

            modelBuilder.Entity<StaffProfile>()
                .HasIndex(s => s.Email)
                .IsUnique();

            // --- 2. Many-to-Many Relationship (Student-Parent) ---

            // Configure the StudentParentLink as a joint primary key
            modelBuilder.Entity<StudentParentLink>()
                .HasKey(l => new { l.StudentId, l.ParentGuardianId });

            modelBuilder.Entity<StudentParentLink>()
                .HasOne(l => l.Student)
                .WithMany(s => s.ParentLinks)
                .HasForeignKey(l => l.StudentId);

            modelBuilder.Entity<StudentParentLink>()
                .HasOne(l => l.ParentGuardian)
                .WithMany(p => p.StudentLinks) // Requires adding ICollection<StudentParentLink> StudentLinks to ParentGuardian entity
                .HasForeignKey(l => l.ParentGuardianId);

            // --- 3. One-to-Many/One-to-Zero Relationships ---

            // Application -> Documents (One Application has many Documents)
            modelBuilder.Entity<AdmissionApplication>()
                .HasMany(a => a.RequiredDocuments)
                .WithOne(d => d.Application)
                .HasForeignKey(d => d.AdmissionApplicationId);

            // Application -> Interview (One Application has zero or one Interview)
            modelBuilder.Entity<AdmissionApplication>()
                .HasOne(a => a.InterviewDetails)
                .WithOne(i => i.Application)
                .HasForeignKey<Interview>(i => i.AdmissionApplicationId);
        }
    }
}