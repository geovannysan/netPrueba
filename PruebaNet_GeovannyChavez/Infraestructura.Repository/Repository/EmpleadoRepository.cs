using Aplicacion.Interfaces.Persistencia;
using Domain;
using Infraestructura.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructura.Repository.Repository
{
    public class EmpleadoRepository : IEmpleadosRepository
    {
        private readonly AdoContex _adoContex;
        public EmpleadoRepository(AdoContex adoContex)
        {
            _adoContex = adoContex;
        }
        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Empleados>> GetAll()
        {
            var empleado = new List<Empleados>();
           using  var conexion=  _adoContex.GetConnectionString();
            conexion.Open();
            var commad = conexion.CreateCommand();
            commad.CommandText = "SELECT * FROM  Empleados";
            var Reader = commad.ExecuteReader();
            while (Reader.Read()) {
                var ID = Reader.GetInt32(0);
                var nombre = Reader.GetString(1);
                var carg = Reader.GetString(2);
                empleado.Add( new Empleados {
                    Id=ID,
                    Name=nombre,
                    Cargo=carg,
                });
                conexion.Close();
                return empleado;
            }
            return empleado;
        }

        public async Task<Empleados?> GetById(int id)
        {
            Empleados? empleado = null;
            using var connexion = _adoContex.GetConnectionString();
            connexion.Open();
            var commad = connexion.CreateCommand();
            commad.CommandText = "Select * FROM Empleados WHERE id = @ID";
            var parametre = commad.CreateParameter();
            parametre.ParameterName = "@ID";
            parametre.Value= id;
            commad.Parameters.Add(parametre);
           var reade=  commad.ExecuteReader();
            if (reade.Read()) // solo lee la primera fila
            {
                empleado = new Empleados
                {
                    Id = reade.GetInt32(0),
                    Name = reade.GetString(1),
                    Cargo = reade.GetString(2)
                };
            }
            connexion.Close();
            return empleado;


        }

        public Task<bool> Insert(Empleados entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Update(Empleados entity)
        {
            throw new NotImplementedException();
        }
    }
}
