using JWTToken.Interface;
using JWTToken.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Any;
using Microsoft.VisualBasic;
using System.Runtime.CompilerServices;
using JWTToken.Helper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace JWTToken.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LoginController : ControllerBase
    {
        #region Concepts
        /* Concepts:
         * Login -> token can store in cookie, Token store in local storage
         *      Important Points for cookie
         *      1.for each http request cookie will attach by default(no need to attach manually)
         *      2.Autherization middleware will check the autherization header available or not, If available then it will decode and will assign that data to Httpcontext.user
         *      3.Autherization middleware will not identify the cookie, so manually we need to pass the cookie to header ****
         * throw & Catch & Throw Ex
         * CORS -> Cross Origin Resource sharing
         * Cookie Options -> Http,Secure,Methods
         * CRSF
         */
        #endregion

        private readonly ILoginRepository _loginRepo;
        private readonly IGenerateToken genToken;
        public LoginController(ILoginRepository loginRepo, IGenerateToken genToken)
        {
            this._loginRepo = loginRepo;
            this.genToken = genToken;
        }
        [HttpPost("Login")]
      public   Task<IActionResult> Login(Login loginData)
        {
            IList<Registration> details =  this._loginRepo.GetUserDetails();
            
            if(!(string.IsNullOrEmpty(loginData.UserName) || string.IsNullOrEmpty(loginData.Password)))
            {
               var userData= details.FirstOrDefault(x => x.UserName == loginData.UserName && x.Password == loginData.Password);
                if (userData != null)
                {
                    var token = this.genToken.TokenGeneration(data: userData);
                    if (token !=null)
                    {
                        Response.Cookies.Append("AuthToken", token, new CookieOptions()
                        {
                            HttpOnly = true,
                            Secure = true,
                            SameSite = SameSiteMode.None,
                            Expires = DateTime.Now.AddMinutes(5)
                        });
                    }
                    return Task.FromResult<IActionResult>(Ok(new
                    {
                        Message = "UserAuthenticated",
                        StatusCode = StatusCodes.Status200OK
                    }));
                }
                return Task.FromResult<IActionResult>(Unauthorized("Unathorised User"));

            }
            
            return Task.FromResult<IActionResult>(Unauthorized("Unathorised User"));

        }
        [HttpGet("~/details")]
        public IActionResult getDetails(string UserName,string Password)
        {
            return Ok(new
            {
                UserName = UserName,
                Password = Password
            });
        }
    }
}
