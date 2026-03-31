using ShiftSync.Data;


namespace ShiftSync.Services {
    public class ShiftManager {
        private readonly AppDbContext _context; 
        private readonly ComplianceValidator _complianceValidator; // Add reference to ComplianceValidator
        public ShiftManager(AppDbContext context, ComplianceValidator complianceValidator) {
            _context = context;
            _complianceValidator = complianceValidator; // Initialize the ComplianceValidator
        } 

        public async Task<string> ClaimShiftAsync(int shiftid, int employeeid) {
            var shift = await _context.Shifts.FindAsync(shiftid); 
            if (shift == null) return "Shift not found";
            if (shift.IsAssigned) return "Shift already assigned";

            if (!await _complianceValidator.HasRequiredSkill(employeeid, shift.RequiredSkillId)) {
                return "Employee does not have the required skill for this shift";
            } 
            if (await _complianceValidator.HasTimeOverlap(employeeid, shift.StartTime, shift.EndTime)) { 
                return "Employee has a time overlap with another assigned shift"; 
            }
            if (!await _complianceValidator.IsUnderHourLimit(employeeid, shift.StartTime, shift.EndTime)) {
                return "Assigning this shift would exceed the employee's weekly hour limit";
            }
            shift.AssignedEmployeeId = employeeid; 
            await _context.SaveChangesAsync(); 
            return "Shift successfully claimed";
        









        }
    
    }
}
