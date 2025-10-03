
using Aplicacion.Interfaces.Persistencia;
namespace Infraestructura.Repository.Repository
{
    public class UniofWork : IUnikofWork
    {


        public IUserRespository Users { get; }

        public IEmpleadosRepository Empleados { get; }
        public ICommerceRepository Commerce { get; }
        public ICommerceErrorRepository CommerceError { get; }

        public UniofWork(IUserRespository unickofwork,IEmpleadosRepository empleadosRepository,ICommerceRepository commerceRepository,ICommerceErrorRepository commerceError)
        {
            Users = unickofwork;
            Empleados = empleadosRepository;
            Commerce = commerceRepository;
            CommerceError = commerceError;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
