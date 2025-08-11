using Application.Interfaces;
using Application.Services;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace Infrastructure.Services
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // ex.: services.AddMediatR(...); validators, mappers...
            return services;
        }
        public static async Task AuthService(IServiceScope scope)
        {

            var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
             await authService.SeedUserAsync();
        }
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(o =>
                o.UseNpgsql(config.GetConnectionString("DefaultConnection")));

            services.AddScoped<IReservaService, ReservaService>();
            services.AddScoped<IAuthService, AuthService>();

            // …outros adapters (email, cache, etc.)
            return services;
        }
    }
}
