using Infraestructura.Data;
using Domain;
using Aplicacion.Interfaces.Persistencia;
using System.Reflection.PortableExecutable;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infraestructura.Repository.Repository
{
    public class UserRepository : IUserRespository
    {
        private readonly AdoContex _context;
        public UserRepository(AdoContex context)
        {
            _context = context;
        }

        public  async Task<Users?> Auth(string username)
        {
            Users? users = null;
            using var connecion = _context.GetConnectionString();
            connecion.Open();
            var command = connecion.CreateCommand();
            command.CommandText = "SELECT * FROM Users WHERE Email = @EMAIL";
            var paramas = command.CreateParameter();
            paramas.ParameterName = "@EMAIL";
            paramas.Value = username;
            command.Parameters.Add(paramas);
            var useread = command.ExecuteReader();
            if (useread.Read())
            {
                users = new Users
                {
                    Id = useread.GetInt32(0),
                    Name = useread.GetString(1),
                    Email = useread.GetString(2),
                    PasswordHash=useread.GetString(3),
                    Profile = useread.GetString(5)
                };
            }
            connecion.Close();
            return users;
        }

        public Task<bool> Delete(int id)
        {
            using var connecion = _context.GetConnectionString();
            connecion.Open();
            var command = connecion.CreateCommand();
            command.CommandText = "DELETE FROM Users WHERE Id = @ID";
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@ID";
            parameter.Value = id;
            command.Parameters.Add(parameter);
            command.ExecuteNonQuery();
            return Task.FromResult(true);
        }

        public async Task<IEnumerable<Users>> GetAll()
        {
            var Users = new List<Users>();
            using var connection = _context.GetConnectionString();

            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Users";
            var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt32(0);
                var name = reader.GetString(1);
                var email = reader.GetString(2);
                Users.Add(new Users
                {
                    Id = id,
                    Name = name,
                    Email = email,
                    PasswordHash = reader.GetString(3),
                    Profile = reader.GetString(5)
                    
                });
            }

            connection.Close();
            return Users;
        }

        public Task<Users?> GetById(int id)
        {
            var Users = new Users();
            using var connection = _context.GetConnectionString();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Users WHERE id = @id ";
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@id";
            parameter.Value = id;
            command.Parameters.Add(parameter);
            var reader = command.ExecuteReader();
            if (reader.Read())
            {
                Users.Id = reader.GetInt32(0);
                Users.Name = reader.GetString(1);
                Users.Email = reader.GetString(2);
                Users.Profile = reader.GetString(5);
                connection.Close();
                return Task.FromResult<Users?>(Users);
            }
            return Task.FromResult<Users?>(null);
        }

        public Task<bool> Insert(Users entity)
        {
            using var connection = _context.GetConnectionString();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "INSERT Users (Name,Email,Passwordhash,Tockenversion,Profile,Chatperfliid) VALUES(@name,@email, @passwordhash,@tokenversion,@profile,@chatperfilis)";
            var pararmaters = command.CreateParameter();
            var p1 = command.CreateParameter();
            p1.ParameterName = "@name";
            p1.Value = entity.Name;
            command.Parameters.Add(p1);

            var p2 = command.CreateParameter();
            p2.ParameterName = "@email";
            p2.Value = entity.Email;
            command.Parameters.Add(p2);

            var p3 = command.CreateParameter();
            p3.ParameterName = "@passwordhash";
            p3.Value = entity.PasswordHash;
            command.Parameters.Add(p3);

            var p4 = command.CreateParameter();
            p4.ParameterName = "@tokenversion";
            p4.Value = entity.TockenVersion;
            command.Parameters.Add(p4);

            var p5 = command.CreateParameter();
            p5.ParameterName = "@profile";
            p5.Value = entity.Profile;
            command.Parameters.Add(p5);

            var p6 = command.CreateParameter();
            p6.ParameterName = "@chatperfilis";
            p6.Value = entity.Chatperfliid??"dato completao";
            command.Parameters.Add(p6);
            command.ExecuteNonQuery();
            return Task.FromResult(true);
        }

        public Task<bool> Update(Users entity)
        {
            using var conexion = _context.GetConnectionString();
            conexion.Open();
            var commmad = conexion.CreateCommand();
            commmad.CommandText = "  UPDATE Users  SET Name = @Name, Email = @Email,Profile = @Profile, Chatperfliid = @Chatperfliid   WHERE Id = @Id";
       
            var p1 = commmad.CreateParameter();
            p1.ParameterName = "@Name";
            p1.Value = entity.Name;
            commmad.Parameters.Add(p1);
            var p2 = commmad.CreateParameter();
            p2.ParameterName = "@Email";
            p2.Value = entity.Email;
            commmad.Parameters.Add(p2);
            var p4 = commmad.CreateParameter();
            p4.ParameterName = "@Profile";
            p4.Value = entity.Profile;
            commmad.Parameters.Add(p4);
            var p5 = commmad.CreateParameter();
            p5.ParameterName = "@Chatperfliid";
            p5.Value = entity.Chatperfliid;
            commmad.Parameters.Add(p5);

            var p6 = commmad.CreateParameter();
            p6.ParameterName = "@Id";
            p6.Value = entity.Id;
            commmad.Parameters.Add(p6);
            commmad.ExecuteNonQuery();
            conexion.Close();
            return Task.FromResult(true);
        }
    }
}
