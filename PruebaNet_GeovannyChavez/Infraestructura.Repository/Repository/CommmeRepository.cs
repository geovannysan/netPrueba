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
    public class CommmeRepository : ICommerceRepository
    {
        private readonly AdoContex _adoContex;
        public CommmeRepository(AdoContex adoContex)
        {
            _adoContex = adoContex;
        }
        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Commerce>> GetAll()
        {
            using var connection = _adoContex.GetConnectionString();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM commerce";
            var reader = command.ExecuteReader();
            var commerces = new List<Commerce>();
            while (reader.Read())
            {
                commerces.Add(new Commerce
                {
                    Id = (int)reader["id"],
                    Nombre = (string)reader["nombre"],
                    Descripcion = (string)reader["descripcion"],
                    Pc_nomdoc = (int)reader["pc_nomdoc"],
                    Pc_nomcomred = (string)reader["pc_nomcomred"],
                    Pc_processdate = (DateTime)reader["pc_processdate"]
                });
            };
            connection.Close();
            return commerces;
        }

        public Task<Commerce?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Insert(Commerce entity)
        {
            using var connection = _adoContex.GetConnectionString();
            connection.Open();
            var command = connection.CreateCommand();
            if (entity.Pc_nomdoc == 0 || string.IsNullOrEmpty(entity.Pc_nomcomred))
            {
                command.CommandText = "SpcuarantineERROR";
            }
            else
            {
                command.CommandText = "Spcommerce";
            }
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

        public Task<bool> Update(Commerce entity)
        {
            throw new NotImplementedException();
        }
    }
}
