using Microsoft.EntityFrameworkCore;

namespace Lesson07_PostgreSql
{
    public class FilamentDb : DbContext
    {

        public FilamentDb(DbContextOptions<FilamentDb> options) : base(options)
        {

        }

        public DbSet<FilamentSpool> Spools { get; set; }
        public DbSet<PrintJob> Jobs { get; set; }
    }
}
