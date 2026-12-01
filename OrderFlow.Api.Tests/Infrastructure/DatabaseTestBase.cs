using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Data;

namespace OrderFlow.Api.Tests.Infrastructure
{
    public abstract class DatabaseTestBase : IDisposable
    {
        private readonly DbContextOptions<OrderFlowDbContext> _options;

        protected DatabaseTestBase()
        {
            var dbName = $"OrderFlowTestDb_{Guid.NewGuid():N}";
            var baseConnection = Environment.GetEnvironmentVariable("ORDERFLOW_TEST_CONNECTION") ?? @"Server=(localdb)\MSSQLLocalDB;Trusted_Connection=True";
            var connectionString = new SqlConnectionStringBuilder(baseConnection)
            {
                InitialCatalog = dbName
            }.ConnectionString;

            _options = new DbContextOptionsBuilder<OrderFlowDbContext>().UseSqlServer(connectionString).Options;

            using var context = CreateContext();
            context.Database.Migrate();
        }

        protected OrderFlowDbContext CreateContext() => new(_options);

        public void Dispose()
        {
            using var context = CreateContext();
            context.Database.EnsureDeleted();
        }
    }
}
