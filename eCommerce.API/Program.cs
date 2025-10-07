using eCommerce.API.Middlewares;
using eCommerce.Core;
using eCommerce.Core.Mappers;
using eCommerce.Infrastructure;
using FluentValidation.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//Add Services
builder.Services.AddInfratructure();
builder.Services.AddCore();

//Add controller
builder.Services.AddControllers().AddJsonOptions
    (option => option.JsonSerializerOptions.Converters
    .Add(new JsonStringEnumConverter())
    );

builder.Services.AddAutoMapper(c => c.AddProfile<ApplicationUserMappingProfile>());

builder.Services.AddFluentValidationAutoValidation();

var app = builder.Build();

app.UseExceptionHandlingMiddleware();
//Routing
app.UseRouting();

//Auth
app.UseAuthentication();
app.UseAuthorization();

//Controller route
app.MapControllers();
app.Run();
