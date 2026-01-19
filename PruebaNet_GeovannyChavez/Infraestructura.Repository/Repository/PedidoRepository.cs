using Aplicacion.Interfaces.Persistencia;
using Domain.Entity;
using Infraestructura.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Infraestructura.Repository.Repository
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AdoContex _context;

        public PedidoRepository(AdoContex context)
        {
            _context = context;
        }

        public Task<bool> Insert(Pedido entity)
        {
            using var connection = _context.GetConnectionString();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Pedido
                (Id, ClientId, Estado, FechaPedido, Total)
                VALUES
                (@Id, @ClientId, @Estado, @FechaPedido)
            ";

            command.Parameters.Add(new SqlParameter("@Id", entity.PedidoId));
            command.Parameters.Add(new SqlParameter("@ClientId", entity.ClienteId));
            command.Parameters.Add(new SqlParameter("@Estado", entity.Estado));
            command.Parameters.Add(new SqlParameter("@FechaPedido", entity.FechaPedido));

            command.ExecuteNonQuery();
            return Task.FromResult(true);
        }

        public Task<Pedido?> GetById(Guid id)
        {
            Pedido? pedido = null;

            using var connection = _context.GetConnectionString();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, ClientId, Estado, FechaPedido
                FROM Pedido
                WHERE Id = @Id
            ";

            command.Parameters.Add(new SqlParameter("@Id", id));

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                pedido = new Pedido
                {
                    PedidoId = reader.GetInt32(0),
                    ClienteId = reader.GetInt32(1),
                    Estado = reader.GetString(2),
                    FechaPedido = reader.GetDateTime(3)
                };
            }

            return Task.FromResult(pedido);
        }

        public Task<IEnumerable<Pedido>> GetAll()
        {
            var pedidos = new List<Pedido>();

            using var connection = _context.GetConnectionString();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, ClientId, Estado, FechaPedido, Total
                FROM Pedido
            ";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                pedidos.Add(new Pedido
                {
                    PedidoId = reader.GetInt32(0),
                    ClienteId = reader.GetInt32(1),
                    Estado = reader.GetString(2),
                    FechaPedido = reader.GetDateTime(3)
                });
            }

            return Task.FromResult<IEnumerable<Pedido>>(pedidos);
        }

        public Task<bool> InsertCompra(Pedido entity, IDbTransaction transaction)
        {
            var command = transaction.Connection!.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = @"
        INSERT INTO Pedido
        (ClientId, Estado, FechaPedido)
        VALUES
        (@ClientId, @Estado, @FechaPedido)";

            command.Parameters.Add(new SqlParameter("@ClientId", entity.ClienteId));
            command.Parameters.Add(new SqlParameter("@Estado", entity.Estado));
            command.Parameters.Add(new SqlParameter("@FechaPedido", entity.FechaPedido));

            command.ExecuteNonQuery();
            return Task.FromResult(true);
        }


        public Task<bool> Update(Pedido entity)
        {
            using var connection = _context.GetConnectionString();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Pedido
                SET Estado = @Estado,
                WHERE Id = @Id
            ";

            command.Parameters.Add(new SqlParameter("@Estado", entity.Estado));
            command.Parameters.Add(new SqlParameter("@Id", entity.PedidoId));

            command.ExecuteNonQuery();
            return Task.FromResult(true);
        }

        public Task<bool> Delete(Guid id)
        {
            using var connection = _context.GetConnectionString();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Pedido WHERE Id = @Id";
            command.Parameters.Add(new SqlParameter("@Id", id));

            command.ExecuteNonQuery();
            return Task.FromResult(true);
        }

        public Task<Pedido?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }
    }
}
