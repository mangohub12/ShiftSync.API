
namespace ShiftSync.Models 
{
    public class Employee{
        public int Id {get; set;}
        public string Name {get; set;}
        public List<Skill> Skills {get; set;}
        public bool IsActive {get; set;} = true; 


    }
}