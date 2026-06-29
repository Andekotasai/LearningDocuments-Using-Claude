using eCommerce.API.Middleware;
using eCommerce.Core;
using eCommerse.Infrastructure;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.OpenApi;
using System.Text.Json.Serialization;
using eCommerce.Core.Mappings;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using eCommerce.Core.Validator;
using FluentValidation.AspNetCore;
using eCommerce.API.Filters;

var builder = WebApplication.CreateBuilder(args);

//registering the services 
builder.Services.AddCore();
builder.Services.AddInfrastructure();

builder.Services.AddControllers(x=>x.Filters.Add<FluentValidationActionFilter>()).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

//swagger/openapi support

//builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Adding Automapper service
builder.Services.AddAutoMapper(opt => opt.AddProfile<ApplicationUserMappingProfile>(), typeof(ApplicationUserMappingProfile).Assembly);
//builder.Services.AddAutoMapper(opt => { }, typeof(ApplicationUserEntityToDTOMappingProfile).Assembly);


//AutoFluent validation
//builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();


builder.Services.AddCors(options => options.AddPolicy("Microservice", policy =>
{
    policy.WithOrigins()
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials();
}));

//builder.Services.AddCors(options => options.AddDefaultPolicy( policy =>
//{
//    policy.WithOrigins()
//    .AllowAnyHeader()
//    .AllowAnyMethod()
//    .AllowCredentials();
//}));

var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI();

//app.MapSwagger("/openapi/{documentName}.json");
//app.MapScalarApiReference();


//Exception middleware
app.UseExceptiomHandlerMiddleware();

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("Microservice");

//app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
