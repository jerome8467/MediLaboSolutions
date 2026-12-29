using Historic.Database.Entity;
using Microsoft.EntityFrameworkCore;

namespace Historic.Database.Context
{

    /// <summary>
    /// Database context of Historic: the Notes collection of MongoDB, used through Entity Framework Core.
    /// </summary>
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Note> Notes { get; set; }
    }
}
