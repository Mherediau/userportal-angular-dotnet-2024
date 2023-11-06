using System.ComponentModel.DataAnnotations;

namespace UserPortal.Core.Entities;

public class User
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string EmployeeId { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public string? ProfilePhotoUrl { get; set; }

    public Guid DepartmentId { get; set; }
    public Department? Department { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    // Navigation properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}

public class Department
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Guid? ParentDepartmentId { get; set; }
    public Department? ParentDepartment { get; set; }

    public Guid? ManagerId { get; set; }
    public User? Manager { get; set; }

    public ICollection<User> Employees { get; set; } = new List<User>();
}

public class UserRole
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string RoleName { get; set; } = string.Empty;

    public DateTime AssignedAt { get; set; }
}

public class LeaveRequest
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string LeaveType { get; set; } = string.Empty; // Annual, Sick, Personal

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [Required]
    public string Reason { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

    public Guid? ApprovedBy { get; set; }
    public User? Approver { get; set; }

    public string? ApproverComments { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
}

public class Document
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string BlobUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty; // HR, Finance, IT, etc.

    public long FileSizeBytes { get; set; }

    [MaxLength(50)]
    public string MimeType { get; set; } = string.Empty;

    public Guid UploadedBy { get; set; }
    public User Uploader { get; set; } = null!;

    public DateTime UploadedAt { get; set; }

    public int Version { get; set; } = 1;

    public bool IsDeleted { get; set; }
}

public class WorkflowInstance
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string WorkflowType { get; set; } = string.Empty; // LeaveApproval, ExpenseApproval

    public Guid InitiatedBy { get; set; }
    public User Initiator { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "InProgress"; // InProgress, Approved, Rejected, Cancelled

    public string? CurrentStageData { get; set; } // JSON

    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public ICollection<WorkflowApprovalStep> ApprovalSteps { get; set; } = new List<WorkflowApprovalStep>();
}

public class WorkflowApprovalStep
{
    public Guid Id { get; set; }

    public Guid WorkflowInstanceId { get; set; }
    public WorkflowInstance WorkflowInstance { get; set; } = null!;

    public int StepNumber { get; set; }

    public Guid ApproverId { get; set; }
    public User Approver { get; set; } = null!;

    [MaxLength(50)]
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

    public string? Comments { get; set; }

    public DateTime? ProcessedAt { get; set; }
}
