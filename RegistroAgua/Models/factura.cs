using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroAgua.Models
{
    internal class factura
    {
        public int id_factura { get; set; }
        public string num_ced { get; set; }
//        public int id_consumo { get; set; }
        public DateTime fecha_emision { get;  set; }
        public DateTime fecha_vencimiento { get; set; }
        public decimal valor { get; set; }
        public decimal mora { get; set; }
        public decimal total { get;  set; }
        public decimal valorTotal { get; set; }
        public int id_estado { get; set; }
        public bool factura_Eliminada { get; set; }


    }
}
