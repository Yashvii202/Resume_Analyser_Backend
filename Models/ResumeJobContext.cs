using Microsoft.EntityFrameworkCore;
using System;

namespace ResumeJobProject.Models
{
    public class ResumeJobContext : DbContext
    {
        public ResumeJobContext(DbContextOptions<ResumeJobContext> options) : base(options) { }

        public DbSet<User> User => Set<User>();
        public DbSet<StudentProfile> StudentProfile => Set<StudentProfile>();
        public DbSet<HRProfile> HRProfile => Set<HRProfile>();
        public DbSet<Job> Job => Set<Job>();
        public DbSet<Resume> Resume => Set<Resume>();
        public DbSet<ResumeAnalysis> ResumeAnalysis => Set<ResumeAnalysis>();
        public DbSet<JobApplication> JobApplication => Set<JobApplication>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.EmailAddress)
                .IsUnique();
        }

    }
}
