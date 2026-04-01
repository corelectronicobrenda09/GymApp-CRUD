using Microsoft.EntityFrameworkCore;
using GymApp.Models;

namespace GymApp.Database
{
    public class AppDbContext : DbContext
    {
        public DbSet<MiembroModel> Miembros { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=gym.db");
        }
    }
}