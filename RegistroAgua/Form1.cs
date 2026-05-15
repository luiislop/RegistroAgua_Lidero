using RegistroAgua.Bussines;
using RegistroAgua.Data;
using RegistroAgua.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistroAgua
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //Factura

        private void eliminarFactura()
        {
            
            try
            {          
                factura cl = new factura
                {
                    num_ced = txt_cedulaFactura.Text,
                    id_factura = int.Parse(lbl_numFactura.Text),
                   // id_estado = int.Parse(numeroFac)
                    factura_Eliminada = true


                };

                // DialogResult resultado = MessageBox.Show($"¿Esta seguro de Actualizar Datos del Cliente: {cl.num_ced}" + " \r\n" + cl.apellido + " " + cl.nombre + " Actualizado", "Actulizar Cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                string ced = txt_cedulaFactura.Text;
                Clientes cliente = FacturaDBO.BuscarClienteFactura(ced);

                if (cl.factura_Eliminada == true && cliente != null)
                {

                    DialogResult resutlado = MessageBox.Show($"¿Esta seguro de Eliminar la factura del Cliente : {cl.num_ced}" + "?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (resutlado == DialogResult.Yes)
                    {
                        FacturaDBO.EliminarFactura(cl);
                        MessageBox.Show($"Cliente: {cl.num_ced}" + " - " + txt_nombreFactura.Text + "\r\n" + " ELIMINADO", " ADVERTENCIA", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        limpiarTxtFacturas();
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error al eliminar: " + ex.Message);


            }
        }
        private void buscarClienteFactura()
        {
            string ced = txt_cedulaFactura.Text;

            Clientes cliente = FacturaDBO.BuscarClienteFactura(ced);


            if (cliente != null && cliente.estado == true)
            {
                txt_nombreFactura.Text = cliente.apellido +" "+ cliente.nombre;
                //  txt_apellidoFactura.Text = cliente.nombre;
                //txt_Nombre.Text = cliente.nombre;
                //txt_Apellido.Text = cliente.apellido;
                //txt_Direcion.Text = cliente.direccion;
                //txt_Telefono.Text = cliente.telefono;
                //txt_observacion.Text = cliente.observacion;
                //MessageBox.Show(cliente.ToString());

            }
            else
            {
                MessageBox.Show("CLIENTE NO EXITE","Cliente",MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                limpiarTxtFacturas();
               // dtgv_facturas.Columns.Clear();

            }
        }

        private void buscarNumeroFactura()
        {
            string ced = lbl_numFactura.Text;

            factura fac = FacturaDBO.BuscarNumeroFactura();

            if (fac != null )
            {
                int numfac = fac.id_factura + 1;
                lbl_numFactura.Text = numfac.ToString("D6");

                //txt_Nombre.Text = cliente.nombre;
                //txt_Apellido.Text = cliente.apellido;
                //txt_Direcion.Text = cliente.direccion;
                //txt_Telefono.Text = cliente.telefono;
                //txt_observacion.Text = cliente.observacion;

            }
            else
            {
                lbl_numFactura.Text = "000001" ;


            }
        }

        private void guardarFactura()
        {
            try
            {
                
                Estadofactura resultado = FacturaDBO.mostarEstados(lbl_estadoFactura.Text);
                //MessageBox.Show(resultado.ToString());
                if (resultado.estado.ToString() == "MORA")
                {
                    factura cl = new factura
                    {
                        num_ced = txt_cedulaFactura.Text,
                        fecha_emision = DateTime.Parse(txt_FechaActual.Text),
                        fecha_vencimiento = DateTime.Parse(txt_FechaVencimiento.Text),
                        valor = decimal.Parse(txt_valor.Text),
                        mora = decimal.Parse(txt_mora.Text),
                        total = decimal.Parse(txt_total.Text),
                        id_estado = resultado.id_estado
                    };

                    int idGenerado = FacturaDBO.InsertarFactura(cl);
                    cl.id_factura = idGenerado;
                    MessageBox.Show(" FACTURA GENERADA ", "Pago Factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    decimal efectivo = decimal.Parse(txt_Cash.Text);
                    decimal cambio = decimal.Parse(txt_cambio.Text);
                    string stado = lbl_estadoFactura.Text;

                    GeneradorPDF.GenerarPDF(cl, efectivo, cambio, stado);

                    string rutaPDF = $@"C:\FacturasPDF\Factura_{cl.id_factura:D6}.pdf";

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = rutaPDF,
                        UseShellExecute = true
                    });

                }
                else
                {
                    factura cl = new factura
                    {
                        num_ced = txt_cedulaFactura.Text,
                        fecha_emision = DateTime.Parse(txt_FechaActual.Text),
                        fecha_vencimiento = DateTime.Parse(txt_FechaVencimiento.Text),
                        valor = decimal.Parse(txt_valor.Text),
                        mora = decimal.Parse(txt_mora.Text),
                        total = decimal.Parse(txt_total.Text),
                        id_estado = 4
                    };

                    int idGenerado = FacturaDBO.InsertarFactura(cl);
                    cl.id_factura = idGenerado;
                    MessageBox.Show(" FACTURA GENERADA ","Pago Factura",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);

                    decimal efectivo = decimal.Parse(txt_Cash.Text);
                    decimal cambio = decimal.Parse(txt_cambio.Text);
                    string stado = lbl_estadoFactura.Text;

                    GeneradorPDF.GenerarPDF(cl, efectivo, cambio, stado);

                    string rutaPDF = $@"C:\FacturasPDF\Factura_{cl.id_factura:D6}.pdf";

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = rutaPDF,
                        UseShellExecute = true
                    });

                }



            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);

            }


        }


        private void pagarMoraFactura()
        {
            try
            {


                factura cl = new factura
                {
                    num_ced = txt_cedulaFactura.Text,
                    id_factura = int.Parse(lbl_numFactura.Text),
                    // id_estado = int.Parse(numeroFac)
                    id_estado = 1,
                    // id_estado = 4
                    fecha_emision = DateTime.Parse(txt_FechaActual.Text),
                    fecha_vencimiento = DateTime.Parse(txt_FechaVencimiento.Text),
                    valor = decimal.Parse(txt_valor.Text),
                    mora = decimal.Parse(txt_mora.Text),
                    total = decimal.Parse(txt_total.Text),
                };
                MessageBox.Show("Fecha de emisión a guardar: " + cl.fecha_emision.ToString("yyyy-MM-dd HH:mm:ss"));


                FacturaDBO.PagarMoraFactura(cl);
                MessageBox.Show(" FACTURA PAGADA ","Pago Factura",MessageBoxButtons.OK,MessageBoxIcon.Information);


                decimal efectivo = decimal.Parse(txt_Cash.Text);
                decimal cambio = decimal.Parse(txt_cambio.Text);
                string stado = lbl_estadoFactura.Text;

                GeneradorPDF.GenerarPDF(cl, efectivo, cambio, stado);

                string rutaPDF = $@"C:\FacturasPDF\Factura_{cl.id_factura:D6}.pdf";

                Process.Start(new ProcessStartInfo
                {
                    FileName = rutaPDF,
                    UseShellExecute = true
                });


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al pagar: Revise que los campos no se encuentren vacios \n" + ex.Message,"Error al Facturar",MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }

        

        //Cliente
        private void modificar()
        {
            try
            {
                Clientes cl = new Clientes
                {
                    num_ced = txt_Ced.Text,
                    nombre = txt_Nombre.Text,
                    apellido = txt_Apellido.Text,
                    direccion = txt_Direcion.Text,
                    telefono = txt_Telefono.Text,
                    observacion = txt_observacion.Text


                };

                // DialogResult resultado = MessageBox.Show($"¿Esta seguro de Actualizar Datos del Cliente: {cl.num_ced}" + " \r\n" + cl.apellido + " " + cl.nombre + " Actualizado", "Actulizar Cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);


                // if (resultado== DialogResult.Yes)
                //{
                ClienteDBO.ModificarCliente(cl);
                MessageBox.Show($"Cliente: {cl.num_ced}" + " - " + cl.apellido + " " + cl.nombre + " Actualizado", "Actulizar Cliente", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                //}
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error al Actulizar: " + ex.Message);

            }
        }

        private void eliminarClienteTotal()
        {
            try
            {


                if (string.IsNullOrWhiteSpace(txt_Ced.Text))
                {
                    MessageBox.Show("Ingrese cedula del cliente a eliminar");
                    return;

                }
                else
                {
                    Clientes cl = new Clientes();
                    cl.num_ced = txt_Ced.Text;

                    DialogResult confrimacion = MessageBox.Show($"¿Está seguro de eliminar al cliente: {cl.num_ced}" + " - " + txt_Apellido.Text + " " + txt_Nombre.Text, "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (confrimacion == DialogResult.Yes)
                    {
                        bool clienteEliminado = ClienteDBO.EliminarTotal(cl);

                        if (clienteEliminado)
                        {
                            MessageBox.Show($"Cliente: {cl.num_ced}" + " - " + txt_Apellido.Text + " " + txt_Nombre.Text + "\r\n" + " ELIMINADO", " ADVERTENCIA", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            limpiarTxt();
                        }


                    }


                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);


            }
        }

        private void eliminarCliente()
        {
            try
            {
                Clientes cl = new Clientes
                {
                    num_ced = txt_Ced.Text,
                    nombre = txt_Nombre.Text,
                    apellido = txt_Apellido.Text,
                    direccion = txt_Direcion.Text,
                    telefono = txt_Telefono.Text,
                    observacion = txt_observacion.Text


                };

                // DialogResult resultado = MessageBox.Show($"¿Esta seguro de Actualizar Datos del Cliente: {cl.num_ced}" + " \r\n" + cl.apellido + " " + cl.nombre + " Actualizado", "Actulizar Cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                string ced = txt_Ced.Text;
                Clientes cliente = ClienteDBO.BuscarCliente(ced);

                if (cliente.estado == true && cliente != null)
                {

                    DialogResult resutlado = MessageBox.Show($"¿Esta seguro de Eliminar al Cliente : {cl.num_ced}" + " - " + cl.apellido + " " + cl.nombre + "?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (resutlado == DialogResult.Yes)
                    {
                        ClienteDBO.EliminarCliente(cl);
                        MessageBox.Show($"Cliente: {cl.num_ced}" + " - " + txt_Apellido.Text + " " + txt_Nombre.Text + "\r\n" + " ELIMINADO", " ADVERTENCIA", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        limpiarTxt();
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error al eliminar: " + ex.Message);


            }
        }

        private void guardarCliente()
        {
            try
            {


                Clientes cl = new Clientes
                {
                    num_ced = txt_Ced.Text.ToUpper(),
                    nombre = txt_Nombre.Text.ToUpper(),
                    apellido = txt_Apellido.Text.ToUpper(),
                    direccion = txt_Direcion.Text.ToUpper(),
                    telefono = txt_Telefono.Text.ToUpper(),
                    observacion = txt_observacion.Text.ToUpper()
                };

                Clientes clientesExiste = ClienteDBO.BuscarCliente(cl.num_ced);

                if (clientesExiste is null)
                {
                    ClienteDBO.InsertarClientes(cl);
                    MessageBox.Show("Cliente: " + cl.nombre + " " + cl.apellido + "\r\n" + "Guardado con exito");
                    bloquearTxt();
                }
                else if (clientesExiste.estado is false)
                {
                    ClienteDBO.reinsertarCliente(cl);
                    MessageBox.Show("Cliente: " + cl.nombre + " " + cl.apellido + "\r\n" + "Guardado con exito");
                    bloquearTxt();
                }
                else
                {
                    DialogResult resultado = MessageBox.Show("Cliente: " + cl.nombre + " " + cl.apellido + " Ya existe" + "\r\n" + "¿Desea Actualizarlo?", "Guardar Cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (resultado == DialogResult.Yes)
                    {
                        modificar();
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);

            }


        }

        private void buscarCliente()
        {
            string ced = txt_Ced.Text;

            Clientes cliente = ClienteDBO.BuscarCliente(ced);

            if (cliente != null && cliente.estado == true)
            {

                txt_Nombre.Text = cliente.nombre;
                txt_Apellido.Text = cliente.apellido;
                txt_Direcion.Text = cliente.direccion;
                txt_Telefono.Text = cliente.telefono;
                txt_observacion.Text = cliente.observacion;

            }
            else
            {
                MessageBox.Show("Cliente NO econtrado o INEXISTENTE");
                limpiarTxt();
                dtgv_datos.Columns.Clear();

            }
        }

       

        //CONTROL FECHAS CON MORA
        public static string ObtenerFechaVencimientoFormateada()
        {
            // Obtener fecha actual de Ecuador
            DateTime fechaActual = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time")
            );

            // Obtener segundo domingo del mes actual
            DateTime segundoDomingo = Metodos.ObtenerSegundoDomingo(fechaActual.Year, fechaActual.Month);

            // Devolverlo como string formateado
            return segundoDomingo.ToString("dd/MM/yyyy");
        }
        public void EstadoMora()
        {
            if (Metodos.TieneMora())
            {
                lbl_estadoFactura.Text = "MORA";
                lbl_estadoFactura.ForeColor = Color.Red;
                cb_EstadoFactura.Items.Add("MORA");

                txt_mora.Text = "1,00"; // o lo que aplique
            }
            else
            {
                lbl_estadoFactura.Text = "SIN DEUDA";
                lbl_estadoFactura.ForeColor = Color.Green;
                cb_EstadoFactura.Items.Insert(0,"SIN DEUDA");
                txt_mora.Text = "0,00";
            }
        }

        
        //Controles

        private void cargarEstados()
        {
            cb_EstadoFactura.Items.Clear();

            List<string> estados = FacturaDBO.Estados(); // Reemplaza 'TuClase' con el nombre real

            foreach (var estado in estados)
            {
                cb_EstadoFactura.Items.Add(estado);
            }

            if (cb_EstadoFactura.Items.Count > 0)
            {
                cb_EstadoFactura.SelectedIndex = 0; // para mostrar el primer estado automáticamente
            }
        }

        private void cargarFacturas()
        {
            try
            {
                FacturaDBO.InsertarFacturasMensuales();
                MessageBox.Show("Proceso completado correctamente.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar el proceso Cargar Facturas: " + ex.Message);
            }
        }

        private void calcularTotal()
        {
            if (decimal.TryParse(txt_valor.Text, out decimal valor) &&
                    decimal.TryParse(txt_mora.Text, out decimal mora))
            {
                if (mora >= 0)
                {
                    txt_total.Text = Metodos.calcularTotal(valor, mora).ToString();
                }
            }
            else
            {
                // MessageBox.Show("Ingrese valores numéricos válidos en 'valor' y 'mora'");
                txt_total.Text = "";
                txt_valor.Text = "";

            }
        }

        private void calcularCambio()
        {

            if (decimal.TryParse(txt_Cash.Text, out decimal cash) &&
                    decimal.TryParse(txt_total.Text, out decimal total))
            {
                if (total != 0)
                {
                    txt_cambio.Text = Metodos.cashCambio(cash, total).ToString();
                }
            }
            else
            {
                //MessageBox.Show("Ingrese valores válidos en 'valor' o 'mora'");
                txt_cambio.Text = "";
                txt_Cash.Text = "";
            }
        }               

        private void bloquearTxt()
        {
            txt_Nombre.Enabled = false;
            txt_Apellido.Enabled = false;
            txt_Direcion.Enabled = false;
            txt_Telefono.Enabled = false;
            txt_observacion.Enabled = false;

        }

        private void limpiarTxt()
        {
            txt_Ced.Clear();
            txt_Nombre.Clear();
            txt_Apellido.Clear();
            txt_Direcion.Clear();
            txt_Telefono.Clear();
            txt_observacion.Clear();

        }
        private void limpiarTxtFacturas()
        {
            //txt_cedulaFactura.Clear();
            //txt_nombreFactura.Clear();
            txt_valor.Clear();
            txt_mora.Text="0";
            txt_total.Clear();
            txt_cambio.Clear();
            txt_Cash.Clear();
            txt_FechaActual.Text = Metodos.ObtenerHoraEcuador().ToString();
            txt_FechaVencimiento.Text = ObtenerFechaVencimientoFormateada();
            EstadoMora();
            buscarNumeroFactura();
           // dtgv_facturas.Columns.Clear();            
            dtgv_facturas.DataSource = FacturaDBO.cargarFacturaCliente(txt_cedulaFactura.Text);

        }

        private void habilitarTxt()
        {
            txt_Nombre.Enabled = true;
            txt_Apellido.Enabled = true;
            txt_Direcion.Enabled = true;
            txt_Telefono.Enabled = true;
            txt_observacion.Enabled = true;

        }

        private void clienteF()
        {
            string cedula = txt_cedulaFactura.Text.Trim();

            // Solo buscar si hay al menos 5 caracteres para evitar muchas consultas
            if (cedula.Length >= 5)
            {
                Clientes cliente = FacturaDBO.BuscarClienteFactura(cedula);

                if (cliente != null)
                {
                    txt_nombreFactura.Text = cliente.nombre+" "+ cliente.apellido;
                    //txt_Apellido.Text = cliente.apellido;
                    // txt_Direccion.Text = cliente.direccion;
                    // etc.
                }
                else
                {
                    txt_nombreFactura.Text = "";
                    //txt_nombreFactura.Text = "";
                    // txt_Direccion.Text = "";
                }
            }
            else
            {
                // Vaciar campos si se borra el texto
                txt_nombreFactura.Text = "";
                //txt_nombreFactura.Text = "";
                //txt_Direccion.Text = "";
            }
        }




        //Botones
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dtgv_facturas.DataSource = FacturaDBO.cargarFacturaCliente(txt_cedulaFactura.Text);
            //buscarClienteFactura();
            txt_busquedaInteligente.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txt_Ced.Text == "" )
            {
                MessageBox.Show("Ingrese la cédula del Cliente","Error al guardar",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            }
            else
            {
                guardarCliente();
                bloquearTxt();

            }
               

        }

        private void btn_nuevoCliente_Click(object sender, EventArgs e)
        {
            limpiarTxt();
            habilitarTxt();
            dtgv_datos.Columns.Clear();

        }

        private void btn_BuscarCliente_Click(object sender, EventArgs e)
        {

            bloquearTxt();
            buscarCliente();
        }

        private void btn_eliminarCliente_Click(object sender, EventArgs e)
        {
            if (txt_Ced.Text == "")
            {
                MessageBox.Show("Seleccione Cliente a Eliminar", "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                bloquearTxt();
                buscarCliente();
                eliminarCliente();
                dtgv_datos.Columns.Clear();

            }
        }

        private void btn_Actualizar_Click(object sender, EventArgs e)
        {
            buscarCliente();
            habilitarTxt();


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.txt_Ced.TextChanged += new System.EventHandler(this.txtBuscarCedula_TextChanged);
           
            dtgv_datos.CellDoubleClick += dataGridView1_CellDoubleClick;
            dtgv_facturas.CellDoubleClick += dataGridView1_CellDoubleClick;

            txt_FechaActual.Text = Metodos.ObtenerHoraEcuador().ToString();
            txt_FechaVencimiento.Text = ObtenerFechaVencimientoFormateada();

            buscarNumeroFactura();
            EstadoMora();

           
            

            this.txt_total.TextChanged += new System.EventHandler(this.txtvalortotalChanged);
            this.txt_cambio.TextChanged += new System.EventHandler(this.txtvalorcambiochanged);

            this.txt_cedulaFactura.TextChanged += new System.EventHandler(this.txt_cedulaFactura_TextChanged);



            cargarFacturas();


            cargarEstados();



        }

        private void txtBuscarCedula_TextChanged(object sender, EventArgs e)
        {
            label21.Text = " Detalles Facturas Cliente ";
            btn_importar.Visible = false;
            dtgv_datos.Columns.Clear();
            dtgv_datos.DataSource = ClienteDBO.cargarFacturaCliente(txt_Ced.Text);
        }

        private void btn_listaClientes_Click(object sender, EventArgs e)
        {
            btn_importar.Visible = true;
            label21.Text = " Lista de Clientes ";
            dtgv_datos.Columns.Clear();
            dtgv_datos.DataSource = ClienteDBO.cargarTotalCliente();
        }

        private void btn_importar_Click(object sender, EventArgs e)
        {
            ExportarExcel exl = new ExportarExcel();
            SaveFileDialog guardar = new SaveFileDialog();
            guardar.Filter = "Excel files (*.xlsx)|*.xlsx";
            guardar.Title = "Guardar como archivo Excel";
            guardar.FileName = "Clientes.xlsx";

            if (guardar.ShowDialog() == DialogResult.OK)
            {

                exl.ExportarDataGridViewAExcel(dtgv_datos, guardar.FileName);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

            
            if (e.RowIndex < 0 || dtgv_datos.Rows[e.RowIndex].IsNewRow)
                return;

            var fila = dtgv_datos.Rows[e.RowIndex];

            // Intenta DataRowView primero
            if (fila.DataBoundItem is DataRowView drv)
            {
                txt_Ced.Text = drv["num_ced"]?.ToString();
                txt_cedulaFactura.Text = drv["num_ced"]?.ToString();
                txt_nombreFactura.Text = drv["nombre"]?.ToString()+" "+ drv["apellido"]?.ToString();

                txt_Nombre.Text = drv["nombre"]?.ToString();
                txt_Apellido.Text = drv["apellido"]?.ToString();
                txt_Direcion.Text = drv["direccion"]?.ToString();
                txt_Telefono.Text = drv["telefono"]?.ToString();
                txt_observacion.Text = drv["observacion"]?.ToString();
                    drv["estado"]?.ToString();
                }
            else
            {
                txt_Ced.Text = fila.Cells[0].Value?.ToString();
                txt_cedulaFactura.Text = fila.Cells[0].Value?.ToString();

                txt_Nombre.Text = fila.Cells[1].Value?.ToString();
                txt_Apellido.Text = fila.Cells[2].Value?.ToString();
                txt_Direcion.Text = fila.Cells[3].Value?.ToString();
                txt_Telefono.Text = fila.Cells[4].Value?.ToString();
                txt_observacion.Text = fila.Cells[5].Value?.ToString();
                    fila.Cells[6].Value?.ToString();
                    

                }

            }
            catch (Exception )
            {

                //MessageBox.Show("Selección Inválida"+"\r\n"+"Seleccione la cédula");
                //MessageBox.Show(ex.Message);
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            limpiarTxtFacturas();
            txt_cedulaFactura.Clear();
            txt_nombreFactura.Clear();
        }

        private void txtvalortotalChanged(object sender, EventArgs e)
        {
           // calcularTotal();
        }

        private void txt_cedulaFactura_TextChanged(object sender, EventArgs e)
        {
            dtgv_facturas.Columns.Clear();
            clienteF();
            dtgv_facturas.DataSource = FacturaDBO.cargarFacturaCliente(txt_cedulaFactura.Text);
            //    buscarClienteFactura();

           // DataTable tablaCompleta = FacturaDBO.cargarFacturaCliente(txt_cedulaFactura.Text); // todos los datos
           // DataTable primerasFilas = tablaCompleta.AsEnumerable().Take(10).CopyToDataTable();

           // dtgv_facturas.DataSource = primerasFilas;

        }

        private void txtvalortotalchanged2(object sender, EventArgs e)
        {
            
        }

        private void txtvalorcambiochanged(object sender, EventArgs e)
        {
            calcularCambio();
        }

        private void txtvalorchanged(object sender, EventArgs e)
        {
            calcularTotal();
            calcularCambio();
        }

        private void btn_pagar_Click(object sender, EventArgs e)
        {
            //if (decimal.Parse(txt_cambio.Text) >= 0 )
            //{
            //    buscarClienteFactura();
            //    pagarMoraFactura();
            //    //guardarFactura();
            //    buscarNumeroFactura();
            //    limpiarTxtFacturas();
            //}else
            //if (lbl_estadoFactura.Text == "PAGADO")
            //{
            //    MessageBox.Show("La factura ya se encuentra pagada", "Error Pago", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    //btn_pagar.Enabled = false;

            //}
            //else
            if (txt_cambio.Text == "" || txt_Cash.Text=="" || txt_valor.Text == "")
            {
                MessageBox.Show("Ingrese los valores a pagar", "Error Campos Vacios", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else if (decimal.Parse(txt_Cash.Text) < decimal.Parse(txt_total.Text))
            {
                MessageBox.Show("El dinero en efectivo debe ser mayor al total a pagar", "Error Cambio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_cambio.Text = "";
                txt_Cash.Text = "";
            }else

            {
                buscarClienteFactura();
                pagarMoraFactura();
                //guardarFactura();
                buscarNumeroFactura();
                limpiarTxtFacturas();

            }


        }

        private void valor_keypress(object sender, KeyPressEventArgs e)
        {
            // Reemplazar punto por coma automáticamente
            if (e.KeyChar == '.')
            {
                e.Handled = true; // evita que se escriba el punto
                txt_valor.Text += ','; // agrega la coma
                txt_valor.SelectionStart = txt_valor.Text.Length; // coloca el cursor al final
            }

            // Permitir solo dígitos, coma y teclas de control (borrar, retroceso)
            else if (!char.IsControl(e.KeyChar) &&
                     !char.IsDigit(e.KeyChar) &&
                     e.KeyChar != ',')
            {
                e.Handled = true; // bloquea cualquier otro carácter
            }

            // Solo permitir una coma
            if (e.KeyChar == ',' && txt_valor.Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txt_cashKeypress(object sender, KeyPressEventArgs e)
        {
            // Reemplazar punto por coma automáticamente
            if (e.KeyChar == '.')
            {
                e.Handled = true; // evita que se escriba el punto
                txt_Cash.Text += ','; // agrega la coma
                txt_Cash.SelectionStart = txt_Cash.Text.Length; // coloca el cursor al final
            }

            // Permitir solo dígitos, coma y teclas de control (borrar, retroceso)
            else if (!char.IsControl(e.KeyChar) &&
                     !char.IsDigit(e.KeyChar) &&
                     e.KeyChar != ',')
            {
                e.Handled = true; // bloquea cualquier otro carácter
            }

            // Solo permitir una coma
            if (e.KeyChar == ',' && txt_Cash.Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txt_valorLeave(object sender, EventArgs e)
        {
           // txt_valor.Text = txt_valor.Text.Replace('.', ',');
        }

        private void txt_cashLeave(object sender, EventArgs e)
        {
            //txt_Cash.Text = txt_Cash.Text.Replace('.', ',');
        }

        private void txt_valor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // evita el sonido "ding"

                // Mover el foco al control anterior (como Shift+Tab)
                this.SelectNextControl((Control)sender, true, true, true, false);
            }
        }

        private void txt_total_Leave(object sender, EventArgs e)
        {
           // txt_total.Text = txt_total.Text.Replace('.', ',');

        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            buscarClienteFactura();
            eliminarFactura();
            limpiarTxtFacturas();
           
        }

        private void dataGridViewFactras_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                if (e.RowIndex < 0 || dtgv_facturas.Rows[e.RowIndex].IsNewRow)
                    return;

                var fila = dtgv_facturas.Rows[e.RowIndex];

                if (fila.DataBoundItem is DataRowView drv)
                {
                    lbl_numFactura.Text = drv["id_factura"]?.ToString();
                    lbl_estadoFactura.Text = drv["estado"]?.ToString();
                    txt_cedulaFactura.Text = drv["cliente"]?.ToString();
                    //txt_FechaActual.Text = drv["fecha_emision"]?.ToString();
                    txt_FechaVencimiento.Text = drv["fecha_vencimiento"]?.ToString();
                    txt_valor.Text = drv["valor"]?.ToString();                    
                    txt_mora.Text = drv["mora"]?.ToString();
                    txt_total.Text = drv["total"]?.ToString();                   
                    drv["id_estado"]?.ToString();
                    

                }
                else
                {
                    lbl_numFactura.Text = fila.Cells[0].Value?.ToString();
                    lbl_estadoFactura.Text = fila.Cells[1].Value?.ToString();
                    txt_cedulaFactura.Text = fila.Cells[2].Value?.ToString();
                   // txt_FechaActual.Text = fila.Cells[3].Value?.ToString();
                    txt_FechaVencimiento.Text = fila.Cells[4].Value?.ToString();
                    txt_valor.Text = fila.Cells[5].Value?.ToString();
                    txt_mora.Text = fila.Cells[6].Value?.ToString();
                    txt_total.Text = fila.Cells[7].Value?.ToString();

                    fila.Cells[8].Value?.ToString();


                }

                

            }
            catch (Exception)
            {

                //MessageBox.Show("Selección Inválida"+"\r\n"+"Seleccione la cédula");
                //MessageBox.Show(ex.Message);
            }
        }

        private void txt_busquedaFacturasChanged(object sender, EventArgs e)
        {
            dtgv_facturas.DataSource = FacturaDBO.busquedaFacturaInteligente(txt_busquedaInteligente.Text);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            guardarFactura();
        }

        private void btnInsertarFacturas_Click(object sender, EventArgs e)
        {
            try
            {
                FacturaDBO.InsertarFacturasMensuales();
                MessageBox.Show("Proceso completado correctamente.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar el proceso: " + ex.Message);
            }
        }

        private void txt_cedulaFactura_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                     !char.IsDigit(e.KeyChar) )
            {
                e.Handled = true; // bloquea cualquier otro carácter
            }
        }

        private void txt_Ced_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                     !char.IsDigit(e.KeyChar) )
            {
                e.Handled = true; // bloquea cualquier otro carácter
            }
        }

        private void txt_Telefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                     !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // bloquea cualquier otro carácter
            }
        }

        private void btn_Editar_Click(object sender, EventArgs e)
        {
            txt_mora.Enabled = true;
            cb_EstadoFactura.Visible = true;
            txt_FechaVencimiento.Enabled = true;
        }

        private void cb_EstadoFactura_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbl_estadoFactura.Text = cb_EstadoFactura.SelectedItem.ToString();

        }

        private void btn_cargar_Click(object sender, EventArgs e)
        {
            btn_importar.Visible = true;
            label4.Text = "Consumo del Mes: " +DateTime.Now.ToString("MMMM", new System.Globalization.CultureInfo("es-ES")) +" - "+ DateTime.Now.Year.ToString() ;
            dgv_consumo.Columns.Clear();
            dgv_consumo.DataSource = ConsumoDBO.cargarConsumo();

        }

        private void dgv_consumo_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow fila = dgv_consumo.Rows[e.RowIndex];

                // Verificar que la fila no esté vacía
                if (fila.Cells["num_medidor"].Value == null || fila.Cells["Consumo Mensual"].Value == null)
                    return;

                int num_medidor = Convert.ToInt32( fila.Cells["num_medidor"].Value);
                //int mes = DateTime.Now.Month;
              //  int año = DateTime.Now.Year;
                int consumo = Convert.ToInt32(fila.Cells["Consumo Mensual"].Value);

                // Llamar a tu método para guardar en la base
               ConsumoDBO.InsertarConsumo(num_medidor, consumo);

                MessageBox.Show("Consumo guardado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar consumo: " + ex.Message);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show(DateTime.Now.Year.ToString());
        }
    }
}
