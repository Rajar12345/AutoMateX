using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutomationAPI.Data;
using AutomationAPI.Models;

namespace AutomationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModulesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ModulesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApplicationModule>>> GetModules()
        {
            return await _context.ApplicationModules.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApplicationModule>> GetModule(int id)
        {
            var module = await _context.ApplicationModules.FindAsync(id);
            if (module == null) return NotFound();
            return module;
        }

        [HttpPost]
        public async Task<ActionResult<ApplicationModule>> CreateModule(ApplicationModule module)
        {
            _context.ApplicationModules.Add(module);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetModule), new { id = module.Id }, module);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateModule(int id, ApplicationModule module)
        {
            if (id != module.Id) return BadRequest();
            _context.Entry(module).State = EntityState.Modified;
            
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.ApplicationModules.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteModule(int id)
        {
            var module = await _context.ApplicationModules.FindAsync(id);
            if (module == null) return NotFound();

            _context.ApplicationModules.Remove(module);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("dataflow/{id}")]
        public async Task<ActionResult> GetDataFlow(int id)
        {
            var module = await _context.ApplicationModules.FindAsync(id);
            if (module == null) return NotFound();
            
            return Ok(new 
            { 
                moduleId = module.Id,
                moduleName = module.ModuleName,
                input = module.DataFlowInput, 
                output = module.DataFlowOutput,
                configuration = module.Configuration
            });
        }
    }
}
