using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShiftSync.Data;
using ShiftSync.Models;

namespace ShiftSync.Controllers { 
    [ApiController]
    [Route("api/[controller]")]
    
    public class SkillsController : ControllerBase { 
        private readonly AppDbContext _context;
        public SkillsController(AppDbContext context) {
            _context = context; 
        }

        public class CreateSkillDTO {
            public string Name { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> CreateSkill ([FromBody] CreateSkillDTO request) {
            var skill = new Skill { 
                Name = request.Name
            }; 
            _context.Skills.Add(skill); 
            await _context.SaveChangesAsync(); 
            return StatusCode (201, new { message = "Skill created successfully", skillId = skill.Id }); 
    } 

        [HttpGet]
        public async Task<IActionResult> GetSkills() {
            var skills = await _context.Skills.Select(s => new{
                s.Id,
                s.Name
            }).ToListAsync(); 
            return Ok(skills);
        } 


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSkill(int id) {
            var skill = await _context.Skills.FindAsync(id);
            if (skill == null) {
                return NotFound(new { message = "Skill not found" });
            }
            _context.Skills.Remove(skill);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Skill deleted successfully" });
        }
    }    
}
