using Aplicacion.Interfaces.Persistencia;
using Domain;
using Domain.Entity;
using Infraestructura.Data;
using Microsoft.Data.SqlClient;

namespace Infraestructura.Repository.Repository
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AdoContex _context;

        public ClienteRepository(AdoContex context)
        {
            _context = context;
        }

        public Task<bool> Insert(Cliente entity)
        {
            using var connection = _context.GetConnectionString();
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Clients
                ( UserId, Nombre, Apellido, Documento, Telefono, Email, Activo, CreatedAt, UpdatedAt)
                VALUES
                ( @UserId, @Nombre, @Apellido, @Documento, @Telefono, @Email, @Activo, @CreatedAt, @UpdatedAt)
            ";

            command.Parameters.Add(new SqlParameter("@UserId", (object?)entity.UserId ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter("@Nombre", entity.Nombre));
            command.Parameters.Add(new SqlParameter("@Apellido", entity.Apellido));
            command.Parameters.Add(new SqlParameter("@Documento", entity.Documento));
            command.Parameters.Add(new SqlParameter("@Telefono", entity.Telefono));
            command.Parameters.Add(new SqlParameter("@Email", entity.Email));
            command.Parameters.Add(new SqlParameter("@Activo", entity.Activo));
            command.Parameters.Add(new SqlParameter("@CreatedAt", entity.CreatedAt));
            command.Parameters.Add(new SqlParameter("@UpdatedAt", entity.UpdatedAt));

            command.ExecuteNonQuery();
            return Task.FromResult(true);
        }

        public Task<IEnumerable<Cliente>> GetAll()
        {
            var clientes = new List<Cliente>();
            using var connection = _context.GetConnectionString();
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Clients";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                clientes.Add(new Cliente
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.IsDBNull(1) ? null : reader.GetInt32(1),
                    Nombre = reader.GetString(2),
                    Apellido = reader.GetString(3),
                    Documento = reader.GetString(4),
                    Telefono = reader.GetString(5),
                    Email = reader.GetString(6),
                    Activo = reader.GetBoolean(7),
                    CreatedAt = reader.GetDateTime(8),
                    UpdatedAt = reader.GetDateTime(9)
                });
            }

            return Task.FromResult<IEnumerable<Cliente>>(clientes);
        }

        public Task<Cliente?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Update(Cliente entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }
    }
}
