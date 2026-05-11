using AppointmentAgentAPI.Data;
using AppointmentAgentAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentAgentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BusinessesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetBusinesses()
        {
            return Ok(await _context.Businesses.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateBusiness(Business business)
        {
            _context.Businesses.Add(business);
            await _context.SaveChangesAsync();

            return Ok(business);
        }
    }
}