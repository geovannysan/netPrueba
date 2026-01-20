using Aplicacion.Interfaces.Persistencia;
using Domain.Entity;
using Infraestructura.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Infraestructura.Repository.Repository
{
    public class PedidoItemRepository :IPedidoItemRepository
    {
        private readonly AdoContex _context;

        public PedidoItemRepository(AdoContex context)
        {
            _context = context;
        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PedidoItem>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<PedidoItem?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Insert(PedidoItem entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> InsertCompra(PedidoItem entity, IDbTransaction transaction)
        {
            var command = transaction.Connection!.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = @"
                INSERT INTO PedidoItem
                (Id, PedidoId, ProductoId, Cantidad, PrecioUnitario)
                VALUES
                (@Id, @PedidoId, @ProductoId, @Cantidad, @PrecioUnitario)
            ";

            command.Parameters.Add(new SqlParameter("@Id", entity.PedidoItemId));
            command.Parameters.Add(new SqlParameter("@PedidoId", entity.PedidoId));
            command.Parameters.Add(new SqlParameter("@ProductoId", entity.ProductoId));
            command.Parameters.Add(new SqlParameter("@Cantidad", entity.Cantidad));
            command.Parameters.Add(new SqlParameter("@PrecioUnitario", entity.PrecioUnitario));

            command.ExecuteNonQuery();
            return Task.FromResult(true);
        }

        public Task<bool> Update(PedidoItem entity)
        {
            throw new NotImplementedException();
        }
    }
}
