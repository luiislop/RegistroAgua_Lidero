using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroAgua.Models
{
    internal class pago
    {
        public int id_pago { get; set; }
        public int id_factura { get; set; }
        public DateTime fecha { get; set; }
        public float monto { get; set; }
        public string estado { get; set; }
        public float dinero_recibido { get; set; }
        public float cambio { get; set; }


    }
}
