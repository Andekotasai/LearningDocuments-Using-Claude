using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerse.Infrastructure.DbContext
{
    public class DapperDbContext
    {
        private readonly IConfiguration config;
        private readonly string? Con;


        public DapperDbContext(IConfiguration config)
        {
            this.config = config;
            this.Con=this.config.GetConnectionString("SqlServer");
        }
        public string? getConnectionString => this.Con;
    }
}
