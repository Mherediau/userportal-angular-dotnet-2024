using Microsoft.EntityFrameworkCore;
using UserPortal.Core.Entities;

namespace UserPortal.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<WorkflowInstance> WorkflowInstances { get; set; }
    public DbSet<WorkflowApprovalStep> WorkflowApprovalSteps { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User Configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.EmployeeId).IsUnique();

            entity.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Department Configuration
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.ParentDepartment)
                .WithMany()
                .HasForeignKey(e => e.ParentDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Manager)
                .WithMany()
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // LeaveRequest Configuration
        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.User)
                .WithMany(u => u.LeaveRequests)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Approver)
                .WithMany()
                .HasForeignKey(e => e.ApprovedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.UserId, e.Status });
            entity.HasIndex(e => e.CreatedAt);
        });

        // Document Configuration
        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Uploader)
                .WithMany(u => u.Documents)
                .HasForeignKey(e => e.UploadedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => e.UploadedAt);
        });

        // WorkflowInstance Configuration
        modelBuilder.Entity<WorkflowInstance>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Initiator)
                .WithMany()
                .HasForeignKey(e => e.InitiatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.ApprovalSteps)
                .WithOne(s => s.WorkflowInstance)
                .HasForeignKey(s => s.WorkflowInstanceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed Data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Departments
        var itDeptId = Guid.NewGuid();
        var hrDeptId = Guid.NewGuid();

        modelBuilder.Entity<Department>().HasData(
            new Department
            {
                Id = itDeptId,
                Name = "Information Technology",
                Description = "IT Department",
            },
            new Department
            {
                Id = hrDeptId,
                Name = "Human Resources",
                Description = "HR Department",
            }
        );

        // Seed Users
        var userId = Guid.NewGuid();

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = userId,
                EmployeeId = "EMP001",
                Email = "john.doe@company.com",
                FirstName = "John",
                LastName = "Doe",
                DepartmentId = itDeptId,
                CreatedAt = DateTime.UtcNow,
            }
        );

        // Seed Roles
        modelBuilder.Entity<UserRole>().HasData(
            new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                RoleName = "Employee",
                AssignedAt = DateTime.UtcNow,
            }
        );
    }
}
