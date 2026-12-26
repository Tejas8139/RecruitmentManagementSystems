using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using RMS.Domain.Entities;
using RMS.Domain.Enum;
using RMS.Infrastructure.Identity;

namespace RMS.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<Interview> Interviews { get; set; }
        public DbSet<Resume> Resumes => Set<Resume>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>().HasData(
                new Department { Id = Guid.Parse("4658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), Name = "Human Resources", Description="This is Human Resource post need 5+ experience", IsActive= true },
                new Department { Id = Guid.Parse("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), Name = "Software Engineering", Description = "This is .Net Developer post need 2+ experience", IsActive = true },
                new Department { Id = Guid.Parse("6658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), Name = "Product Management", Description = "This is Product Management post need 8+ experience", IsActive = true },
                new Department { Id = Guid.Parse("7658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), Name = "Tester", Description = "This is Tester post need 7+ experience", IsActive = true }
        );
            modelBuilder.Entity<Job>().HasData(
    // Human Resources
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
        Title = "HR Executive",
        Description = "Manage recruitment, onboarding and employee records.",
        DepartmentId = Guid.Parse("4658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Pune",
        MinimumExperience = 1,
        MaximumExperience = 3,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
        Title = "Talent Acquisition Specialist",
        Description = "Source candidates and coordinate technical interviews.",
        DepartmentId = Guid.Parse("4658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Bangalore",
        MinimumExperience = 2,
        MaximumExperience = 5,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
        Title = "HR Manager",
        Description = "Lead HR operations and employee engagement.",
        DepartmentId = Guid.Parse("4658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Mumbai",
        MinimumExperience = 6,
        MaximumExperience = 10,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },

    // Software Engineering
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000004"),
        Title = ".NET Backend Developer",
        Description = "Develop REST APIs using ASP.NET Core and EF Core.",
        DepartmentId = Guid.Parse("5658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Pune",
        MinimumExperience = 2,
        MaximumExperience = 5,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000005"),
        Title = "Angular Developer",
        Description = "Build responsive frontend applications using Angular.",
        DepartmentId = Guid.Parse("5658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Bangalore",
        MinimumExperience = 2,
        MaximumExperience = 4,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000006"),
        Title = "Senior Full Stack Developer",
        Description = "Develop enterprise applications using .NET and Angular.",
        DepartmentId = Guid.Parse("5658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Hyderabad",
        MinimumExperience = 5,
        MaximumExperience = 8,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },

    // Product Management
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000007"),
        Title = "Associate Product Manager",
        Description = "Assist with product planning and requirement analysis.",
        DepartmentId = Guid.Parse("6658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Pune",
        MinimumExperience = 1,
        MaximumExperience = 3,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000008"),
        Title = "Product Owner",
        Description = "Manage product backlog and coordinate Agile teams.",
        DepartmentId = Guid.Parse("6658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Bangalore",
        MinimumExperience = 4,
        MaximumExperience = 7,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000009"),
        Title = "Senior Product Manager",
        Description = "Define product strategy and manage delivery roadmaps.",
        DepartmentId = Guid.Parse("6658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Mumbai",
        MinimumExperience = 7,
        MaximumExperience = 12,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },

    // Testing / QA
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000010"),
        Title = "Manual Test Engineer",
        Description = "Execute test cases and report application defects.",
        DepartmentId = Guid.Parse("7658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Pune",
        MinimumExperience = 1,
        MaximumExperience = 3,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000011"),
        Title = "Automation Test Engineer",
        Description = "Develop automated tests using Selenium and C#.",
        DepartmentId = Guid.Parse("7658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Hyderabad",
        MinimumExperience = 3,
        MaximumExperience = 6,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    },
    new Job
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000012"),
        Title = "QA Lead",
        Description = "Lead QA activities and define testing strategies.",
        DepartmentId = Guid.Parse("7658E3A8-B9AD-48B6-B64F-03270AD9FDC8"),
        Location = "Bangalore",
        MinimumExperience = 6,
        MaximumExperience = 10,
        Status = JobStatus.Open,
        CreatedAt = new DateTime(2026, 12, 25, 9, 0, 0, DateTimeKind.Utc)
    }
);
            modelBuilder.Entity<Department>().HasIndex(d => d.Name).IsUnique();
            modelBuilder.Entity<Candidate>().HasIndex(c => c.UserId).IsUnique();
            modelBuilder.Entity<Candidate>().HasIndex(c => c.Email).IsUnique();

            modelBuilder.Entity<JobApplication>().HasIndex(a => new { a.CandidateId, a.JobId }).IsUnique();


            //Department → Jobs
            modelBuilder.Entity<Job>().HasOne(j => j.Department).WithMany()
              .HasForeignKey(j => j.DepartmentId).OnDelete(DeleteBehavior.Restrict);

            //Candidate → JobApplications
            modelBuilder.Entity<JobApplication>() .HasOne(a => a.Candidate)
                .WithMany().HasForeignKey(a => a.CandidateId).OnDelete(DeleteBehavior.Restrict);

            //Job → JobApplications
            modelBuilder.Entity<JobApplication>().HasOne(a => a.Job)
                .WithMany().HasForeignKey(a => a.JobId).OnDelete(DeleteBehavior.Restrict);

            //JobApplication → Interviews
            modelBuilder.Entity<Interview>().HasOne(i => i.JobApplication).WithMany()
             .HasForeignKey(i => i.JobApplicationId).OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Resume>().HasOne(r => r.JobApplication)
                .WithMany().HasForeignKey(r => r.JobApplicationId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Resume>() .HasOne<JobApplication>()
                .WithMany().HasForeignKey(r => r.JobApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Resume>().HasIndex(r => r.JobApplicationId).IsUnique();
            modelBuilder.Entity<Candidate>().HasOne<ApplicationUser>().WithOne()
                        .HasForeignKey<Candidate>(c => c.UserId).OnDelete(DeleteBehavior.Restrict);
        }

    }
}
