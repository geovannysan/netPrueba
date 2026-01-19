using Aplicacion.Interfaces.Persistencia;
using Infraestructura.Data;
using System.Data;

namespace Infraestructura.Repository.Repository
{
    public class UniofWork : IUnikofWork
    {
        private readonly IDbConnection _connection;
        private IDbTransaction? _transaction;

       
        public IUserRespository Users { get; }
       public IClienteRepository Clientes { get; }
        public IPedidoRepository Pedidos { get; }
        public IPedidoItemRepository PedidoItems { get; }
      public  IProductoRepository Productos { get; }

        public UniofWork(
            AdoContex context,
            IUserRespository userRepository,
            IClienteRepository clienteRepository,
            IPedidoRepository pedidoRepository,
            IPedidoItemRepository pedidoItemRepository,
            IProductoRepository productoRepository)
        {
            _connection = context.GetConnectionString();
            _connection.Open();

            Users = userRepository;
            Clientes = clienteRepository;
            Pedidos = pedidoRepository;
            PedidoItems = pedidoItemRepository;
            Productos = productoRepository;
        }

        public IDbTransaction BeginTransaction()
        {
            _transaction = _connection.BeginTransaction();
            return _transaction;
        }

        public void Commit()
        {
            _transaction?.Commit();
        }

        public void Rollback()
        {
            _transaction?.Rollback();
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _connection?.Dispose();
        }
    }
}
