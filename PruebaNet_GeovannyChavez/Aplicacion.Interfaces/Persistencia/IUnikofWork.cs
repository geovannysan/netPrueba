using System.Data;

namespace Aplicacion.Interfaces.Persistencia
{
    public interface IUnikofWork : IDisposable
    {
        IUserRespository Users { get; }
        IClienteRepository Clientes { get; }
        IPedidoRepository Pedidos { get; }
        IPedidoItemRepository PedidoItems { get; }
        IProductoRepository Productos { get; }

        IDbTransaction BeginTransaction();
        void Commit();
        void Rollback();
    }
}
