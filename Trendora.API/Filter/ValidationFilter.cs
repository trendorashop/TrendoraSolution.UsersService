using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Trendora.API.Filter
{
    public class ValidationFilter<T> : IAsyncActionFilter
    {
        private readonly IValidator<T> _validator;

        public ValidationFilter(IValidator<T> validator)
        {
            _validator = validator;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var dto = context.ActionArguments.Values.FirstOrDefault(v => v is T);
            if (dto is null)
            {
                await next();
                return;
            }

            var result = await _validator.ValidateAsync((T)dto);
            if (!result.IsValid)
            {
                var errors = result.Errors.Select(e => new
                {
                    e.PropertyName,
                    e.ErrorMessage
                });

                context.Result = new BadRequestObjectResult(new { Errors = errors });
                return;
            }

            await next();
        }
    }
}
