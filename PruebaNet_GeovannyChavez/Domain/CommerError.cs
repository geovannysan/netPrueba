using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class CommerError
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string? Pc_nomdoc { get; set; }
        public string? Pc_nomcomred { get; set; }
        public DateTime Pc_processdate { get; set; }
    }
}
