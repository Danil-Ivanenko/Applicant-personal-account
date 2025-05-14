using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using University.Middleware;
using University;
using General;
using MyLib;

var builder = WebApplication.CreateBuilder(args);

SetupSettings.Setup(builder);

SetupSettings.AddSwagger(builder);

var connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DataContext>(options => options.UseNpgsql(connection));
//builder.Services.AddTransient<IDocumentsService, DocumentsServiceImpl>();
//builder.Services.AddTransient<IUsefulService, UsefulServiceImpl>();
//builder.Services.AddHttpClient();

SetupSettings.BuilAuthsCors(builder);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using var serviceScope = app.Services.CreateScope();

var context = serviceScope.ServiceProvider.GetService<DataContext>();

context?.Database.Migrate();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseCors();
app.UseAuthorization();
app.UseAuthorization();

app.MapControllers();

app.Run();
