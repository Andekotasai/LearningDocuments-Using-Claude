using JWTToken.Interface;
using JWTToken.Model;

namespace JWTToken.Repository
{
    
    public class LoginRepository:ILoginRepository
    {
        IList<Registration> userDetails = new List<Registration>
            {
                new Registration(){Id=1,UserName="Kotasai",Password="Bmech@9848",ConfirmPassword="Bmech@9848"}
            };

        //public  LoginRepository()
        //{
        //    this.userDetails = new List<Registration>
        //    {
        //        new Registration(){Id=1,UserName="Kotasai",Password="Bmech@9848",ConfirmPassword="Bmech@9848"}
        //    };
        //}

        public  IList<Registration> GetUserDetails()
        {
            //userDetails.Select(data => $"data").ToList();
           
                   IList<Registration> data = this.userDetails;
            return data;
        }

    }
}
