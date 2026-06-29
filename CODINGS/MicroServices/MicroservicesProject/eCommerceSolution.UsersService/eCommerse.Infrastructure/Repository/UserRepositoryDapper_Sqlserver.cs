using Dapper;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContract;
using eCommerse.Infrastructure.DbContext;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerse.Infrastructure.Repository
{
    class UserRepositoryDapper_Sqlserver(DapperDbContext dbcontext) : IUserRepository
    {
        public async Task<ApplicationUser?> AddUser(ApplicationUser user)
        {
            user.UserId = Guid.NewGuid();
            using IDbConnection con = new SqlConnection(dbcontext.getConnectionString);
            int dt= await con.ExecuteAsync("insert into dbo.Users(UserId,Email,PersonName,Gender,Password) values(@UserId,@Email,@PersonName,@Gender,@Password)", user);
            if (dt > 0)
            {
                return user;
            }
            return null;
        }

        public async Task<ApplicationUser?> GetUserByEmailAndPassword(string email, string password)
        {
            using IDbConnection con = new SqlConnection(dbcontext.getConnectionString);
            ApplicationUser? user=await con.QueryFirstOrDefaultAsync<ApplicationUser>("select UserId,Email,PersonName,Password,Gender from dbo.Users where email=@Email and Password=@Password"
                                                                                , new { Email = email, Password = password });
            return user;

        }
    }
}
