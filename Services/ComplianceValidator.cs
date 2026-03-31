using Microsoft.EntityFrameworkCore;
using ShiftSync.Data;
using ShiftSync.Models;

namespace ShiftSync.Services

{
    public class ComplianceValidator {
        private readonly AppDbContext _context;
        public ComplianceValidator(AppDbContext context) {
            _context = context;
        }
    
        public async Task<bool> HasTimeOverlap(int employeeId , DateTime newStart, DateTime newEnd) {
            return await _context.Shifts.AnyAsync(s => s.AssignedEmployeeId == employeeId && s.StartTime < newEnd && s.EndTime > newStart
            );
        }

        public async Task<bool> HasRequiredSkill(int employeeId, int requiredskillId){
            var employee = await _context.Employees.Include(e => e.Skills).FirstOrDefaultAsync(e => e.Id == employeeId); 
            if (employee == null) return false; // Employee not found
            return employee.Skills.Any(s => s.Id == requiredskillId); // Check if employee has the required skill
        }

        public async Task<bool> IsUnderHourLimit(int employeeId, DateTime newStart, DateTime newEnd) {
            int diff = (7 + (newStart.DayOfWeek - DayOfWeek.Monday)) % 7; // Calculate the difference in days to get to Monday
            DateTime StartOfWeek = newStart.Date.AddDays(-1 *diff); // Get the start of the week (Monday)
            DateTime EndOfWeek = StartOfWeek.AddDays(7); // Get the end of the week (Sunday)

            var WeeklyShifts = await _context.Shifts.Where(s => s.AssignedEmployeeId == employeeId && s.StartTime >= StartOfWeek && s.EndTime <= EndOfWeek).ToListAsync(); // Get all shifts for the employee in the current week

            double ExistingHours = WeeklyShifts.Sum(s => (s.EndTime - s.StartTime).TotalHours); // Calculate total hours from existing shifts

            double NewShiftHours = (newEnd - newStart).TotalHours; // Calculate hours for the new shift
            return (ExistingHours + NewShiftHours) <= 40; // Check if total hours exceed 40

        }

    }
}

