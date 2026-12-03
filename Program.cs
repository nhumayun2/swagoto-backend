using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SwagotoPortfolio.Api.Data;
using SwagotoPortfolio.Api.Services;

var builder = WebApplication.CreateBuilder(args);

string webRoot = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
Directory.CreateDirectory(Path.Combine(webRoot, "uploads"));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

string connStr = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=portfolio.db";
builder.Services.AddDbContext<PortfolioDbContext>(opts => opts.UseSqlite(connStr));

builder.Services.AddSingleton<PasswordService>();
builder.Services.AddSingleton<JwtTokenService>();

string jwtKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
                ?? builder.Configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Jwt:Key missing.");
string jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "SwagotoPortfolio.Api";
string jwtAudience = builder.Configuration["Jwt:Audience"] ?? "SwagotoPortfolio.Client";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opts =>
    {
        opts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

string[] allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                          ?? ["http://localhost:4200"];
builder.Services.AddCors(opts =>
{
    opts.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();
    var pw = scope.ServiceProvider.GetRequiredService<PasswordService>();
    await db.Database.EnsureCreatedAsync();
    await DbSeeder.SeedAsync(db, pw);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("FrontendPolicy");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
