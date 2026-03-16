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
    public class OrganizationHierarchiesController : ControllerBase
    {
        private readonly SmartTaskManagerDbContext _context;

        public OrganizationHierarchiesController(SmartTaskManagerDbContext context)
        {
            _context = context;
        }

        // GET: api/OrganizationHierarchies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrganizationHierarchy>>> GetOrganizationHierarchies()
        {
            return await _context.OrganizationHierarchies.ToListAsync();
        }

        // GET: api/OrganizationHierarchies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrganizationHierarchy>> GetOrganizationHierarchy(int id)
        {
            var organizationHierarchy = await _context.OrganizationHierarchies.FindAsync(id);

            if (organizationHierarchy == null)
            {
                return NotFound();
            }

            return organizationHierarchy;
        }

        // PUT: api/OrganizationHierarchies/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrganizationHierarchy(int id, OrganizationHierarchy organizationHierarchy)
        {
            if (id != organizationHierarchy.HierarchyId)
            {
                return BadRequest();
            }

            _context.Entry(organizationHierarchy).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrganizationHierarchyExists(id))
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

        // POST: api/OrganizationHierarchies
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<OrganizationHierarchy>> PostOrganizationHierarchy(OrganizationHierarchy organizationHierarchy)
        {
            _context.OrganizationHierarchies.Add(organizationHierarchy);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrganizationHierarchy", new { id = organizationHierarchy.HierarchyId }, organizationHierarchy);
        }

        // DELETE: api/OrganizationHierarchies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrganizationHierarchy(int id)
        {
            var organizationHierarchy = await _context.OrganizationHierarchies.FindAsync(id);
            if (organizationHierarchy == null)
            {
                return NotFound();
            }

            _context.OrganizationHierarchies.Remove(organizationHierarchy);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OrganizationHierarchyExists(int id)
        {
            return _context.OrganizationHierarchies.Any(e => e.HierarchyId == id);
        }
    }
}
