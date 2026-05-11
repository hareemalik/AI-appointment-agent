using AppointmentAgentAPI.Data;
using AppointmentAgentAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentAgentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessFAQsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BusinessFAQsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetFAQs()
        {
            return Ok(await _context.BusinessFAQs.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateFAQ(BusinessFAQ faq)
        {
            _context.BusinessFAQs.Add(faq);
            await _context.SaveChangesAsync();

            return Ok(faq);
        }
    }
}