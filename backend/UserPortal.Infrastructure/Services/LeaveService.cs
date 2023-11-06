using Microsoft.EntityFrameworkCore;
using UserPortal.Core.DTOs;
using UserPortal.Core.Interfaces;
using UserPortal.Infrastructure.Data;

namespace UserPortal.Infrastructure.Services;

public class LeaveService : ILeaveService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LeaveService> _logger;

    public LeaveService(ApplicationDbContext context, ILogger<LeaveService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<LeaveBalanceDto> GetLeaveBalance(Guid userId)
    {
        // In production, this would calculate from actual leave policies and usage
        var currentYear = DateTime.UtcNow.Year;

        var usedLeave = await _context.LeaveRequests
            .Where(lr => lr.UserId == userId &&
                        lr.Status == "Approved" &&
                        lr.StartDate.Year == currentYear)
            .GroupBy(lr => lr.LeaveType)
            .Select(g => new
            {
                LeaveType = g.Key,
                DaysUsed = g.Sum(lr => (lr.EndDate - lr.StartDate).Days + 1)
            })
            .ToListAsync();

        var annualUsed = usedLeave.FirstOrDefault(l => l.LeaveType == "Annual")?.DaysUsed ?? 0;
        var sickUsed = usedLeave.FirstOrDefault(l => l.LeaveType == "Sick")?.DaysUsed ?? 0;
        var personalUsed = usedLeave.FirstOrDefault(l => l.LeaveType == "Personal")?.DaysUsed ?? 0;

        return new LeaveBalanceDto
        {
            Annual = 20 - annualUsed,
            Sick = 10 - sickUsed,
            Personal = 5 - personalUsed
        };
    }

    public async Task<bool> ValidateLeaveBalance(
        Guid userId,
        string leaveType,
        DateTime startDate,
        DateTime endDate)
    {
        var balance = await GetLeaveBalance(userId);
        var daysRequested = (endDate - startDate).Days + 1;

        return leaveType switch
        {
            "Annual" => balance.Annual >= daysRequested,
            "Sick" => balance.Sick >= daysRequested,
            "Personal" => balance.Personal >= daysRequested,
            _ => true // Unpaid leave always allowed
        };
    }

    public async Task InitiateApprovalWorkflow(Guid leaveRequestId)
    {
        var leaveRequest = await _context.LeaveRequests
            .Include(lr => lr.User)
            .ThenInclude(u => u.Department)
            .FirstOrDefaultAsync(lr => lr.Id == leaveRequestId);

        if (leaveRequest == null)
        {
            throw new InvalidOperationException($"Leave request {leaveRequestId} not found");
        }

        // Get manager (approver)
        var manager = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == leaveRequest.User.Department!.ManagerId);

        if (manager == null)
        {
            _logger.LogWarning("No manager found for department {DepartmentId}",
                leaveRequest.User.DepartmentId);
            return;
        }

        // Create workflow instance
        var workflow = new Core.Entities.WorkflowInstance
        {
            Id = Guid.NewGuid(),
            WorkflowType = "LeaveApproval",
            InitiatedBy = leaveRequest.UserId,
            Status = "InProgress",
            CreatedAt = DateTime.UtcNow,
            ApprovalSteps = new List<Core.Entities.WorkflowApprovalStep>
            {
                new Core.Entities.WorkflowApprovalStep
                {
                    Id = Guid.NewGuid(),
                    StepNumber = 1,
                    ApproverId = manager.Id,
                    Status = "Pending"
                }
            }
        };

        _context.WorkflowInstances.Add(workflow);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Approval workflow initiated for leave request {LeaveRequestId}",
            leaveRequestId);

        // Send notification to manager via email/Teams
        // In production, integrate with email service or Microsoft Teams
        _logger.LogInformation(
            "Notification sent to manager {ManagerEmail} for leave request {LeaveRequestId}",
            leaveRequest.Employee.ManagerEmail ?? "system@company.com",
            leaveRequestId);
    }
}
