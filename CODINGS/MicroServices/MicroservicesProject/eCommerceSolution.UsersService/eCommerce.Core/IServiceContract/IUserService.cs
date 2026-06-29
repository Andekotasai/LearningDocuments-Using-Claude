using eCommerce.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.IServiceContract
{
    public interface IUserService
    {
        /// <summary>
        /// Based on user details will generate token
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        Task<AuthenticationResponseDTO?> Login(LoginRequestDTO login);

        /// <summary>
        /// we will add user details to database and generate token for that user
        /// </summary>
        /// <param name="registerRequest"></param>
        /// <returns></returns>
        Task<AuthenticationResponseDTO?> Register(RegisterRequestDTO registerRequest);
    }
}
