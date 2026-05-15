using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistroAgua.Bussines
{
    internal class Metodos
    {
        public static DateTime ObtenerHoraEcuador()
        {
            DateTime fechaUtc = DateTime.UtcNow;

            TimeZoneInfo zonaEcuador = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");

            DateTime fechaEcuador = TimeZoneInfo.ConvertTimeFromUtc(fechaUtc, zonaEcuador);

            //return fechaEcuador.ToString("yyyy-MM-dd   HH:mm:ss"); // o cualquier formato
            return TimeZoneInfo.ConvertTimeFromUtc(fechaUtc, zonaEcuador);
        }


        public static string VerificarVencimiento()
        {
            // Obtener la fecha actual (por ejemplo, hora de Ecuador)
            DateTime fechaActual = DateTime.UtcNow;
            TimeZoneInfo zonaEcuador = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            fechaActual = TimeZoneInfo.ConvertTimeFromUtc(fechaActual, zonaEcuador);

            // Crear fecha de vencimiento (día 30 del mes actual)
            DateTime fechaVencimiento = new DateTime(fechaActual.Year, fechaActual.Month + 1, fechaActual.Day);

            return fechaVencimiento.ToString("yyyy-MM-dd HH:mm:ss"); ;

        }

      

        public static DateTime ObtenerSegundoDomingo(int año, int mes)
        {
            int domingosEncontrados = 0;
            for (int dia = 1; dia <= 15; dia++)
            {
                DateTime fecha = new DateTime(año, mes, dia);
                if (fecha.DayOfWeek == DayOfWeek.Sunday)
                {
                    domingosEncontrados++;
                    if (domingosEncontrados == 2)
                    {
                        return fecha;
                    }
                }
            }

            // Si no hay dos domingos en los primeros 15 días (caso raro), devolver el último domingo encontrado
            return new DateTime(año, mes, 15); // seguridad
        }

        public static bool TieneMora()
        {
            DateTime fechaActual = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time")
            );

            DateTime segundoDomingo = ObtenerSegundoDomingo(fechaActual.Year, fechaActual.Month);

            return fechaActual.Date > segundoDomingo.Date;
        }



        public static decimal calcularTotal(decimal valor, decimal mora)
        {
            decimal total;
            if (mora == 0)
            {
                total = valor;
            }
            else
            {
                total = valor + mora;
            }

            return total;
        }


        public static decimal cashCambio(decimal cash, decimal total)
        {
            decimal cambio;

            if (total > 0 )
            {

                cambio = cash - total;

            }
            else
            {
                MessageBox.Show("El dinero efectivo no debe ser menor al total");
                cambio = 0;

            }
            return cambio;

        }
    


    }
}
