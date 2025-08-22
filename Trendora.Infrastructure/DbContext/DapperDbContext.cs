using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trendora.Infrastructure.DbContext
{
    public class DapperDbContext
    {
        private readonly IConfiguration _configuration;
        private readonly IDbConnection _connection;
        public DapperDbContext(IConfiguration configureOptions)
        {
                _configuration = configureOptions;
            string? connectionString =
                _configuration.GetConnectionString("PostgresConnection");

            //create a new NpgsqlConnection with the retrieved connection string
            _connection  = new NpgsqlConnection(connectionString);

        }

        public IDbConnection DbConnection => _connection;
    }
}
