using Domain.Entity;
using Transversal.coman;
namespace Aplicacion.Interfaces.UseCase
{
    public interface ICommerUseCase : IGeneryUseCase<Commerce>
    {
        Task<Response<bool>> CreateAll(IEnumerable<Commerce> custom, CancellationToken cancellationToken = default);
    }
}
