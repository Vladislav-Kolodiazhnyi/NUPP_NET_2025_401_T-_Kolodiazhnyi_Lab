using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using RpgWorld.Infrastructure.Data;

namespace RpgWorld.Infrastructure
{
    public class RpgWorldContextFactory : IDesignTimeDbContextFactory<RpgWorldContext>
    {
        public RpgWorldContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<RpgWorldContext>();
            optionsBuilder.UseSqlite("Data Source=RpgWorld.db");

            return new RpgWorldContext(optionsBuilder.Options);
        }
    }
}
