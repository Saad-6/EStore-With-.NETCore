using EStore.Interfaces;
using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using System.Data.SqlClient;

namespace EStore.Services
{
    public class MigrationExtension
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogRepository _log;
        public MigrationExtension(IServiceProvider serviceProvider, ILogRepository log)
        {
            _serviceProvider = serviceProvider;
            _log = log;
        }

        public IMigrationRunner ConfigureMigrations(string connectionString)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var builder = scope.ServiceProvider.GetRequiredService<IMigrationRunnerBuilder>();
                builder.WithGlobalConnectionString(connectionString);
                builder.ScanIn(AppDomain.CurrentDomain.GetAssemblies()).For.Migrations();

                return scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
            }
        }

        public void EnsureDatabaseExists(string connectionString)
        {
            var builder = new NpgsqlConnectionStringBuilder(connectionString);
            var databaseName = builder.Database;

            // Connect to postgres system DB
            builder.Database = "postgres";

            using var connection = new NpgsqlConnection(builder.ConnectionString);
            connection.Open();

            using var command = new NpgsqlCommand(
                @"SELECT 1 FROM pg_database WHERE datname = @dbname", connection);

            command.Parameters.AddWithValue("dbname", databaseName);

            var exists = command.ExecuteScalar();

            if (exists == null)
            {
                using var createCmd = new NpgsqlCommand(
                    $"CREATE DATABASE \"{databaseName}\"", connection);
                createCmd.ExecuteNonQuery();
            }
        }

        //public void EnsureDatabaseExists(string connectionString)
        //{
        //// Parse connection string to get DB name and connection to master
        //var builder = new SqlConnectionStringBuilder(connectionString);
        //var databaseName = builder.InitialCatalog;

        //// Connect to master DB to create DB if missing
        //builder.InitialCatalog = "master";

        //using var connection = new SqlConnection(builder.ConnectionString);
        //connection.Open();

        //var cmdText = $@"
        //    IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'{databaseName}')
        //    BEGIN
        //        CREATE DATABASE [{databaseName}];
        //    END";

        //using var command = new SqlCommand(cmdText, connection);
        //command.ExecuteNonQuery();
        //}
        public void RunMigrations()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
                try
                {
                    // Run migrations up (to the latest)
                    runner.MigrateUp();
                }
                catch (Exception ex)
                {
                    var logger = scope.ServiceProvider.GetRequiredService<ILogger<MigrationExtension>>();
                    _log.LogAsync(ex.Message).GetAwaiter().GetResult();
                    logger.LogError(ex, "An error occurred while running migrations.");
                }
            }
        }
    }
}
