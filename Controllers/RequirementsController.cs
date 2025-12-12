using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutomationAPI.Data;
using AutomationAPI.Models;
using AutomationAPI.Services;

namespace AutomationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequirementsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMLService _mlService;

        public RequirementsController(ApplicationDbContext context, IMLService mlService)
        {
            _context = context;
            _mlService = mlService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserRequirement>>> GetUserRequirements()
        {
            return await _context.UserRequirements.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserRequirement>> GetUserRequirement(int id)
        {
            var requirement = await _context.UserRequirements.FindAsync(id);
            if (requirement == null) return NotFound();
            return requirement;
        }

        [HttpPost]
        public async Task<ActionResult<UserRequirement>> PostUserRequirement(UserRequirement requirement)
        {
            requirement.CreatedDate = DateTime.UtcNow;
            _context.UserRequirements.Add(requirement);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUserRequirement), new { id = requirement.Id }, requirement);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutUserRequirement(int id, UserRequirement requirement)
        {
            if (id != requirement.Id) return BadRequest();
            _context.Entry(requirement).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.UserRequirements.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserRequirement(int id)
        {
            var requirement = await _context.UserRequirements.FindAsync(id);
            if (requirement == null) return NotFound();

            _context.UserRequirements.Remove(requirement);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("analyze")]
        public async Task<ActionResult> AnalyzeAutomationPotential([FromBody] string description)
        {
            var score = await _mlService.PredictAutomationPotentialAsync(description);
            return Ok(new 
            { 
                automationScore = score, 
                recommendation = score > 0.7 ? "High automation potential" : "Manual process recommended" 
            });
        }
    }
}
