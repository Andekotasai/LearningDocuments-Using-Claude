using eCommerce.Core.IServiceContract;
using eCommerce.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core
{
    /// <summary>
    /// Extension method for registering the services inside the program
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// AddCore method is used to register the services inside the program class
        /// </summary>
        /// <param name="service"></param>
        /// <returns> IServiceCollection </returns>
        public static IServiceCollection AddCore(this IServiceCollection service)
        {
            service.AddTransient<IUserService, UserService>();
            return service;
        }
    }
}
