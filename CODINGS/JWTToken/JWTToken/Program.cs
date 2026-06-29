using JWT.Builder;
using JWTToken.Helper;
using JWTToken.Interface;
using JWTToken.MiddleWare;
using JWTToken.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//builder.Services.AddOpenApi();
builder.Services.AddSingleton<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<IGenerateToken, GenarateToken>();
builder.Services.AddTransient<TokenHeaderMiddleware>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(
    Options => {
        Options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Details:Audience"],
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Details:Issuer"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("TokenKey"))),
        };
        #region For Getting cookie and assigning to context (if we pass token in header, in Authentication middleware it will take and will assign to Context.Token)

        //Options.Events=new JwtBearerEvents
        //{
        //    OnMessageReceived = (context) =>
        //    {
        //       context.Request.Cookies.TryGetValue("Auth",out var cookie1);
        //        context.Token = cookie1;
        //        return Task.CompletedTask;
        //    }
        //};
        #endregion
    }



    );



string[] allowOrigin = builder.Configuration.GetSection("CrossOrigins").Get<string[]>();

builder.Services.AddCors(policy => policy.AddPolicy("Angular", Policy =>
                            Policy.WithOrigins(allowOrigin)
                                    .AllowAnyHeader()
                                    .AllowAnyMethod()
                                    .AllowCredentials()
                            ));

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
//app.UseCors("Angular");
app.UseHttpsRedirection();
app.UseCors("Angular");
app.UseMiddleware<TokenHeaderMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
