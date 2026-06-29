using JWTToken.Interface;
using JWTToken.Model;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
//using System.Identity.Model

namespace JWTToken.Helper
{
    public class GenarateToken: IGenerateToken
    {
        private readonly IConfiguration _config;
        private readonly ILogger log;
        public GenarateToken(IConfiguration _config,ILogger<GenarateToken> log)
        {
            this._config = _config;
            this.log = log;
        }
        public string TokenGeneration(Registration data)
        {
            //var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your-secret-key")); // Fix for CS1002: Add missing semicolon and complete the constructor
            IEnumerable<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,data.UserName),
                new Claim(ClaimTypes.Role,"Admin"),
                new Claim(ClaimTypes.SerialNumber,Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Gender,"Male")
            };
           
            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_config["TokenKey"]));
            var token = new JwtSecurityToken(issuer: _config["Details:Issuer"],
                audience: _config["Details:Audience"], 
                claims:claims,
                expires:DateTime.Now.AddMinutes(2),
                signingCredentials: new SigningCredentials(key,SecurityAlgorithms.HmacSha256)
                //notBefore:DateTime.UtcNow.AddMinutes(2)
                );
            
           this.log.LogInformation("Token Generated SuccessFully");

           return new JwtSecurityTokenHandler().WriteToken(token);
           
        }
    }
}
