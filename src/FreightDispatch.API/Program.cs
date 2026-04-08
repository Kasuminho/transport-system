using FreightDispatch.Application.Interfaces;
using FreightDispatch.Application.Services;
using FreightDispatch.Infrastructure.Jobs;
using FreightDispatch.Infrastructure.Persistence;
using FreightDispatch.Infrastructure.Repositories;
using FreightDispatch.Infrastructure.Services.Firebase;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
    options.AddPolicy("OwnerOrAdmin", p => p.RequireRole("Admin", "Owner", "OwnerDriver"));
    options.AddPolicy("AllAuthenticated", p => p.RequireAuthenticatedUser());
});

builder.Services.AddScoped<IFinancialEngineService, FinancialEngineService>();
builder.Services.AddScoped<ProfileVisibilityService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IEmailAdapter, FirebaseEmailAdapter>();
builder.Services.AddHangfire(c => c.UsePostgreSqlStorage(cfg => cfg.UseNpgsqlConnection(builder.Configuration.GetConnectionString("DefaultConnection"))));
builder.Services.AddHangfireServer();

var app = builder.Build();
app.MapOpenApi();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

RecurringJob.AddOrUpdate<WeeklyPaymentJob>("weekly-driver-payments", job => job.ExecuteAsync(CancellationToken.None), "0 18 * * 5");
RecurringJob.AddOrUpdate<MondaySettlementJob>("monday-settlement", job => job.ExecuteAsync(CancellationToken.None), "0 6 * * 1");
RecurringJob.AddOrUpdate<BrokerOverdueCheckJob>("broker-overdue-check", job => job.ExecuteAsync(CancellationToken.None), "0 8 * * *");

app.Run();
