using log4net;
using MetroTicket.Controllers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MetroTicket.Data
{
    public class DbConnectionFactory
    {
        private readonly string _connectionString;
        private static int _connectionCount = 0;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(StationsController));

        public DbConnectionFactory(IConfiguration configuration)
        {
            int currentCount=Interlocked.Increment(ref _connectionCount);
            string instanceId = Guid.NewGuid().ToString()[..8];
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
            _logger.Info($"[DbConnectionFactory] Instance Total: {currentCount} | ID: {instanceId}");
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}