using DbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Models.DTO;
using Models.Models;
using Models.Authorization;
using System.Reflection.Emit;

namespace DbContext;

public class MainDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
#if DEBUG
    // remove password from connection string in debug mode
    // this is useful for debugging and logging purposes, but should not be used in production code
    public string dbConnection => System.Text.RegularExpressions.Regex.Replace(
        this.Database.GetConnectionString() ?? "", @"(pwd|password)=[^;]*;?", "",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase);
#endif

    #region C# model of database tables
    public DbSet<EmployeeDbM> Employees { get; set; }
    public DbSet<ProjectDbM> Projects { get; set; }
    public DbSet<WorkTaskDbM> WorkTasks { get; set; }
    public DbSet<EmployeeAssignmentDbM> EmployeeAssignments { get; set; }
    public DbSet<MachineAssignmentDbM> MachineAssignments { get; set; }
    public DbSet<MaterialUsageDbM> MaterialUsages { get; set; }
    public DbSet<TimeReportDbM> TimeReports { get; set; }
    public DbSet<MachineDbM> Machines { get; set; }
    public DbSet<MaterialDbM> Materials { get; set; }
    #endregion

    #region constructors
    public MainDbContext() { }
    public MainDbContext(DbContextOptions options) : base(options)
    { }
    #endregion

    //Here we can modify the migration building
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmployeeDbM>()
            .HasOne(employee => employee.User)
            .WithOne(user => user.EmployeeDbM)
            .HasForeignKey<EmployeeDbM>(employee => employee.UserId);

        modelBuilder.Entity<ProjectDbM>()
            .HasOne(project => project.User)
            .WithMany()
            .HasForeignKey(project => project.ProjectManagerId);

        modelBuilder.Entity<WorkTaskDbM>()
            .HasOne(workTask => workTask.ProjectDbM)
            .WithMany(project => project.WorkTaskDbMs)
            .HasForeignKey(workTask => workTask.ProjectId);

        modelBuilder.Entity<EmployeeAssignmentDbM>()
            .HasOne(assignment => assignment.EmployeeDbM)
            .WithMany(employee => employee.EmployeeAssignmentsDbM)
            .HasForeignKey(assignment => assignment.EmployeeId);
        modelBuilder.Entity<EmployeeAssignmentDbM>()
            .HasOne(assignment => assignment.WorkTaskDbM)
            .WithMany(workTask => workTask.EmployeeAssignmentsDbM)
            .HasForeignKey(assignment => assignment.WorkTaskId);

        modelBuilder.Entity<MachineAssignmentDbM>()
            .HasOne(assignment => assignment.MachineDbM)
            .WithMany(machine => machine.MachineAssignmentsDbM)
            .HasForeignKey(assignment => assignment.MachineId);
        modelBuilder.Entity<MachineAssignmentDbM>()
            .HasOne(assignment => assignment.WorkTaskDbM)
            .WithMany(workTask => workTask.MachineAssignmentsDbM)
            .HasForeignKey(assignment => assignment.WorkTaskId);

        modelBuilder.Entity<MaterialUsageDbM>()
            .HasOne(usage => usage.MaterialDbM)
            .WithMany(material => material.MaterialUsagesDbM)
            .HasForeignKey(usage => usage.MaterialId);
        modelBuilder.Entity<MaterialUsageDbM>()
            .HasOne(usage => usage.WorkTaskDbM)
            .WithMany(workTask => workTask.MaterialUsagesDbM)
            .HasForeignKey(usage => usage.WorkTaskId);

        modelBuilder.Entity<TimeReportDbM>()
            .HasOne(report => report.EmployeeDbM)
            .WithMany(employee => employee.TimeReportsDbM)
            .HasForeignKey(report => report.EmployeeId);
        modelBuilder.Entity<TimeReportDbM>()
            .HasOne(report => report.WorkTaskDbM)
            .WithMany(workTask => workTask.TimeReportsDbM)
            .HasForeignKey(report => report.WorkTaskId);

        base.OnModelCreating(modelBuilder);
    }

    #region DbContext for some popular databases
    public class SqlServerDbContext : MainDbContext
    {
        public SqlServerDbContext() { }
        public SqlServerDbContext(DbContextOptions options)
            : base(options) { }


        //Used only for CodeFirst Database Migration and database update commands
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(options => options.EnableRetryOnFailure());
            }

            base.OnConfiguring(optionsBuilder);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<decimal>().HaveColumnType("money");
            configurationBuilder.Properties<string>().HaveColumnType("varchar(200)");

            base.ConfigureConventions(configurationBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Add your own modelling based on done migrations
            base.OnModelCreating(modelBuilder);
        }
    }

    #endregion
}
