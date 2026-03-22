using Microsoft.EntityFrameworkCore;
using VehicleManager.Models;

namespace VehicleManager.Data
{
    public class VehicleDbContext : DbContext
    {
        public DbSet<Vehicle> Vehicles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Data Source=BITCOIN-MINER-V;Initial Catalog=VehicleDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        }
    }
}
