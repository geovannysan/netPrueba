using Domain.Entity;
using Transversal.coman;

namespace Aplicacion.Interfaces.UseCase
{
    public interface IProductoUseCase
    {
        Task<Response<bool>> Create(Producto producto, CancellationToken cancellationToken = default);
        Task<Response<bool>> Update(Producto producto, CancellationToken cancellationToken = default);
        Task<Response<bool>> Delete(Guid id, CancellationToken cancellationToken = default);
        Task<Response<Producto>> Get(Guid id, CancellationToken cancellationToken = default);
        Task<Response<IEnumerable<Producto>>> GetAll(CancellationToken cancellationToken = default);
    }
}
