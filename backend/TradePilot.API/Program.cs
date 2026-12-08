using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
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

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    connectionString = builder.Configuration["DATABASE_URL"];

var isTesting = builder.Environment.IsEnvironment("Testing");
var isPostgreSqlUrl = connectionString?.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) == true ||
    connectionString?.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase) == true;
if (isPostgreSqlUrl)
    connectionString = ToNpgsqlConnectionString(connectionString!);

builder.Services.AddDbContext<TradePilotDbContext>(options =>
{
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        if (builder.Environment.IsDevelopment())
            options.UseSqlServer("Server=localhost;Database=TradePilotAI;Trusted_Connection=True;TrustServerCertificate=True");
        else if (isTesting)
            options.UseInMemoryDatabase("TradePilotAI-IntegrationTests");
        else
            throw new InvalidOperationException("Configure ConnectionStrings__DefaultConnection or DATABASE_URL to a persistent database in production.");
    }
    else if (isPostgreSqlUrl || connectionString.Contains("Host=", StringComparison.OrdinalIgnoreCase))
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
    if (builder.Environment.IsDevelopment() || isTesting)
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
builder.Services.Configure<AlphaVantageOptions>(builder.Configuration.GetSection(AlphaVantageOptions.SectionName));
builder.Services.AddSingleton(new HttpClient(new SocketsHttpHandler())
{
    Timeout = TimeSpan.FromSeconds(15)
});
if (isTesting)
{
    builder.Services.AddSingleton<IDataProviderStatus, MockMarketDataProviderStatus>();
    builder.Services.AddSingleton<IMarketDataService, MockMarketDataService>();
}
else
{
    builder.Services.AddSingleton<IDataProviderStatus, AlphaVantageProviderStatus>();
    builder.Services.AddSingleton<IMarketDataService, AlphaVantageMarketDataService>();
}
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
    if (db.Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
        db.Database.Migrate();
    else
        db.Database.EnsureCreated();
}

app.Run();

static string ToNpgsqlConnectionString(string databaseUrl)
{
    if (!Uri.TryCreate(databaseUrl, UriKind.Absolute, out var uri))
        throw new InvalidOperationException("DATABASE_URL must be a valid PostgreSQL connection URL.");

    var credentials = uri.UserInfo.Split(':', 2);
    var database = Uri.UnescapeDataString(uri.AbsolutePath.Trim('/'));
    if (credentials.Length != 2 || string.IsNullOrWhiteSpace(uri.Host) || string.IsNullOrWhiteSpace(database))
        throw new InvalidOperationException("DATABASE_URL must include a PostgreSQL host, database, username, and password.");

    var connection = new NpgsqlConnectionStringBuilder
    {
        Host = uri.Host,
        Port = uri.Port > 0 ? uri.Port : 5432,
        Database = database,
        Username = Uri.UnescapeDataString(credentials[0]),
        Password = Uri.UnescapeDataString(credentials[1])
    };

    var sslMode = uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
        .Select(part => part.Split('=', 2))
        .FirstOrDefault(parts => parts[0].Equals("sslmode", StringComparison.OrdinalIgnoreCase));
    if (sslMode is { Length: 2 } && Enum.TryParse<SslMode>(Uri.UnescapeDataString(sslMode[1]), true, out var parsedSslMode))
        connection.SslMode = parsedSslMode;

    return connection.ConnectionString;
}

public partial class Program { }
