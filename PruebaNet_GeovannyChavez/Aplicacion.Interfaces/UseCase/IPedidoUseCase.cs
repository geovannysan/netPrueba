using Domain.Entity;
using Transversal.coman;

namespace Aplicacion.Interfaces.UseCase
{
    public interface IPedidoUseCase
    {
        Task<Response<bool>> Create(
            Pedido pedido,
            CancellationToken cancellationToken = default);

        Task<Response<bool>> CrearPedidoCompleto(
            Pedido pedido,
            IEnumerable<PedidoItem> items,
            CancellationToken cancellationToken = default);

        Task<Response<bool>> UpdateEstado(
            Guid pedidoId,
            string estado,
            CancellationToken cancellationToken = default);

        Task<Response<bool>> Delete(
            Guid pedidoId,
            CancellationToken cancellationToken = default);

        Task<Response<Pedido>> Get(
            Guid pedidoId,
            CancellationToken cancellationToken = default);

        Task<Response<IEnumerable<Pedido>>> GetByCliente(
            Guid clienteId,
            CancellationToken cancellationToken = default);
    }
}
