using Domain;
using Transversal.coman;

namespace Aplicacion.Interfaces.UseCase
{
    public interface IUserUseCase
    {

        Task<Response<bool>> Create(Users discount, CancellationToken cancellationToken = default);
        Task<Response<bool>> Update(Users discount, CancellationToken cancellationToken = default);
        Task<Response<bool>> Delete(int id, CancellationToken cancellationToken = default);
        Task<Response<Users>> Get(int id, CancellationToken cancellationToken = default);
        Task<Response<IEnumerable<Users>>> GetAll(CancellationToken cancellationToken = default);
        Task<Response<Users>> Auth(string email,string password, CancellationToken cancellationToken = default);

    }
}
