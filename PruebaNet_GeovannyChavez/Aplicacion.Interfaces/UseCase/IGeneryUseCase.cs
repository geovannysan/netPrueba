using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.coman;

namespace Aplicacion.Interfaces.UseCase
{
    public interface IGeneryUseCase<T>
    {
        Task<Response<bool>> Create(T discount, CancellationToken cancellationToken = default);
        Task<Response<bool>> Update(T discount, CancellationToken cancellationToken = default);
        Task<Response<bool>> Delete(int id, CancellationToken cancellationToken = default);
        Task<Response<T>> Get(int id, CancellationToken cancellationToken = default);
        Task<Response<IEnumerable<T>>> GetAll(CancellationToken cancellationToken = default);
    }
}
