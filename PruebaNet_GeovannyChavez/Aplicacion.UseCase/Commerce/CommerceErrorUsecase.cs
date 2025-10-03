using Aplicacion.Interfaces.Persistencia;
using Aplicacion.Interfaces.UseCase;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.coman;

namespace Aplicacion.UseCase.Commerce
{
    public class CommerceErrorUsecase : ICommenerrorUSecas
    {
        private readonly IUnikofWork _unikofWork;
        public CommerceErrorUsecase(IUnikofWork unikofWork)
        {
            _unikofWork = unikofWork;
        }
        public Task<Response<bool>> Create(CommerError discount, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Response<bool>> Delete(int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Response<CommerError>> Get(int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Response<IEnumerable<CommerError>>> GetAll(CancellationToken cancellationToken = default)
        {
            var response = new Response<IEnumerable<Domain.Entity.CommerError>>();
            try
            {
                var resgistro = await _unikofWork.CommerceError.GetAll();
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
                response.IsSuccess = false;
                response.Message = response.Message + ex.Message;

            }
            return response;
        }

        public Task<Response<bool>> Update(CommerError discount, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
