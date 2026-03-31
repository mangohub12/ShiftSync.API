
namespace ShiftSync.Models {

    public class AuditLog {
        public int Id {get; set; }
        public DateTime Timestamp {get; set; } = DateTime.UtcNow;
        public string Action {get; set; }
        public string Route {get; set; }

    }
}