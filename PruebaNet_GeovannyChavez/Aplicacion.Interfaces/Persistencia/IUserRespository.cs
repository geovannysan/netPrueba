using Domain;

namespace Aplicacion.Interfaces.Persistencia
{
    public interface IUserRespository:IGeneryRepository<Users>
    {
        Task<Users?> Auth(string username);
    }
}
