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
    public class WorkLogsController : ControllerBase
    {
        private readonly SmartTaskManagerDbContext _context;

        public WorkLogsController(SmartTaskManagerDbContext context)
        {
            _context = context;
        }

        // GET: api/WorkLogs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkLog>>> GetWorkLogs()
        {
            return await _context.WorkLogs.ToListAsync();
        }

        // GET: api/WorkLogs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkLog>> GetWorkLog(int id)
        {
            var workLog = await _context.WorkLogs.FindAsync(id);

            if (workLog == null)
            {
                return NotFound();
            }

            return workLog;
        }

        // PUT: api/WorkLogs/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkLog(int id, WorkLog workLog)
        {
            if (id != workLog.LogId)
            {
                return BadRequest();
            }

            _context.Entry(workLog).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WorkLogExists(id))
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

        // POST: api/WorkLogs
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<WorkLog>> PostWorkLog(WorkLog workLog)
        {
            _context.WorkLogs.Add(workLog);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWorkLog", new { id = workLog.LogId }, workLog);
        }

        // DELETE: api/WorkLogs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkLog(int id)
        {
            var workLog = await _context.WorkLogs.FindAsync(id);
            if (workLog == null)
            {
                return NotFound();
            }

            _context.WorkLogs.Remove(workLog);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WorkLogExists(int id)
        {
            return _context.WorkLogs.Any(e => e.LogId == id);
        }
    }
}
