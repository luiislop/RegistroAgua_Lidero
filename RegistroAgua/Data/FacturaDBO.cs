using DocumentFormat.OpenXml.Office.Word;
using RegistroAgua.Bussines;
using RegistroAgua.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistroAgua.Data
{
    internal class FacturaDBO
    {
        private static readonly string cadena = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

        public static DataTable busquedaFacturaInteligente(string ced)
        {

            using (SqlConnection conex = new SqlConnection(cadena))
            {
                //string query = "select * from factura where num_ced like @num_ced + '%' ";

                string query = @"select 
       factura.id_factura
      ,estado_factura.estado 
      ,factura.num_ced as cliente	       
      ,factura.fecha_emision
      ,factura.fecha_vencimiento
      ,factura.valor
      ,factura.mora
      ,factura.total
      

        from factura 
        inner join estado_factura 
        on factura.id_estado= estado_factura.id_estado
        where factura.factura_Eliminada != 0
        and ( factura.num_ced like @busqueda  
        or CAST  (factura.id_factura AS VARCHAR(10)) like @busqueda 
        or CAST (estado_factura.estado AS VARCHAR(10)) like @busqueda )";

                using (SqlCommand cmd = new SqlCommand(query, conex))
                {
                    cmd.Parameters.AddWithValue("@busqueda", ced + "%");
                    // cmd.Parameters.AddWithValue("@id_factura", ced);
                    //cmd.Parameters.AddWithValue("@id_estado", ced);

                    conex.Open();

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    return tabla;

                }

            }
        }
        public static void PagarMoraFactura(factura fac)
        {

            using (SqlConnection cnm = new SqlConnection(cadena))
            {
                string query = "update factura " +
                    "set id_estado= 4, fecha_emision = @fecha_emision "
                    + " where num_ced = @num_ced "
                    + "and id_factura = @id_factura";


                SqlCommand cmd = new SqlCommand(query, cnm);

                cmd.Parameters.AddWithValue("@num_ced", fac.num_ced);
                cmd.Parameters.AddWithValue("@id_factura", fac.id_factura);
                cmd.Parameters.AddWithValue("@fecha_emision", SqlDbType.DateTime).Value= fac.fecha_emision;


                cnm.Open();
              //  cmd.ExecuteNonQuery();

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    System.Windows.Forms.MessageBox.Show("No se actualizó ninguna fila. Verifica si los datos coinciden.");
                }
            }


        }
               
        public static void EliminarFactura(factura fac)
        {

            using (SqlConnection cnm = new SqlConnection(cadena))
            {
                string query = "update factura " +
                    "set factura_Eliminada= 0"
                    + " where num_ced = @num_ced "
                    + "and id_factura=@id_factura";


                SqlCommand cmd = new SqlCommand(query, cnm);

                cmd.Parameters.AddWithValue("@num_ced", fac.num_ced);
                cmd.Parameters.AddWithValue("@id_factura", fac.id_factura);
                //cmd.Parameters.AddWithValue("@factura_Eliminada", fac.factura_Eliminada);


                cnm.Open();
                cmd.ExecuteNonQuery();

            }


        }

        public static DataTable cargarFacturaCliente(string ced)
        {

            using (SqlConnection conex = new SqlConnection(cadena))
            {
                //string query = "select * from factura where num_ced like @num_ced + '%' ";

                string query = @"select Top 10
       factura.id_factura
      ,estado_factura.estado 
      ,factura.num_ced as cliente	       
      ,factura.fecha_emision
      ,factura.fecha_vencimiento
      ,factura.valor
      ,factura.mora
      ,factura.total
      

        from factura 
        inner join estado_factura 
        on factura.id_estado= estado_factura.id_estado
        where factura.factura_Eliminada != 0
        and num_ced like @num_ced + '%' 
        order by factura.id_factura desc";

                using (SqlCommand cmd = new SqlCommand(query, conex))
                {
                    cmd.Parameters.AddWithValue("@num_ced", ced);
                    conex.Open();

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    return tabla;

                }

            }
        }

        public static int InsertarFactura(factura fac)
        {

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                string query = @"insert into factura (num_ced,fecha_emision, fecha_vencimiento, valor, mora, total,id_estado) 
                values (@num_ced,@fecha_emision, @fecha_vencimiento, @valor, @mora, @total, @id_estado);
                SELECT SCOPE_IDENTITY();";

                SqlCommand cm = new SqlCommand(query, conn);
                cm.Parameters.AddWithValue("@num_ced", fac.num_ced);
                cm.Parameters.AddWithValue("@fecha_emision", fac.fecha_emision);
                cm.Parameters.AddWithValue("@fecha_vencimiento", fac.fecha_vencimiento);
                cm.Parameters.AddWithValue("@valor", fac.valor);
                cm.Parameters.AddWithValue("@mora", fac.mora);
                cm.Parameters.AddWithValue("@total", fac.total);
                cm.Parameters.AddWithValue("@id_estado", fac.id_estado);
                // cm.Parameters.AddWithValue("@factura_Eliminada", fac.factura_Eliminada);


                conn.Open();
                object result = cm.ExecuteScalar();

                // Asegura que el resultado no sea null
                int idGenerado = result != null ? Convert.ToInt32(result) : 0;

                return idGenerado;


            }

        }

        public static Clientes BuscarClienteFactura(string cedula)
        {
            Clientes cliente = null;

            using (SqlConnection conm = new SqlConnection(cadena))
            {
                // factura cl = new factura();
                string query = @"SELECT * FROM clientes
                         WHERE num_ced = @num_ced";

                SqlCommand cm = new SqlCommand(query, conm);
                cm.Parameters.AddWithValue("@num_ced", cedula);
                //  cm.Parameters.AddWithValue("@id_factura", cl.id_factura);

                conm.Open();
                using (SqlDataReader reader = cm.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cliente = new Clientes
                        {

                            num_ced = reader["num_ced"].ToString(),
                            nombre = reader["nombre"].ToString(),
                            apellido = reader["apellido"].ToString(),
                            // direccion = reader["direccion"].ToString(),
                            //telefono = reader["telefono"].ToString(),
                            estado = (bool)reader["estado"],
                            //observacion = reader["observacion"].ToString()
                        };


                    }

                }
            }

            return cliente;


        }

        public static factura BuscarFactura(string cedula, int idFactura)
        {
            factura fac = null;

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                string query = @"SELECT * FROM factura 
                         WHERE num_ced = @num_ced AND id_factura = @id_factura";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@num_ced", cedula);
                cmd.Parameters.AddWithValue("@id_factura", idFactura);

                cn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    fac = new factura
                    {
                        id_factura = (int)reader["id_factura"],
                        num_ced = reader["num_ced"].ToString(),
                        factura_Eliminada = (bool)reader["factura_Eliminada"]
                    };
                }
            }

            return fac;
        }

        public static factura BuscarNumeroFactura()
        {
            factura factura = null;

            using (SqlConnection conm = new SqlConnection(cadena))
            {
                string query = "select max(id_factura) as num_factura from  factura";

                SqlCommand cm = new SqlCommand(query, conm);
                //cm.Parameters.AddWithValue("@num_ced", cedula);

                conm.Open();
                using (SqlDataReader reader = cm.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        factura = new factura();

                        if (!reader.IsDBNull(0))
                        {
                            factura.id_factura = reader.GetInt32(0);
                        }
                        else
                        {
                            factura.id_factura = 0; // o -1 según tu lógica
                        }


                    }

                }
            }

            return factura;
        }

        public static Estadofactura mostarEstados(string estados)
        {
            Estadofactura cliente = null;

            using (SqlConnection conm = new SqlConnection(cadena))
            {
                // factura cl = new factura();
                string query = @"SELECT * FROM estado_factura
                         WHERE estado = @estado";

                SqlCommand cm = new SqlCommand(query, conm);
                cm.Parameters.AddWithValue("@estado", estados);
                // cm.Parameters.AddWithValue("@id_factura", cl.id_factura);

                conm.Open();
                using (SqlDataReader reader = cm.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cliente = new Estadofactura
                        {

                            id_estado = int.Parse(reader["id_estado"].ToString()),
                            estado = reader["estado"].ToString(),
                            //  apellido = reader["apellido"].ToString(),
                            // direccion = reader["direccion"].ToString(),
                            //telefono = reader["telefono"].ToString(),
                            // estado = (bool)reader["estado"],
                            //observacion = reader["observacion"].ToString()
                        };


                    }

                }
            }

            return cliente;


        }

        public static List<string>  Estados()
        {
            List<string> estados = new List<string>();
          

            using (SqlConnection conm = new SqlConnection(cadena))
            {

                string query = @"SELECT estado FROM estado_factura";

                SqlCommand cm = new SqlCommand(query, conm);
                
                conm.Open();
                using (SqlDataReader reader = cm.ExecuteReader())
                {
                    while (reader.Read())
                    {
                       

                        if (!reader.IsDBNull(0))
                        {
                            estados.Add(reader.GetString(0));
                        }
                        


                    }
                }

            }
            return estados;

        }
        public static void InsertarFacturasMensuales()
        {
            DateTime hoy = Metodos.ObtenerHoraEcuador().Date;
            int anio = hoy.Year;
            int mes = hoy.Month;

            DateTime segundoDomingo = Metodos.ObtenerSegundoDomingo(anio, mes);

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                string queryVerificar = @"SELECT COUNT(*) 
                                  FROM factura 
                                  WHERE MONTH(fecha_emision) = @mes 
                                  AND YEAR(fecha_emision) = @anio";

                SqlCommand cmdVerificar = new SqlCommand(queryVerificar, conn);
                cmdVerificar.Parameters.AddWithValue("@mes", mes);
                cmdVerificar.Parameters.AddWithValue("@anio", anio);

                conn.Open();
                int total = (int)cmdVerificar.ExecuteScalar();

                // Insertar facturas si no se han generado este mes
                if (total == 0)
                {
                    string insertar = @"
INSERT INTO factura (num_ced, fecha_emision, fecha_vencimiento, valor, mora, total, id_estado, factura_Eliminada)
SELECT 
    c.num_ced,
    @hoy,
    @fechaVencimiento,
    2.00,
    0.00,
    2.00,
    3, -- 2 = PENDIENTE
    1
FROM clientes c
WHERE c.estado = 1
AND NOT EXISTS (
    SELECT 1 
    FROM factura f 
    WHERE f.num_ced = c.num_ced 
      AND MONTH(f.fecha_emision) = @mes 
      AND YEAR(f.fecha_emision) = @anio
)";

                    SqlCommand cmdInsertar = new SqlCommand(insertar, conn);
                    cmdInsertar.Parameters.AddWithValue("@hoy", hoy);
                    cmdInsertar.Parameters.AddWithValue("@fechaVencimiento", segundoDomingo);
                    cmdInsertar.Parameters.AddWithValue("@mes", mes);
                    cmdInsertar.Parameters.AddWithValue("@anio", anio);
                    int filas = cmdInsertar.ExecuteNonQuery();

                    MessageBox.Show($"Comprobantes generados automáticamente: {filas}","Generar Comprobantes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                 

                }

                // Actualizar a MORA si ya pasó el segundo domingo
                if (hoy > segundoDomingo.Date)
                {
                    string actualizar = @"UPDATE factura 
                    SET id_estado = 1, mora = 1.00, total= 1+valor
                    WHERE id_estado = 3 AND factura_Eliminada = 1 
                    AND fecha_vencimiento < @hoy";

                    SqlCommand cmdActualizar = new SqlCommand(actualizar, conn);
                    cmdActualizar.Parameters.AddWithValue("@hoy", hoy);
                    cmdActualizar.ExecuteNonQuery();

                }


            }
        }
    }
}
