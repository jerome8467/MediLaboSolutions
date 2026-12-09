using Microsoft.EntityFrameworkCore;
using Patients.Database.Entity;
using Patients.Database.Seed;

namespace Patients.Database.Context
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            PatientsSeedData.CreateSeedPatients(modelBuilder);
        }

    }
}
