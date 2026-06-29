using AutoMapper.Configuration;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.API.Filters
{
    public class FluentValidationActionFilter : IAsyncActionFilter
    {
        private readonly IServiceProvider service;

        public FluentValidationActionFilter(IServiceProvider service)
        {
            this.service = service;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            

          
            foreach(var arg in context.ActionArguments.Values)
            {
                Type argument = arg.GetType();

                if( argument.IsPrimitive)
                {
                    continue;
                    
                }
                var request=typeof(IValidator<>).MakeGenericType(argument);
                var validator=this.service.GetService(request) as IValidator;
                if(validator is null)
                {
                    continue;
                }
                var con = new ValidationContext<Object>(arg);
                var result= await validator.ValidateAsync(con);
                 
                Console.WriteLine(result);
                if (!result.IsValid)
                {
                    var error=result.Errors.GroupBy(x => x.PropertyName).ToDictionary(x => x.Key, x => x.Select(p => p.ErrorMessage).ToList());

                    context.Result = new BadRequestObjectResult(new
                    {
                        Succecess = false,
                        StatusCode = 400,
                        Error = error
                    });

                    return;
                }

                


            }
           await next();
        }
    }
}
