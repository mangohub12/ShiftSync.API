using Microsoft.AspNetCore.Mvc;
using ShiftSync.Services;
using ShiftSync.Filters; 

namespace ShiftSync.Controllers { 

    [ApiController]
    [Route("api/[controller]")]

    public class WorkerController : ControllerBase 
    {
        private readonly ShiftManager _shiftManager;
        public WorkerController(ShiftManager shiftManager) {
            _shiftManager = shiftManager;
        }
    
        public class ClaimDTO {
            public int ShiftId { get; set; }
            public int EmployeeId { get; set; }
        }

        [HttpPost("claim")] 
        [ServiceFilter(typeof(AuditLogAttributes))] // Apply the audit log filter to this endpoint
        public async Task<IActionResult> ClaimShift ([FromBody] ClaimDTO request){ 
            var result = await _shiftManager.ClaimShiftAsync(request.ShiftId, request.EmployeeId); // Call the ShiftManager to attempt to claim the shift
            if (result == "Shift successfully claimed" )
            {
            return Ok (new { message = result }); // Return a success response with the message
            } else {
                return BadRequest(new { message = result }); // Return a bad request response with the error message
            }
            
        }


    }

} 
