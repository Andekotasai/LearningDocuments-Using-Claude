


namespace JWTToken.MiddleWare
{
    public class TokenHeaderMiddleware : IMiddleware
    {
        private readonly ILogger<TokenHeaderMiddleware> middle;
        public TokenHeaderMiddleware(ILogger<TokenHeaderMiddleware> middle)
        {
            this.middle = middle;
        }
        public  Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var pathdt = context.Request.Path.ToString();

            if (!pathdt.Contains("Login")){

                

                var token = context.Request.Cookies["AuthToken"];
                this.middle.LogInformation($"Token {token}");
                context.Request.Headers.TryAdd("Authorization", $"Bearer {token}");
            }
            
            
            return next(context);

        }
    }
}
