
namespace ShiftSync.Models 
{
    public class Shift {
        public int Id {get; set; }
        public DateTime StartTime {get; set; }
        public DateTime EndTime {get; set; }
        public int RequiredSkillId {get; set; } = 0;
        public int? AssignedEmployeeId {get; set; }
        public bool IsAssigned => AssignedEmployeeId.HasValue; // this is a method to check if the shift is assigned or not

    }
}