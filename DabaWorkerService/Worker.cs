using Microsoft.Data.SqlClient;
using System.Data;

namespace DabaWorkerService
{

    public class Worker : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<Worker> _logger;
        public Worker(ILogger<Worker> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var connectionString = _configuration.GetConnectionString("DefaultConnection");

                    using var connection = new SqlConnection(connectionString);
                    using var command = new SqlCommand("TransferDabaLatestRecord", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    await connection.OpenAsync(stoppingToken);
                    await command.ExecuteNonQueryAsync(stoppingToken);
                    Console.WriteLine("Stored procedure executed successfully.");

                    await Task.Delay(5000, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred in worker service");
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
            }
        }
    }
}
