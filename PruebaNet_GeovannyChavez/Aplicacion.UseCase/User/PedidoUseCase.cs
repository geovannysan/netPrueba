using Aplicacion.Interfaces.Persistencia;
using Aplicacion.Interfaces.UseCase;
using Domain.Entity;
using Transversal.coman;

namespace Aplicacion.UseCase.Pedido
{
    public class PedidoUseCase : IPedidoUseCase
    {
       
        private readonly IUnikofWork _unitOfWork;

        public PedidoUseCase(IUnikofWork unikofWork)
        {
            _unitOfWork = unikofWork;
        }

        public async Task<Response<bool>> CrearPedidoCompleto(
    Domain.Entity.Pedido pedido,
    IEnumerable<PedidoItem> items,
    CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();

            var transaction = _unitOfWork.BeginTransaction();

            try
            {
                await _unitOfWork.Pedidos.InsertCompra(pedido, transaction);

                foreach (var item in items)
                {
                    await _unitOfWork.PedidoItems.InsertCompra(item, transaction);
                }

                _unitOfWork.Commit();

                response.IsSuccess = true;
                response.Message = "Pedido creado correctamente";
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                response.IsSuccess = false;
                response.Message = ex.Message;
            }

            return response;
        }


        public Task<Response<bool>> Create(Domain.Entity.Pedido pedido, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Response<bool>> Delete(Guid pedidoId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Response<Domain.Entity.Pedido>> Get(Guid pedidoId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Response<IEnumerable<Domain.Entity.Pedido>>> GetByCliente(Guid clienteId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Response<bool>> UpdateEstado(Guid pedidoId, string estado, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
