using CoHospital.Application.Common.Interfaces;
using CoHospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoHospital.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<CoHospitalDbContext>(options => options.UseSqlServer(cs));
        services.AddScoped<ICoHospitalDbContext>(sp => sp.GetRequiredService<CoHospitalDbContext>());

        return services;
    }
}
