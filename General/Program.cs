using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using University.Middleware;
using University;
using General;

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

SetupSettings.RunProject(app);
