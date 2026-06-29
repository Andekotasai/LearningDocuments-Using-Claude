using JWTToken.Model;

namespace JWTToken.Interface
{
    public interface IGenerateToken
    {
        string TokenGeneration(Registration data);
    }
}
