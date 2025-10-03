using Aplicacion.Interfaces.Persistencia;
using Aplicacion.Interfaces.UseCase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.coman;
using Domain.Entity;
namespace Aplicacion.UseCase.Commerce
{
    public class CommerceUsecase : ICommerUseCase
    {
        private readonly IUnikofWork _commerUseCase;
        public CommerceUsecase(IUnikofWork unikofWork)
        {
            _commerUseCase = unikofWork;
        }
        public async Task<Response<bool>> Create(Domain.Entity.Commerce discount, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();
            try
            {
                var resgistro = await _commerUseCase.Commerce.Insert(discount);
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
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<Response<bool>> CreateAll(IEnumerable<Domain.Entity.Commerce> custom, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();
            try
            {
                foreach (var customer in custom)
                {
                    
                    await _commerUseCase.Commerce.Insert(customer);
                }
                response.IsSuccess = true;
                response.Message = "Registros Guardados";
            }
            catch (Exception ex) { 
                response.IsSuccess = false;
                response.Message = response.Message + ex.Message;

            }
            return response;
        }

        public Task<Response<bool>> Delete(int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Response<Domain.Entity.Commerce>> Get(int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Response<IEnumerable<Domain.Entity.Commerce>>> GetAll(CancellationToken cancellationToken = default)
        {

            var response = new Response<IEnumerable<Domain.Entity.Commerce>>();
            try
            {
                var resgistro = await _commerUseCase.Commerce.GetAll();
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

        public Task<Response<bool>> Update(Domain.Entity.Commerce discount, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
