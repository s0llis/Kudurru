
using DotNetEnv;
using Kudurru.API.Infrastructure.Filters;
using Kudurru.BLL;
using Kudurru.DAL;
using Kudurru.DAL.Persistence;
using Microsoft.EntityFrameworkCore;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

var connectionString = $"Server = {Env.GetString("DB_HOST", "localhost")},{Env.GetString("MSSQL_PORT", "1433")};" +
                       $"Database = {Env.GetString("DB_NAME", "KudurruDb")};" +
                       $"User Id = {Env.GetString("DB_USER", "sa")};" +
                       $"Password = {Env.GetString("MSSQL_SA_PASSWORD")};" +
                       $"Encrypt = false;" +
                       $"TrustServerCertificate = true;";

builder.Services.AddDataAccess(connectionString);
builder.Services.AddBusinessLogic();

builder.Services.AddControllers(o => o.Filters.Add<ValidationFilter>());

var app = builder.Build();

app.UseHttpsRedirection();

app.Run();
