using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
   
    public class Pedido
    {
        public int PedidoId { get; set; }
        public int ClienteId { get; set; } 
        public DateTime FechaPedido { get; set; } = DateTime.UtcNow;
        public string Estado { get; set; } = "PENDIENTE"; 


        public ICollection<PedidoItem> PedidoItems { get; set; } = new List<PedidoItem>();
    }

}
