using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Interfaces.Persistencia
{
    public interface IUnikofWork:IDisposable
    {
        IUserRespository Users {  get; }
        IEmpleadosRepository Empleados { get; }
        public ICommerceRepository Commerce { get; }

        public ICommerceErrorRepository CommerceError { get; }
    }
}
