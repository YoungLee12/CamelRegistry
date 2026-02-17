using CamelRegistry.Models;
using Microsoft.EntityFrameworkCore;

namespace CamelRegistry.Data
{
    public class CamelDb : DbContext
    {
        public CamelDb(DbContextOptions options) : base(options) { }

        public DbSet<Camel> Camels => Set<Camel>();
    }
}
