using LibraryManagement.API;
using LibraryManagement.API.Hubs;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

var geminiKey = builder.Configuration["Gemini:ApiKey"];

Console.WriteLine(
    string.IsNullOrEmpty(geminiKey)
        ? "GEMINI KEY NOT FOUND"
        : "GEMINI KEY FOUND"
);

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
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("MvcPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHub<ChatHub>("/chatHub");

app.Services.GetRequiredService<AutoMapper.IMapper>()
    .ConfigurationProvider.AssertConfigurationIsValid();

app.Run();