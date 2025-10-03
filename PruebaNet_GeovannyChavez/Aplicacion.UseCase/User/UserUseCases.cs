using Aplicacion.Interfaces.Persistencia;
using Aplicacion.Interfaces.UseCase;
using Domain;
using Transversal.coman;
using BCrypt.Net;
namespace Aplicacion.UseCase.User
{
    public class UserUseCases : IUserUseCase
    {
        private readonly IUnikofWork _unikofWork;

        public  UserUseCases( IUnikofWork unikofWork)
        {
            _unikofWork=unikofWork;
        }

        public async Task<Response<Users>> Auth(string email,string password, CancellationToken cancellationToken = default)
        {
            var response = new Response<Users>();
            try
            {
                var consulta = await _unikofWork.Users.Auth(email);
                if (consulta==null)
                {
                    response.IsSuccess = false;
                    response.Message = "Usuario invalido";
                    response.Data = consulta;

                }else if (BCrypt.Net.BCrypt.Verify(password,consulta.PasswordHash))
                {
                    response.IsSuccess = true;
                    response.Message = "Usuario Autenticado";
                    response.Data = consulta;

                }
                else
                {
                    response.IsSuccess = false;
                    response.Message = "Contraseña Invalidad";
                }
            }
            catch(Exception ex)
            {
                response.IsSuccess = false;
                response.Message = response.Message + ex.Message;
            }
            return response;
        }

        public async Task<Response<bool>> Create(Users discount, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();
            try
            {
                discount.PasswordHash= BCrypt.Net.BCrypt.HashPassword(discount.PasswordHash);
                var resgistro = await _unikofWork.Users.Insert(discount);
                if (resgistro)
                {
                    response.IsSuccess = true;
                    response.Message = "Resgistro exitos";
                }
                else
                {
                    response.IsSuccess = false;

                }


            }
            catch (Exception ex) { 
            response.Message = ex.Message;
            }
            return response;
        }

        public Task<Response<bool>> Delete(int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Response<Users>> Get(int id, CancellationToken cancellationToken = default)
        {
            var response = new Response<Users>();
            try
            {
               
                var resgistro = await _unikofWork.Users.GetById(id);
                if (resgistro!=null)
                {
                    response.IsSuccess = true;
                    response.Message = "Resgistro exitos";
                    response.Data = resgistro;
                }
                else
                {
                    response.IsSuccess = false;

                }


            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<Response<IEnumerable<Users>>> GetAll(CancellationToken cancellationToken = default)
        {

            var response = new Response<IEnumerable<Users>>();
            try
            {

                var resgistro = await _unikofWork.Users.GetAll();
                if (resgistro != null)
                {
                    response.IsSuccess = true;
                    response.Message = "Resgistro exitos";
                    response.Data = resgistro;
                }
                else
                {
                    response.IsSuccess = false;

                }


            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<Response<bool>> Update(Users discount, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();
            try {
                var resgistro = await _unikofWork.Users.GetById(discount.Id);
                if (resgistro != null)
                {
                    var update = await _unikofWork.Users.Update(discount);
                    response.IsSuccess = true;
                    response.Message = "Resgistro actualizado";
                }
                else
                {
                    response.IsSuccess = false;
                    response.Message = "Usuario no encontrado";

                }


            }
            catch (Exception ex)
            {
                response.Message= ex.Message;
            }
            return response;
        }

    }
}
