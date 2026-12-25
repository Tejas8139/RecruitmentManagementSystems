using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Infrastructure.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<Interview> Interviews { get; set; }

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
                new Job { Id = Guid.Parse("9658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), Title = ".Net Developer", DepartmentId = Guid.Parse("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), Location = "Pune", MinimumExperience = 3, MaximumExperience = 5, Status = Domain.Enum.JobStatus.Open, Description = "Greate Company", CreatedAt = new DateTime(2026, 12, 24, 8, 54, 0, DateTimeKind.Utc) },
                new Job { Id = Guid.Parse("1658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), Title= "Java Developer", DepartmentId = Guid.Parse("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), Location= "Mumbai", MinimumExperience=8, MaximumExperience = 15, Status = Domain.Enum.JobStatus.Open, Description="Greate Company", CreatedAt = new DateTime(2026, 12, 24, 9, 54, 0, DateTimeKind.Utc) }
                
                );
        }
    }
}
