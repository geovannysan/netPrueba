using Aplicacion.Interfaces.UseCase;
using Aplicacion.UseCase.Commerce;
using Aplicacion.UseCase.User;
using Microsoft.Extensions.DependencyInjection;
namespace Aplicacion.UseCase
{
    public static class Configureservices
    {
        public static IServiceCollection addAplicationService(this IServiceCollection services)
        {
            services.AddScoped<IUserUseCase, UserUseCases>();
            services.AddScoped<IEmpleadosUseCase, EmpleadosUseCase>();
            services.AddScoped<ICommenerrorUSecas, CommerceErrorUsecase>();
            services.AddScoped<ICommerUseCase, CommerceUsecase>();
            services.AddScoped<ICommenerrorUSecas, CommerceErrorUsecase>();
            return services;
        }
    }
}
