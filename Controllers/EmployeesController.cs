using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShiftSync.Data;
using ShiftSync.Models;


namespace ShiftSync.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    
    public class EmployeesController : ControllerBase { 
        private readonly AppDbContext _context;
        public EmployeesController(AppDbContext context) {
            _context = context; 
        } 
        
        public class CreateEmployeeDTO {
            public string Name { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee ([FromBody] CreateEmployeeDTO request) {
            var employee = new Employee { 
                Name = request.Name
            }; 
            _context.Employees.Add(employee); 
            await _context.SaveChangesAsync(); 
            return StatusCode (201, new { message = "Employee created successfully", employeeId = employee.Id }); 
        } 
        [HttpPost("{employeeId}/skills/{skillId}")]
        public async Task<IActionResult> AssignSkill (int employeeId, int skillId) {
            var employee = await _context.Employees.Include(e => e.Skills).FirstOrDefaultAsync(e => e.Id == employeeId);
            if (employee == null) {
                return NotFound(new { message = "Employee not found" });
            }

            var skill = await _context.Skills.FindAsync(skillId);
            if (skill == null) {
                return NotFound(new { message = "Skill not found" });
            }   

            if (employee.Skills.Any(s => s.Id == skillId))
            { 
                return BadRequest(new { message = "Employee already has this skill" });
            }

            employee.Skills.Add(skill);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Skill assigned to employee successfully" });
        } 

        [HttpGet]
        public async Task<IActionResult> GetEmployees() {
            var employees = await _context.Employees.Where(e=> e.IsActive).Include(e => e.Skills).Select(e => new {
                e.Id, 
                e.Name,
                Skills = e.Skills.Select(s => s.Name).ToList()
            }).ToListAsync(); 
            return Ok(employees);

        } 
        [HttpDelete("{Id}")]
        public async Task <IActionResult> DeleteEmployee (int Id){
            var employee = await _context.Employees.FindAsync(Id); 
            if (employee == null) {
                return NotFound(new { message = "Employee not found" });
            } 
            if (!employee.IsActive){ // Check if employee is already inactive
                return BadRequest(new { message = "Employee is already inactive" }); // Return error if employee is already inactive
            } 
            employee.IsActive = false; // Set IsActive to false instead of deleting the record

            var futureShifts = await _context.Shifts.Where(s => s.AssignedEmployeeId == Id && s.StartTime > DateTime.Now).ToListAsync(); // Find future shifts assigned to the employee

            foreach (var shift in futureShifts){
                shift.AssignedEmployeeId = null; // Unassign the employee from future shifts
            } 
            await _context.SaveChangesAsync(); 
            return Ok(new { message = "Employee marked as inactive and unassigned from future shifts successfully" });
        }


        
    }
}


