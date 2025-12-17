using MicrocareMVC.Models.Patients;

using Microsoft.EntityFrameworkCore;

namespace MicrocareMVC.Data
{
    public class MvcDbContext : DbContext
    {
        public MvcDbContext(DbContextOptions<MvcDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
    }
}
