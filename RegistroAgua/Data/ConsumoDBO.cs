using RegistroAgua.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;


namespace RegistroAgua.Data
{
    internal class ConsumoDBO
    {
        private static readonly string cadena = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

        public static DataTable cargarConsumo()
        {
            using (SqlConnection conex = new SqlConnection(cadena))
            {
                string query = "select * from medidor ";
                //            

                conex.Open();
                SqlDataAdapter adaptador = new SqlDataAdapter(query, conex);
                DataTable tabla = new DataTable();

                adaptador.Fill(tabla);

                //tabla.Columns.Add("Mes",typeof(string));
                //tabla.Columns.Add("Año", typeof(string));
                tabla.Columns.Add("Consumo Mensual", typeof(string));

                foreach (DataRow fila in tabla.Rows)
                {
                    //fila["Mes"] = DateTime.Now.ToString("MMMM", new System.Globalization.CultureInfo("es-ES")); // O consulta real
                    //fila["Año"] = DateTime.Now.Year;
                    fila["Consumo Mensual"] = 0;
                }

                return tabla;
            }

        }

        public static void InsertarConsumo(int num_medidor, int consumo)
        {

            using (SqlConnection conn = new SqlConnection(cadena))
            {

               string mes= DateTime.Now.ToString("MMMM", new System.Globalization.CultureInfo("es-ES"));
                
                string query = @"insert into consumo (num_medidor,mes,consumo_mensual,fecha_lectura, año) 
                values (@num_medidor,@mes, @consumo_mensual,@fecha_lectura, @año);";

                SqlCommand cm = new SqlCommand(query, conn);
                cm.Parameters.AddWithValue("@num_medidor", num_medidor);
                cm.Parameters.AddWithValue("@mes", mes);
                cm.Parameters.AddWithValue("@consumo_mensual", consumo);
                cm.Parameters.AddWithValue("@fecha_lectura", DateTime.Now);
                cm.Parameters.AddWithValue("@año", Convert.ToInt32( DateTime.Now.Year.ToString()));

                // cm.Parameters.AddWithValue("@factura_Eliminada", fac.factura_Eliminada);


                conn.Open();
                object result = cm.ExecuteScalar();

                // Asegura que el resultado no sea null
                int idGenerado = result != null ? Convert.ToInt32(result) : 0;

              

            }

        }

    }

    }
