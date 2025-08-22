using Trendora.Infrastructure;
using Trendora.Core;
using Trendora.API.Middlewares;
using System.Text.Json.Serialization;
using Trendora.Core.Mappers;
using AutoMapper;
using Trendora.Core.Validators;
using FluentValidation;
using Trendora.Core.DTO;
using Microsoft.AspNetCore.Identity;
using Trendora.API.Filter;

var builder = WebApplication.CreateBuilder(args);

//Add Instrastructure services

builder.Services.AddInfrastructure();
builder.Services.AddCore();

// Add controllers to the services collection
builder.Services.AddControllers().AddJsonOptions
    (
    options =>
    {
        options.JsonSerializerOptions.Converters.Add
        (new JsonStringEnumConverter());
    }
    );

builder.Services.AddAutoMapper(typeof(ApplicationUserMappingProfile).Assembly);




builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
builder.Services.AddScoped(typeof(ValidationFilter<>));





//Build the web application
var app = builder.Build();

app.UseExceptionHandlingMiddleware();

//Routing
app.UseRouting();


//Auth
app.UseAuthentication();
app.UseAuthorization();

//Controller routes
app.MapControllers();
app.Run();

app.Run();
