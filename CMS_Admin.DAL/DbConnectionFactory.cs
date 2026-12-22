using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

using CMS_Admin.MultiTenancy.Context;

namespace CMS_Admin.DAL
{
    public interface IDbConnectionFactory
    {
        SqlConnection CreateConnection();
    }

    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _defaultConnectionString;
        private readonly ITenantContextAccessor _tenantAccessor;

        public DbConnectionFactory(IConfiguration configuration, ITenantContextAccessor tenantAccessor)
        {
            _tenantAccessor = tenantAccessor;
            _defaultConnectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' not found in configuration.");
        }

        public SqlConnection CreateConnection()
        {
            var tenant = _tenantAccessor.CurrentTenant;
            var connStr = tenant != null && !string.IsNullOrEmpty(tenant.ConnectionString)
                ? tenant.ConnectionString
                : _defaultConnectionString;

            return new SqlConnection(connStr);    
        }
    }
}

