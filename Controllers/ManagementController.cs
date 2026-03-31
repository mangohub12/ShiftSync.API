using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShiftSync.Data;
using ShiftSync.Models;

namespace ShiftSync.Controllers 
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class ManagementController : ControllerBase 
    {
        private readonly AppDbContext _context;
        public ManagementController(AppDbContext context) {
            _context = context; 
        }

        public class CreateShiftDTO {
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public int RequiredSkillId { get; set; }
        }

        [HttpPost("shifts")]
        public async Task<IActionResult> CreateShift ([FromBody] CreateShiftDTO request) { 
            var skillExists = await _context.Skills.AnyAsync(s => s.Id == request.RequiredSkillId); 
            if (!skillExists) { 
                return BadRequest(new { message = "One or more required skills do not exist" });
            }

            if (request.StartTime >= request.EndTime) {
                return BadRequest(new { message = "Start time must be before end time" });
            } 

            var shift = new Shift { 
                StartTime = request.StartTime, 
                EndTime = request.EndTime, 
                RequiredSkillId = request.RequiredSkillId,
                AssignedEmployeeId = null // Shift is unassigned when created
            };  
            
            _context.Shifts.Add(shift);
            await _context.SaveChangesAsync();
            return StatusCode(201, new { message = "Shift created successfully", shiftId = shift.Id });
        
        } 

        [HttpGet("shifts")] 
        public async Task<IActionResult> GetShifts() { 
            var shifts = await _context.Shifts
                .Select(s => new { 
                    s.Id, 
                    s.StartTime, 
                    s.EndTime, 
                    s.RequiredSkillId,
                    s.AssignedEmployeeId
                })
                .ToListAsync(); 
            return Ok(shifts);
    }
} 
}