using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CMS_Admin.MultiTenancy.Factories
{
    public interface IMasterDbConnectionFactory
    {
        SqlConnection CreateConnection();
        string GetMasterConnectionString();
    }

    public class MasterDbConnectionFactory : IMasterDbConnectionFactory
    {
        private readonly string _connectionString;

        public MasterDbConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MinDBConnectionString")
                ?? configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Neither 'MinDBConnectionString' nor 'DefaultConnection' was found in configuration.");
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public string GetMasterConnectionString()
        {
            return _connectionString;
        }
    }
}
