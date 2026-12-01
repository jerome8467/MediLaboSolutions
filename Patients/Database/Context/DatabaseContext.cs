using Microsoft.EntityFrameworkCore;
using Patients.Database.Entity;

namespace Patients.Database.Context
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
             base.OnModelCreating(modelBuilder);
        }

        public DbSet<Patient> Patients { get; set; }

    }
}
