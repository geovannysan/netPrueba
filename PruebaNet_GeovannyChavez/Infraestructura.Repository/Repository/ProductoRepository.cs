using Aplicacion.Interfaces.Persistencia;
using Domain;
using Domain.Entity;
using Infraestructura.Data;
using Microsoft.Data.SqlClient;

namespace Infraestructura.Repository.Repository
{
    public class ProductoRepository:IProductoRepository
    {
        private readonly AdoContex _context;

        public ProductoRepository(AdoContex context)
        {
            _context = context;
        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Producto>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<Producto?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Insert(Producto entity)
        {
            using var connection = _context.GetConnectionString();
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Products
                (Nombre, Descripcion, Precio, Stock, CreatedAt)
                VALUES
                ( @Nombre, @Descripcion, @Precio, @Stock, @CreatedAt)
            ";

            command.Parameters.Add(new SqlParameter("@Id", entity.ProductoId));
            command.Parameters.Add(new SqlParameter("@Nombre", entity.Nombre));
            command.Parameters.Add(new SqlParameter("@Descripcion", entity.Descripcion));
            command.Parameters.Add(new SqlParameter("@Precio", entity.Precio));
            command.Parameters.Add(new SqlParameter("@Stock", entity.Stock));
            command.Parameters.Add(new SqlParameter("@CreatedAt", DateTime.UtcNow));

            command.ExecuteNonQuery();
            return Task.FromResult(true);
        }

        public Task<bool> Update(Producto entity)
        {
            throw new NotImplementedException();
        }
    }
}
