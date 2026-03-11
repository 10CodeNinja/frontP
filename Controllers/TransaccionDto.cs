using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BancoFront.Models
{
    public class TransaccionDto
    {
        public int cuentaId { get; set; }
        public string tipoTransaccion { get; set; }
        public decimal monto { get; set; }
        public string descripcion { get; set; }
    }
}