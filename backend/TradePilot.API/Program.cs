using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using TradePilot.API.Middleware;
using TradePilot.Application.Interfaces;
using TradePilot.Application.Interfaces.MarketData;
using TradePilot.Domain.Entities;
using TradePilot.Infrastructure.Configuration;
using TradePilot.Infrastructure.ExternalServices;
using TradePilot.Infrastructure.Identity;
using TradePilot.Infrastructure.MarketData;
using TradePilot.Infrastructure.Notifications;
using TradePilot.Infrastructure.Persistence;
using TradePilot.Infrastructure.Repositories;
using TradePilot.Infrastructure.Services;
using TradePilot.Infrastructure.TechnicalAnalysis;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration["DATABASE_URL"];
builder.Services.AddDbContext<TradePilotDbContext>(options =>
{
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        if (builder.Environment.IsDevelopment())
            options.UseSqlServer("Server=localhost;Database=TradePilotAI;Trusted_Connection=True;TrustServerCertificate=True");
        else
            options.UseInMemoryDatabase("TradePilotAI");
    }
    else if (connectionString.Contains("Host=", StringComparison.OrdinalIgnoreCase) ||
        connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
        connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
    {
        options.UseNpgsql(connectionString);
    }
    else
    {
        options.UseSqlServer(connectionString);
    }
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    options.Password.RequiredLength = 10;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<TradePilotDbContext>()
.AddDefaultTokenProviders();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwt.Secret))
{
    if (builder.Environment.IsDevelopment())
        jwt.Secret = "Development-only-secret-key-change-before-production-32chars";
    else
        throw new InvalidOperationException("Jwt:Secret must be configured in production.");
}

builder.Services.AddSingleton(_ => Microsoft.Extensions.Options.Options.Create(jwt));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwt.Issuer,
        ValidAudience = jwt.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
        ClockSkew = TimeSpan.FromMinutes(1)
    };
});

builder.Services.AddAuthorization();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IWatchlistService, WatchlistService>();
builder.Services.AddScoped<ITradingJournalService, TradingJournalService>();
builder.Services.AddScoped<IPortfolioService, PortfolioService>();
builder.Services.AddSingleton<IDataProviderStatus, MockMarketDataProviderStatus>();
builder.Services.AddSingleton<IMockMarketDataService, MockMarketDataService>();
builder.Services.AddScoped<IRiskCalculationService, RiskCalculationService>();
builder.Services.AddScoped<ITechnicalIndicatorService, TechnicalIndicatorService>();
builder.Services.AddSingleton<IProductService, MockProductService>();
builder.Services.AddScoped<IPasswordResetNotifier, PasswordResetNotifier>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["http://localhost:5173"];
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

builder.Services.AddHealthChecks().AddDbContextCheck<TradePilotDbContext>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TradePilotDbContext>();
    db.Database.EnsureCreated();
}

app.Run();

public partial class Program { }
