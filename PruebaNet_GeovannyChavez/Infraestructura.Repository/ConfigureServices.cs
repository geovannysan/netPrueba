using Infraestructura.Data;
using Aplicacion.Interfaces.Persistencia;
using Microsoft.Extensions.DependencyInjection;
using Infraestructura.Repository.Repository;
namespace Infraestructura.Repository
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddInfraestructura(this IServiceCollection services)
        {
            services.AddSingleton<AdoContex>();

            services.AddScoped<IUserRespository, UserRepository>();
            services.AddScoped<IPedidoItemRepository,PedidoItemRepository>();
            services.AddScoped<IProductoRepository, ProductoRepository>();
            services.AddScoped<IPedidoRepository, IPedidoRepository>();
            services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<IUnikofWork, UniofWork>();
            return services;
        }
    }
}
