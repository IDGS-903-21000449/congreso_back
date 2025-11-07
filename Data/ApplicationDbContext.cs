using Microsoft.EntityFrameworkCore;
using CongresoTicsBackend.Models;

namespace CongresoTicsBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Participante> Participantes { get; set; }
    }
}
