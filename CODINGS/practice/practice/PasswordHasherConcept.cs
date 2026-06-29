using Microsoft.AspNetCore.Identity;

namespace practice
{
    public class PasswordHasherConcept
    {

        public void PasswordHashing()
        {
            #region Hashing Password Techniques

            #region Hashing Technique - 1
            //using Microsoft.AspNetCore.Identity;
            var hash = new PasswordHasher<string>();
            var dt = hash.HashPassword("kotasai", "Bmech@9848");
            var result = hash.VerifyHashedPassword("kotasai", dt, "Bmech@9848");
            Console.WriteLine(dt);
            Console.WriteLine(result);
            #endregion

            #region Hashing Technique - 2
            // BCrypt.Net. --> Package we need to install
            var hashkey = BCrypt.Net.BCrypt.HashPassword("Bmech@9848");

            var status = BCrypt.Net.BCrypt.Verify("Bmech@9848", hashkey);

            Console.WriteLine(status);
            Console.WriteLine(hashkey);

            #endregion

            #endregion
        }

    }
}
