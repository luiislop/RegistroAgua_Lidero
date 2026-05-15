using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroAgua.Models
{
    internal class consumo
    {
        public int id_consumo { get; set; }
        public int num_medidor { get; set; }
        public string mes { get; set; }
        public DateTime año { get; set; }


    }
}
