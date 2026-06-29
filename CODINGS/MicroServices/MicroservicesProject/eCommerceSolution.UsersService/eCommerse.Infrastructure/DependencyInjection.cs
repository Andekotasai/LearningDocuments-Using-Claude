using eCommerce.Core.RepositoryContract;
using eCommerse.Infrastructure.DbContext;
using eCommerse.Infrastructure.Repository;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace eCommerse.Infrastructure
{
    public static class DependencyInjection
    {
        /// <summary>
        /// This will return the infrastructure registered services 
        /// </summary>
        /// <param name="service"></param>
        /// <returns>IServiceCollection</returns>
        public static IServiceCollection AddInfrastructure(this IServiceCollection service)
        {
            //service.AddTransient<IUserRepository, UserRepositoryADO_SQLServer>();
            service.AddTransient<IUserRepository, UserRepositoryDapper_Sqlserver>();
            service.AddTransient<DapperDbContext>();

            return service;
        }
    }
}
