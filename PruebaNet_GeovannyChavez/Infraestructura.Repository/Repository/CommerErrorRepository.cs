using Aplicacion.Interfaces.Persistencia;
using Domain.Entity;
using Infraestructura.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructura.Repository.Repository
{
    public class CommerErrorRepository : ICommerceErrorRepository
    {
        private readonly AdoContex _context;
        public CommerErrorRepository(AdoContex context)
        {
            _context = context;
        }
        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<CommerError>> GetAll()
        {
            using var connection = _context.GetConnectionString();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM commerce_quarantine";
            var reader = command.ExecuteReader();
            var commerces = new List<CommerError>();
            while (reader.Read())
            {
                commerces.Add(new CommerError
                {
                    Id = (int)reader["id"],
                    Nombre = (string)reader["nombre"],
                    Descripcion = (string)reader["descripcion"],
                    Pc_nomdoc = (string)reader["pc_nomdoc"],
                    Pc_nomcomred = (string)reader["pc_nomcomred"],
                    Pc_processdate = (DateTime)reader["pc_processdate"]
                });
            };
            connection.Close();
            return commerces;
        }

        public Task<CommerError?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Insert(CommerError entity)
        {
            using var connection = _context.GetConnectionString();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SpcuarantineERROR";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@nombre", entity.Nombre));
            command.Parameters.Add(new SqlParameter("@descripcion", entity.Descripcion));
            command.Parameters.Add(new SqlParameter("@pc_processdate", entity.Pc_processdate));
            command.Parameters.Add(new SqlParameter("@pc_nomcomred", entity.Pc_nomcomred));
            command.Parameters.Add(new SqlParameter("@pc_nomdoc", entity.Pc_nomdoc));
            var result = command.ExecuteNonQuery();
            connection.Close();
            return Task.FromResult(result > 0);
        }

        public Task<bool> Update(CommerError entity)
        {
            throw new NotImplementedException();
        }
    }
}
