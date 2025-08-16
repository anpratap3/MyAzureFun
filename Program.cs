using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyAzureFun.Data;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();
builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();
string? connString = Environment.GetEnvironmentVariable("AzureSqlDatabase");
builder.Services.AddDbContext<ApplicationDbContext>(options => { options.UseSqlServer(connString); });
builder.Build().Run();
