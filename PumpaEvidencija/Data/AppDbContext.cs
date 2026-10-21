using Microsoft.EntityFrameworkCore;
using PumpaEvidencija.Models;


namespace PumpaEvidencija.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Pumpa> Pumpe {  get; set; } = null!;
        public DbSet<Rezervoar> Rezervoari { get; set; } = null!;
        public DbSet<Prevoznik> Prevoznici { get; set; } = null!;
        public DbSet<PrijemGoriva> PrijemiGoriva { get; set; } = null!;
    }
}
