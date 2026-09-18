using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Godzilla.Infrastructure.Data;
using Godzilla.Infrastructure.Identity;
using Godzilla.Infrastructure.Repositories;
using Godzilla.Domain.Interfaces;
using Godzilla.Domain.Account;
using Godzilla.Application.Interfaces;
using Godzilla.Application.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Godzilla.Infrastructure.IOC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<GodzillaDbContext>(options =>
                options.UseSqlite(
                    configuration.GetConnectionString("SQLite"),
                    b => b.MigrationsAssembly(typeof(GodzillaDbContext).Assembly.FullName)));

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer          = true,
                    ValidateAudience        = true,
                    ValidateLifetime        = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer             = configuration["Jwt:Issuer"],
                    ValidAudience           = configuration["Jwt:Audience"],
                    IssuerSigningKey        = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"])),
                    ClockSkew               = TimeSpan.Zero
                };
            });

            services.AddScoped<IFilmesRepository, FilmesRepository>();
            services.AddScoped<ILocacaoRepository, LocacaoRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            
            services.AddScoped<IFilmeService, FilmeService>();
            services.AddScoped<ILocacaoService, LocacaoService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IAuthenticate, Authenticate>();

            return services;
        }
    }
}
