// Ankany/Program.cs
using Ankany.Application.Entities;
using Ankany.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ankany.Infrastructure.Persistence.Seed;
using Ankany.Application.Common;
using Ankany.Application.Services.Interfaces;
using Ankany.Infrastructure.Email;
using Ankany.Infrastructure.Identity;
using System.Text;
using Ankany.Infrastructure.Equipements;
using Ankany.Infrastructure.Salles;
using Ankany.Infrastructure.Stats;
using Ankany.Infrastructure.UserProfile;
using Ankany.Infrastructure.Indisponibilite;
using Ankany.Infrastructure.Reservations;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // --- DbContext ---
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

        // --- Identity ---
        builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // --- Authentification (JWT si API pure, sinon Cookie si Blazor Server classique) ---
        builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
        var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()!;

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
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
                };
            });

        builder.Services.AddAuthorization();
        builder.Services.AddScoped<IJwtTokenGeneratorService, JwtTokenGenerator>();
        builder.Services.AddScoped<IIdentityService, IdentityService>();

        // --- Services API existants ---
        builder.Services.AddControllers();
        builder.Services.AddAntiforgery(options => {
            options.HeaderName = "X-XSRF-TOKEN";
        });


        // --- Services Mail ---
        builder.Services.AddHttpContextAccessor();
        builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
        builder.Services.AddScoped<IEmailSenderService, SmtpSender>();

        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

        // --- Services Application ---
        builder.Services.AddScoped<ISalleService, SalleService>();
        builder.Services.AddScoped<IEquipementService, EquipementService>();
        builder.Services.AddScoped<IReservationService, ReservationService>();
        builder.Services.AddScoped<IStatsService, StatsService>();
        builder.Services.AddScoped<IUserProfileService, UserProfileService>();
        builder.Services.AddScoped<IIndisponibiliteService, IndisponibiliteService>();
        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseAntiforgery();
        app.UseHttpsRedirection();
        app.UseBlazorFrameworkFiles();
        app.UseStaticFiles();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapFallbackToFile("index.html");

        // Role seeding
        using (var scope = app.Services.CreateScope())
        {
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
            await RoleSeeder.SeedRolesAsync(roleManager);
        }

        app.Run();
    }
}
