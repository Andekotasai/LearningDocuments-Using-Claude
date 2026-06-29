using JWTToken.Model;

namespace JWTToken.Interface
{
    public interface ILoginRepository
    {
       IList<Registration> GetUserDetails();
    }
}
