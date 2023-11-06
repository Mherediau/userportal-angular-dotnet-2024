using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserPortal.Core.Entities;
using UserPortal.Core.DTOs;
using UserPortal.Infrastructure.Data;
using UserPortal.Infrastructure.Services;

namespace UserPortal.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class LeavesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILeaveService _leaveService;
    private readonly ILogger<LeavesController> _logger;

    public LeavesController(
        ApplicationDbContext context,
        ILeaveService leaveService,
        ILogger<LeavesController> logger)
    {
        _context = context;
        _leaveService = leaveService;
        _logger = logger;
    }

    /// <summary>
    /// Get all leave requests for the current user
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetLeaveRequests(
        [FromQuery] string? status = null,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 50)
    {
        // In production, get user ID from JWT claims
        var userId = Guid.Parse(User.Identity?.Name ?? Guid.NewGuid().ToString());

        var query = _context.LeaveRequests
            .Where(lr => lr.UserId == userId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(lr => lr.Status == status);
        }

        var leaveRequests = await query
            .OrderByDescending(lr => lr.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Select(lr => new LeaveRequestDto
            {
                Id = lr.Id,
                LeaveType = lr.LeaveType,
                StartDate = lr.StartDate,
                EndDate = lr.EndDate,
                Reason = lr.Reason,
                Status = lr.Status,
                ApproverComments = lr.ApproverComments,
                CreatedAt = lr.CreatedAt,
                ProcessedAt = lr.ProcessedAt
            })
            .ToListAsync();

        return Ok(leaveRequests);
    }

    /// <summary>
    /// Get a specific leave request by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<LeaveRequestDto>> GetLeaveRequest(Guid id)
    {
        var userId = Guid.Parse(User.Identity?.Name ?? Guid.NewGuid().ToString());

        var leaveRequest = await _context.LeaveRequests
            .Where(lr => lr.Id == id && lr.UserId == userId)
            .Select(lr => new LeaveRequestDto
            {
                Id = lr.Id,
                LeaveType = lr.LeaveType,
                StartDate = lr.StartDate,
                EndDate = lr.EndDate,
                Reason = lr.Reason,
                Status = lr.Status,
                ApproverComments = lr.ApproverComments,
                CreatedAt = lr.CreatedAt,
                ProcessedAt = lr.ProcessedAt
            })
            .FirstOrDefaultAsync();

        if (leaveRequest == null)
        {
            return NotFound(new { message = $"Leave request with ID {id} not found" });
        }

        return Ok(leaveRequest);
    }

    /// <summary>
    /// Create a new leave request
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<LeaveRequestDto>> CreateLeaveRequest(
        [FromBody] CreateLeaveRequestDto createDto)
    {
        var userId = Guid.Parse(User.Identity?.Name ?? Guid.NewGuid().ToString());

        // Validate leave balance
        var hasBalance = await _leaveService.ValidateLeaveBalance(
            userId,
            createDto.LeaveType,
            createDto.StartDate,
            createDto.EndDate);

        if (!hasBalance)
        {
            return BadRequest(new { message = "Insufficient leave balance" });
        }

        var leaveRequest = new LeaveRequest
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            LeaveType = createDto.LeaveType,
            StartDate = createDto.StartDate,
            EndDate = createDto.EndDate,
            Reason = createDto.Reason,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        _context.LeaveRequests.Add(leaveRequest);
        await _context.SaveChangesAsync();

        // Trigger workflow
        await _leaveService.InitiateApprovalWorkflow(leaveRequest.Id);

        _logger.LogInformation(
            "Leave request {LeaveRequestId} created by user {UserId}",
            leaveRequest.Id,
            userId);

        var result = new LeaveRequestDto
        {
            Id = leaveRequest.Id,
            LeaveType = leaveRequest.LeaveType,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Reason = leaveRequest.Reason,
            Status = leaveRequest.Status,
            CreatedAt = leaveRequest.CreatedAt
        };

        return CreatedAtAction(
            nameof(GetLeaveRequest),
            new { id = result.Id },
            result);
    }

    /// <summary>
    /// Update a pending leave request
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<LeaveRequestDto>> UpdateLeaveRequest(
        Guid id,
        [FromBody] UpdateLeaveRequestDto updateDto)
    {
        var userId = Guid.Parse(User.Identity?.Name ?? Guid.NewGuid().ToString());

        var leaveRequest = await _context.LeaveRequests
            .FirstOrDefaultAsync(lr => lr.Id == id && lr.UserId == userId);

        if (leaveRequest == null)
        {
            return NotFound(new { message = $"Leave request with ID {id} not found" });
        }

        if (leaveRequest.Status != "Pending")
        {
            return BadRequest(new { message = "Only pending leave requests can be updated" });
        }

        leaveRequest.LeaveType = updateDto.LeaveType;
        leaveRequest.StartDate = updateDto.StartDate;
        leaveRequest.EndDate = updateDto.EndDate;
        leaveRequest.Reason = updateDto.Reason;

        await _context.SaveChangesAsync();

        var result = new LeaveRequestDto
        {
            Id = leaveRequest.Id,
            LeaveType = leaveRequest.LeaveType,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Reason = leaveRequest.Reason,
            Status = leaveRequest.Status,
            CreatedAt = leaveRequest.CreatedAt
        };

        return Ok(result);
    }

    /// <summary>
    /// Cancel a leave request
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelLeaveRequest(Guid id)
    {
        var userId = Guid.Parse(User.Identity?.Name ?? Guid.NewGuid().ToString());

        var leaveRequest = await _context.LeaveRequests
            .FirstOrDefaultAsync(lr => lr.Id == id && lr.UserId == userId);

        if (leaveRequest == null)
        {
            return NotFound(new { message = $"Leave request with ID {id} not found" });
        }

        if (leaveRequest.Status != "Pending")
        {
            return BadRequest(new { message = "Only pending leave requests can be cancelled" });
        }

        leaveRequest.Status = "Cancelled";
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Leave request {LeaveRequestId} cancelled by user {UserId}",
            id,
            userId);

        return NoContent();
    }

    /// <summary>
    /// Get leave balance for the current user
    /// </summary>
    [HttpGet("balance")]
    public async Task<ActionResult<LeaveBalanceDto>> GetLeaveBalance()
    {
        var userId = Guid.Parse(User.Identity?.Name ?? Guid.NewGuid().ToString());

        var balance = await _leaveService.GetLeaveBalance(userId);

        return Ok(balance);
    }

    /// <summary>
    /// Get team leave calendar
    /// </summary>
    [HttpGet("calendar")]
    public async Task<ActionResult<IEnumerable<object>>> GetTeamLeaveCalendar(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var start = startDate ?? DateTime.UtcNow.Date;
        var end = endDate ?? start.AddMonths(3);

        var calendar = await _context.LeaveRequests
            .Where(lr => lr.Status == "Approved" &&
                        lr.StartDate <= end &&
                        lr.EndDate >= start)
            .Include(lr => lr.User)
            .Select(lr => new
            {
                lr.Id,
                EmployeeName = lr.User.FirstName + " " + lr.User.LastName,
                lr.LeaveType,
                lr.StartDate,
                lr.EndDate
            })
            .ToListAsync();

        return Ok(calendar);
    }
}
