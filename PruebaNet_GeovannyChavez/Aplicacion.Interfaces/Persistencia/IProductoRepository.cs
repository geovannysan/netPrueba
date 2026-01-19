using Domain;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Interfaces.Persistencia
{
    public interface IProductoRepository : IGeneryRepository<Producto>
    {
    }
}
