using LibraryManagement.API;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddServices(config);

var app = builder.Build();

//app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();

app.MapScalarApiReference(options =>
{
    options.Title = "Library Management API";
    options.OpenApiRoutePattern = "/swagger/{documentName}/swagger.json";
});

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Services.GetRequiredService<AutoMapper.IMapper>()
    .ConfigurationProvider.AssertConfigurationIsValid();

app.Run();