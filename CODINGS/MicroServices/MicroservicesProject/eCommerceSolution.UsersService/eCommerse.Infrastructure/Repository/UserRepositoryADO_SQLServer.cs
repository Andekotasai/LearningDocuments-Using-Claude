using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContract;
using eCommerse.Infrastructure.DbContext;
using Microsoft.Data.SqlClient;
using System.Data;

namespace eCommerse.Infrastructure.Repository
{
    internal class UserRepositoryADO_SQLServer : IUserRepository
    {
        private readonly DapperDbContext dbContext;

        public UserRepositoryADO_SQLServer(DapperDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public  async Task<ApplicationUser?> AddUser(ApplicationUser user)
        {
            try
            {
                user.UserId = Guid.NewGuid();


                using var con = new SqlConnection(this.dbContext.getConnectionString);
                SqlCommand cmd = new SqlCommand("insert into dbo.Users(UserId,Email,PersonName,Gender,Password) values(@UserId,@Email,@PersonName,@Gender,@Password)", con);
                cmd.Parameters.AddWithValue("@UserId", user.UserId);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@PersonName", user.PersonName);
                cmd.Parameters.AddWithValue("@Gender", user.Gender);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                con.Open();
                var dt = await cmd.ExecuteNonQueryAsync();
                if (dt > 0)
                {
                    return user;
                }
                return null;


            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }

            
        }

        public async Task<ApplicationUser?> GetUserByEmailAndPassword(string email, string password)
        {
            string command = "select UserId,Email,PersonName,Password,Gender from dbo.Users where email=@Email and Password=@Password";

            using SqlConnection con = new SqlConnection(dbContext.getConnectionString);


            #region Option 1
            SqlCommand cmd = new SqlCommand(command, con);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);
            #endregion

            #region Option 2
            //IDbCommand cmd = new SqlCommand(command, con);
            //IDbDataParameter param = cmd.CreateParameter();
            //param.ParameterName = "@Email";
            //param.DbType = DbType.String;
            //param.Direction = ParameterDirection.Input;
            //param.Value = email;
            #endregion

            #region Option 3
            //SqlCommand cmd = new SqlCommand(command, con);
            //SqlParameter param = cmd.CreateParameter();
            //param.ParameterName = "@Email";
            //param.DbType = DbType.String;
            //param.Direction = ParameterDirection.Input;
            //param.Value = email;

            #endregion

            #region Option 4

            //SqlCommand cmd = new SqlCommand(command, con);
            //SqlParameter[] param = new SqlParameter[]
            //{
            //   new SqlParameter
            //   {
            //        ParameterName = "@Email",
            //    DbType = DbType.String,
            //    Size = 100,
            //    Direction = ParameterDirection.Input,
            //    Value = email
            //   },
            //   new SqlParameter
            //   {
            //        ParameterName = "@Password",
            //    DbType = DbType.String,
            //    Size = 100,
            //    Direction = ParameterDirection.Input,
            //    Value = password
            //   }
            //};
            //cmd.Parameters.AddRange(param);

            #endregion



            #region Option 5
            //SqlCommand cmd = new SqlCommand(command, con);
            //cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.VarChar, 100));
            //cmd.Parameters["@Email"].Value = email;
            //cmd.Parameters.Add(new SqlParameter("@Password", SqlDbType.VarChar, 100));
            //cmd.Parameters["@Password"].Value = password;

            #endregion

           await con.OpenAsync();
           IDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                return new ApplicationUser
                {
                    UserId = rdr.GetGuid(0),
                    //UserId  = Guid.Parse(rdr.GetString(0)),
                    Email = rdr.GetString(1),
                    PersonName = rdr.GetString(2),
                    Password = rdr.GetString(3),
                    Gender = rdr.GetString(4)
                };
            }

            return new ApplicationUser();


            //return new ApplicationUser
            //{
            //    UserId = Guid.NewGuid(),
            //    Email = email,
            //    Password = password,
            //    PersonName = "John Doe",
            //    Gender = GenderOptions.Male.ToString()
            //};

        }
    }
}
