using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.RepositoryContract
{
    public interface IUserRepository
    {
        /// <summary>
        /// Adds a new application user to the system.
        /// </summary>
        /// <param name="user">User</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the added ApplicationUser.</returns>
        Task<ApplicationUser?> AddUser(ApplicationUser user);

        /// <summary>
        /// Based on the provided email and password, retrieves the corresponding user from the system.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        Task<ApplicationUser?> GetUserByEmailAndPassword(string email, string password);
    }
}
