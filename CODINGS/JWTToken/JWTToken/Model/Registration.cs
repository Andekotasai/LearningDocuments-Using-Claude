namespace JWTToken.Model
{
    public class Registration
    {
        public int Id { get; set; }
        public String UserName { get; set; } = "";
        public string Password { get; set; } = new("");

        public string ConfirmPassword { get; set; } = new("");
    }
}
