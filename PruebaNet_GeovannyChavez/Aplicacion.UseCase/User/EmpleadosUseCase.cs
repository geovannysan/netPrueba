using Aplicacion.Interfaces.Persistencia;
using Aplicacion.Interfaces.UseCase;
using Domain;
using Transversal.coman;

namespace Aplicacion.UseCase.User
{
    public class EmpleadosUseCase : IEmpleadosUseCase
    {
        private readonly IUnikofWork _unikofWork;
        public EmpleadosUseCase(IUnikofWork unikofWork)
        {
            _unikofWork = unikofWork;
        }
        public Task<Response<bool>> Create(Empleados discount, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Response<bool>> Delete(int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Response<Empleados>> Get(int id, CancellationToken cancellationToken = default)
        {
            var response = new Response<Empleados>();
            var empleados  = await _unikofWork.Empleados.GetById(id);
            if (empleados != null)
            {
                response.IsSuccess = true;
                response.Message = "Empleado Encontrado";
                response.Data = empleados;
                return response;
            }
            response.IsSuccess = false;
            response.Message = "no Encontrado";
            response.Data = null;
            return response;

        }

        public Task<Response<IEnumerable<Empleados>>> GetAll(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Response<bool>> Update(Empleados discount, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
