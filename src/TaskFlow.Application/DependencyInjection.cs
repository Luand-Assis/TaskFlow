using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TaskFlow.Application.UseCases;

namespace TaskFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CadastrarTarefa>();
        services.AddScoped<ConcluirTarefa>();
        services.AddScoped<ListarTarefa>();
        
        return services;
    }
}