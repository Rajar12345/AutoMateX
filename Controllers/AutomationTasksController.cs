using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutomationAPI.Data;
using AutomationAPI.Models;
using AutomationAPI.Services;

namespace AutomationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutomationTasksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMLService _mlService;
        private readonly IExcelService _excelService;

        public AutomationTasksController(ApplicationDbContext context, IMLService mlService, IExcelService excelService)
        {
            _context = context;
            _mlService = mlService;
            _excelService = excelService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AutomationTask>>> GetTasks()
        {
            return await _context.AutomationTasks.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AutomationTask>> GetTask(int id)
        {
            var task = await _context.AutomationTasks.FindAsync(id);
            if (task == null) return NotFound();
            return task;
        }

        [HttpPost]
        public async Task<ActionResult<AutomationTask>> CreateTask(AutomationTask task)
        {
            task.ConfidenceScore = await _mlService.PredictAutomationPotentialAsync(task.TaskName + " " + task.InputData);
            task.IsAutomated = task.ConfidenceScore > 0.7;
            
            _context.AutomationTasks.Add(task);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, AutomationTask task)
        {
            if (id != task.Id) return BadRequest();
            _context.Entry(task).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.AutomationTasks.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.AutomationTasks.FindAsync(id);
            if (task == null) return NotFound();

            _context.AutomationTasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("import-excel")]
        public async Task<ActionResult> ImportFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            var allowedExtensions = new[] { ".xlsx", ".xls" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(extension))
                return BadRequest("Invalid file format. Only .xlsx and .xls files are allowed.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsFolder);
            
            var filePath = Path.Combine(uploadsFolder, file.FileName);
            
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var data = await _excelService.ReadExcelFileAsync(filePath);
            
            return Ok(new 
            { 
                success = true,
                recordsImported = data.Count, 
                fileName = file.FileName,
                data = data.Take(10)
            });
        }

        [HttpPost("export-excel")]
        public async Task<IActionResult> ExportToExcel()
        {
            var tasks = await _context.AutomationTasks.ToListAsync();
            
            var data = tasks.Select(t => new Dictionary<string, object>
            {
                ["ID"] = t.Id,
                ["Task Name"] = t.TaskName,
                ["Task Type"] = t.TaskType,
                ["Is Automated"] = t.IsAutomated,
                ["Confidence Score"] = t.ConfidenceScore,
                ["Input Data"] = t.InputData ?? "",
                ["Output Data"] = t.OutputData ?? ""
            }).ToList();

            var exportFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(exportFolder);
            
            var fileName = $"AutomationTasks_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var filePath = Path.Combine(exportFolder, fileName);

            await _excelService.WriteExcelFileAsync(filePath, data);

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("automated")]
        public async Task<ActionResult<IEnumerable<AutomationTask>>> GetAutomatedTasks()
        {
            var tasks = await _context.AutomationTasks
                .Where(t => t.IsAutomated)
                .OrderByDescending(t => t.ConfidenceScore)
                .ToListAsync();
            
            return Ok(tasks);
        }
    }
}
