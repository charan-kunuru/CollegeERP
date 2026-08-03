using CollegeERP.Application.Authentication.Interfaces;
using CollegeERP.Application.Common.Interfaces;
using CollegeERP.Application.Departments.Interfaces;
using CollegeERP.Application.Departments.Services;
using CollegeERP.Application.Email.Interfaces;
using CollegeERP.Infrastructure.Data;
using CollegeERP.Infrastructure.Email;
using CollegeERP.Infrastructure.Identity;
using CollegeERP.Infrastructure.OTP;
using CollegeERP.Infrastructure.Persistence;
using CollegeERP.Infrastructure.Persistence.Repositories;
using CollegeERP.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CollegeERP.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        // Identity
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            // Password
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;

            // User
            options.User.RequireUniqueEmail = true;

            // Lockout
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

            // Sign In
            options.SignIn.RequireConfirmedAccount = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // JWT Settings
        services.Configure<JwtSettings>(
            configuration.GetSection("Jwt"));

        // Configure JwtBearer
        services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfigureJwtOptions>();

        // Authentication
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();

        // Services
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IAuthService, AuthService>();
        services.Configure<EmailSettings>(
    configuration.GetSection("Email"));

        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        return services;

    }
}