using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DigitalPIR.Server.Services.DatabaseFactory
{
    public class ContextFactory : IDbContextFactory<DatabaseContext>
    {
        private readonly DbContextOptions<DatabaseContext> _options;

        public ContextFactory(DbContextOptions<DatabaseContext> options)
        {
            _options = options;
        }

        public DatabaseContext CreateDbContext()
        {
            return new DatabaseContext(_options);
        }
    }
}
