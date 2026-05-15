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
    internal class ClienteDBO
    {
        private static readonly string cadena = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

        public static void InsertarClientes (Clientes cliente)
        {

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                string query = "insert into clientes (num_ced,nombre, apellido, direccion, telefono, observacion) values (@num_ced,@nombre, @apellido, @direccion, @telefono, @observacion )";

                SqlCommand cm = new SqlCommand(query,conn);
                cm.Parameters.AddWithValue("@num_ced",cliente.num_ced);
                cm.Parameters.AddWithValue("@nombre", cliente.nombre);
                cm.Parameters.AddWithValue("@apellido", cliente.apellido);
                cm.Parameters.AddWithValue("@direccion", cliente.direccion);
                cm.Parameters.AddWithValue("@telefono", cliente.telefono);
                cm.Parameters.AddWithValue("@observacion", cliente.observacion);

                conn.Open();
                cm.ExecuteNonQuery();


            }

        }

        public static Clientes BuscarCliente(string cedula)
        {
            Clientes cliente = null;

            using (SqlConnection conm = new SqlConnection(cadena))
            {
                string query = "select * from clientes where num_ced =  @num_ced";

                SqlCommand cm = new SqlCommand(query,conm);
                cm.Parameters.AddWithValue("@num_ced", cedula);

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
                            direccion = reader["direccion"].ToString(),
                            telefono = reader["telefono"].ToString(),
                            estado = (bool)reader["estado"],
                            observacion= reader["observacion"].ToString()
                        };


                    }

                }       
            }

            return cliente;
        }

        public static bool EliminarTotal(Clientes clientes)
        {

            using (SqlConnection conm =  new SqlConnection(cadena))
            {
                string query = "delete from clientes where num_ced = @num_ced";

                SqlCommand cm = new SqlCommand(query, conm);

                cm.Parameters.AddWithValue("@num_ced",clientes.num_ced);

                conm.Open();
              int filasEliminadas=  cm.ExecuteNonQuery();

                return filasEliminadas > 0;

            }
        }

        public static void ModificarCliente(Clientes clientes)
        {
            using (SqlConnection cnm = new SqlConnection(cadena))
            {
                string query = "update clientes "+
                    "set nombre = @nombre,apellido = @apellido,"
                    + "direccion = @direccion,telefono = @telefono,"
                    + "observacion = @observacion"
                    + " where @num_ced = num_ced";


                SqlCommand cmd = new SqlCommand(query, cnm);

                cmd.Parameters.AddWithValue("@num_ced", clientes.num_ced); 
                cmd.Parameters.AddWithValue("@nombre", clientes.nombre);
                cmd.Parameters.AddWithValue("@apellido", clientes.apellido);
                cmd.Parameters.AddWithValue("@direccion", clientes.direccion);
                cmd.Parameters.AddWithValue("@telefono", clientes.telefono);
                cmd.Parameters.AddWithValue("@observacion", clientes.observacion);


                cnm.Open();
                cmd.ExecuteNonQuery();

            }
        }

        public static void EliminarCliente(Clientes clientes)
        {
         
            using (SqlConnection cnm = new SqlConnection(cadena))
            {
                string query = "update clientes " +
                    "set estado= 0, nombre = @nombre,apellido = @apellido,"
                    + "direccion = @direccion,telefono = @telefono,"
                    + "observacion = @observacion"
                    + " where @num_ced = num_ced";


                SqlCommand cmd = new SqlCommand(query, cnm);

                cmd.Parameters.AddWithValue("@num_ced", clientes.num_ced);
                cmd.Parameters.AddWithValue("@nombre", clientes.nombre);
                cmd.Parameters.AddWithValue("@apellido", clientes.apellido);
                cmd.Parameters.AddWithValue("@direccion", clientes.direccion);
                cmd.Parameters.AddWithValue("@telefono", clientes.telefono);
                cmd.Parameters.AddWithValue("@observacion", clientes.observacion);


                cnm.Open();
                cmd.ExecuteNonQuery();

            }


        }

        public static void reinsertarCliente(Clientes clientes)
        {

            using (SqlConnection cnm = new SqlConnection(cadena))
            {
                string query = "update clientes " +
                    "set estado= 1, nombre = @nombre,apellido = @apellido,"
                    + "direccion = @direccion,telefono = @telefono,"
                    + "observacion = @observacion"
                    + " where @num_ced = num_ced";


                SqlCommand cmd = new SqlCommand(query, cnm);

                cmd.Parameters.AddWithValue("@num_ced", clientes.num_ced);
                cmd.Parameters.AddWithValue("@nombre", clientes.nombre);
                cmd.Parameters.AddWithValue("@apellido", clientes.apellido);
                cmd.Parameters.AddWithValue("@direccion", clientes.direccion);
                cmd.Parameters.AddWithValue("@telefono", clientes.telefono);
                cmd.Parameters.AddWithValue("@observacion", clientes.observacion);


                cnm.Open();
                cmd.ExecuteNonQuery();

            }





        }


        public static DataTable cargarFacturaCliente(string ced)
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
        where num_ced like @num_ced + '%' ";

                using (SqlCommand cmd = new SqlCommand(query,conex))
                {
                    cmd.Parameters.AddWithValue("@num_ced",ced);
                    conex.Open();

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    return tabla;

                }

            }
        }

        public static DataTable cargarTotalCliente()
        {
            using (SqlConnection conex = new SqlConnection(cadena))
            {
                string query = "select * from clientes where estado != 0 ";
   //            
                
                conex.Open();
                SqlDataAdapter adaptador = new SqlDataAdapter(query,conex);
                DataTable tabla = new DataTable();

                adaptador.Fill(tabla);
               return tabla;
            }

        }


   //     public static void cargarEstadoCliente()
   //     {
   //         using (SqlConnection conex = new SqlConnection(cadena))
   //         {
   //             // string query = "select * from clientes where estado != 0 ";
   //             string query = @"select 
	  
   //   ,estado_factura.estado AS Deuda
	  //,factura.id_factura AS N° Factura
   //   ,clientes.estado AS control
	  
	  //  from clientes 
   //     inner join factura 
   //     on  clientes.num_ced = factura.num_ced
   //     inner join estado_factura
   //     on estado_factura.id_estado =factura.id_estado 
   //     where clientes.estado != 0";

   //             conex.Open();
   //             SqlDataAdapter adaptador = new SqlDataAdapter(query, conex);
   //             DataTable tabla = new DataTable();

   //             adaptador.Fill(tabla);
   //             return tabla;
   //         }

   //     }

    }
}
