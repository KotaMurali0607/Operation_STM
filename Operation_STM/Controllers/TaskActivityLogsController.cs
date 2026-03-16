using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Operation_STM.Models;

namespace Operation_STM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskActivityLogsController : ControllerBase
    {
        private readonly SmartTaskManagerDbContext _context;

        public TaskActivityLogsController(SmartTaskManagerDbContext context)
        {
            _context = context;
        }

        // GET: api/TaskActivityLogs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskActivityLog>>> GetTaskActivityLogs()
        {
            return await _context.TaskActivityLogs.ToListAsync();
        }

        // GET: api/TaskActivityLogs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskActivityLog>> GetTaskActivityLog(int id)
        {
            var taskActivityLog = await _context.TaskActivityLogs.FindAsync(id);

            if (taskActivityLog == null)
            {
                return NotFound();
            }

            return taskActivityLog;
        }

        // PUT: api/TaskActivityLogs/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTaskActivityLog(int id, TaskActivityLog taskActivityLog)
        {
            if (id != taskActivityLog.LogId)
            {
                return BadRequest();
            }

            _context.Entry(taskActivityLog).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaskActivityLogExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/TaskActivityLogs
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TaskActivityLog>> PostTaskActivityLog(TaskActivityLog taskActivityLog)
        {
            _context.TaskActivityLogs.Add(taskActivityLog);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTaskActivityLog", new { id = taskActivityLog.LogId }, taskActivityLog);
        }

        // DELETE: api/TaskActivityLogs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTaskActivityLog(int id)
        {
            var taskActivityLog = await _context.TaskActivityLogs.FindAsync(id);
            if (taskActivityLog == null)
            {
                return NotFound();
            }

            _context.TaskActivityLogs.Remove(taskActivityLog);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TaskActivityLogExists(int id)
        {
            return _context.TaskActivityLogs.Any(e => e.LogId == id);
        }
    }
}
