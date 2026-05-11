using AppointmentAgentAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AppointmentAgentAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
public DbSet<BusinessFAQ> BusinessFAQs { get; set; }
        public DbSet<Business> Businesses { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
}