using Domain.Entity;
using Transversal.coman;

namespace Aplicacion.Interfaces.UseCase
{
    public interface IClienteUseCase
    {
        Task<Response<bool>> Create(Cliente cliente, CancellationToken cancellationToken = default);
        Task<Response<bool>> Update(Cliente cliente, CancellationToken cancellationToken = default);
        Task<Response<bool>> Delete(Guid id, CancellationToken cancellationToken = default);
        Task<Response<Cliente>> Get(Guid id, CancellationToken cancellationToken = default);
        Task<Response<IEnumerable<Cliente>>> GetAll(CancellationToken cancellationToken = default);
    }
}
