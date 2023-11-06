using UserPortal.Core.DTOs;

namespace UserPortal.Core.Interfaces;

public interface ILeaveService
{
    Task<LeaveBalanceDto> GetLeaveBalance(Guid userId);
    Task<bool> ValidateLeaveBalance(Guid userId, string leaveType, DateTime startDate, DateTime endDate);
    Task InitiateApprovalWorkflow(Guid leaveRequestId);
}
