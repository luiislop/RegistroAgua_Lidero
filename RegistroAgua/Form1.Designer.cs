namespace RegistroAgua
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnInsertarFacturas = new System.Windows.Forms.Button();
            this.btn_InsertarFactura = new System.Windows.Forms.Button();
            this.btn_Eliminar = new System.Windows.Forms.Button();
            this.btn_Cancelar = new System.Windows.Forms.Button();
            this.btn_pagar = new System.Windows.Forms.Button();
            this.dtgv_facturas = new System.Windows.Forms.DataGridView();
            this.btn_buscarClienteFactura = new System.Windows.Forms.Button();
            this.txt_nombreFactura = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txt_cambio = new System.Windows.Forms.TextBox();
            this.txt_Cash = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lbl_estadoFactura = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_total = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_mora = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_valor = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_FechaVencimiento = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_busquedaInteligente = new System.Windows.Forms.TextBox();
            this.lbl_numFactura = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_FechaActual = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_cedulaFactura = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btn_importar = new System.Windows.Forms.Button();
            this.btn_listaClientes = new System.Windows.Forms.Button();
            this.label21 = new System.Windows.Forms.Label();
            this.txt_observacion = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.btn_Actualizar = new System.Windows.Forms.Button();
            this.dtgv_datos = new System.Windows.Forms.DataGridView();
            this.btn_eliminarCliente = new System.Windows.Forms.Button();
            this.btn_BuscarCliente = new System.Windows.Forms.Button();
            this.btn_nuevoCliente = new System.Windows.Forms.Button();
            this.btn_guardarClientes = new System.Windows.Forms.Button();
            this.txt_Telefono = new System.Windows.Forms.TextBox();
            this.txt_Direcion = new System.Windows.Forms.TextBox();
            this.txt_Apellido = new System.Windows.Forms.TextBox();
            this.txt_Nombre = new System.Windows.Forms.TextBox();
            this.txt_Ced = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.btn_Editar = new System.Windows.Forms.Button();
            this.cb_EstadoFactura = new System.Windows.Forms.ComboBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btn_cargar = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.dgv_consumo = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_facturas)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_datos)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_consumo)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(776, 426);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.cb_EstadoFactura);
            this.tabPage1.Controls.Add(this.btn_Editar);
            this.tabPage1.Controls.Add(this.btnInsertarFacturas);
            this.tabPage1.Controls.Add(this.btn_InsertarFactura);
            this.tabPage1.Controls.Add(this.btn_Eliminar);
            this.tabPage1.Controls.Add(this.btn_Cancelar);
            this.tabPage1.Controls.Add(this.btn_pagar);
            this.tabPage1.Controls.Add(this.dtgv_facturas);
            this.tabPage1.Controls.Add(this.btn_buscarClienteFactura);
            this.tabPage1.Controls.Add(this.txt_nombreFactura);
            this.tabPage1.Controls.Add(this.label14);
            this.tabPage1.Controls.Add(this.txt_cambio);
            this.tabPage1.Controls.Add(this.txt_Cash);
            this.tabPage1.Controls.Add(this.label13);
            this.tabPage1.Controls.Add(this.label12);
            this.tabPage1.Controls.Add(this.lbl_estadoFactura);
            this.tabPage1.Controls.Add(this.label10);
            this.tabPage1.Controls.Add(this.txt_total);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.txt_mora);
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.txt_valor);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.txt_FechaVencimiento);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.txt_busquedaInteligente);
            this.tabPage1.Controls.Add(this.lbl_numFactura);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.txt_FechaActual);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.txt_cedulaFactura);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(768, 400);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Ingreso Factura";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // btnInsertarFacturas
            // 
            this.btnInsertarFacturas.Location = new System.Drawing.Point(686, 140);
            this.btnInsertarFacturas.Name = "btnInsertarFacturas";
            this.btnInsertarFacturas.Size = new System.Drawing.Size(75, 23);
            this.btnInsertarFacturas.TabIndex = 30;
            this.btnInsertarFacturas.Text = "Verificar";
            this.btnInsertarFacturas.UseVisualStyleBackColor = true;
            this.btnInsertarFacturas.Click += new System.EventHandler(this.btnInsertarFacturas_Click);
            // 
            // btn_InsertarFactura
            // 
            this.btn_InsertarFactura.Location = new System.Drawing.Point(244, 348);
            this.btn_InsertarFactura.Name = "btn_InsertarFactura";
            this.btn_InsertarFactura.Size = new System.Drawing.Size(75, 23);
            this.btn_InsertarFactura.TabIndex = 29;
            this.btn_InsertarFactura.Text = "Insertar";
            this.btn_InsertarFactura.UseVisualStyleBackColor = true;
            this.btn_InsertarFactura.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btn_Eliminar
            // 
            this.btn_Eliminar.Location = new System.Drawing.Point(512, 349);
            this.btn_Eliminar.Name = "btn_Eliminar";
            this.btn_Eliminar.Size = new System.Drawing.Size(75, 23);
            this.btn_Eliminar.TabIndex = 28;
            this.btn_Eliminar.Text = "Eliminar";
            this.btn_Eliminar.UseVisualStyleBackColor = true;
            this.btn_Eliminar.Click += new System.EventHandler(this.btn_Eliminar_Click);
            // 
            // btn_Cancelar
            // 
            this.btn_Cancelar.Location = new System.Drawing.Point(422, 349);
            this.btn_Cancelar.Name = "btn_Cancelar";
            this.btn_Cancelar.Size = new System.Drawing.Size(75, 23);
            this.btn_Cancelar.TabIndex = 27;
            this.btn_Cancelar.Text = "Cancelar";
            this.btn_Cancelar.UseVisualStyleBackColor = true;
            this.btn_Cancelar.Click += new System.EventHandler(this.btn_Cancelar_Click);
            // 
            // btn_pagar
            // 
            this.btn_pagar.Location = new System.Drawing.Point(332, 349);
            this.btn_pagar.Name = "btn_pagar";
            this.btn_pagar.Size = new System.Drawing.Size(75, 23);
            this.btn_pagar.TabIndex = 26;
            this.btn_pagar.Text = "Pagar";
            this.btn_pagar.UseVisualStyleBackColor = true;
            this.btn_pagar.Click += new System.EventHandler(this.btn_pagar_Click);
            // 
            // dtgv_facturas
            // 
            this.dtgv_facturas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_facturas.Location = new System.Drawing.Point(244, 169);
            this.dtgv_facturas.Name = "dtgv_facturas";
            this.dtgv_facturas.Size = new System.Drawing.Size(518, 164);
            this.dtgv_facturas.TabIndex = 25;
            this.dtgv_facturas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewFactras_CellDoubleClick);
            // 
            // btn_buscarClienteFactura
            // 
            this.btn_buscarClienteFactura.Location = new System.Drawing.Point(244, 137);
            this.btn_buscarClienteFactura.Name = "btn_buscarClienteFactura";
            this.btn_buscarClienteFactura.Size = new System.Drawing.Size(107, 23);
            this.btn_buscarClienteFactura.TabIndex = 24;
            this.btn_buscarClienteFactura.Text = "Buscar Facturas";
            this.btn_buscarClienteFactura.UseVisualStyleBackColor = true;
            this.btn_buscarClienteFactura.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt_nombreFactura
            // 
            this.txt_nombreFactura.Enabled = false;
            this.txt_nombreFactura.Location = new System.Drawing.Point(128, 94);
            this.txt_nombreFactura.Name = "txt_nombreFactura";
            this.txt_nombreFactura.Size = new System.Drawing.Size(223, 20);
            this.txt_nombreFactura.TabIndex = 23;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(28, 101);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(51, 17);
            this.label14.TabIndex = 22;
            this.label14.Text = "Cliente";
            // 
            // txt_cambio
            // 
            this.txt_cambio.Enabled = false;
            this.txt_cambio.Location = new System.Drawing.Point(128, 313);
            this.txt_cambio.Name = "txt_cambio";
            this.txt_cambio.Size = new System.Drawing.Size(100, 20);
            this.txt_cambio.TabIndex = 21;
            // 
            // txt_Cash
            // 
            this.txt_Cash.Location = new System.Drawing.Point(128, 286);
            this.txt_Cash.MaxLength = 10;
            this.txt_Cash.Name = "txt_Cash";
            this.txt_Cash.Size = new System.Drawing.Size(100, 20);
            this.txt_Cash.TabIndex = 20;
            this.txt_Cash.TextChanged += new System.EventHandler(this.txtvalorcambiochanged);
            this.txt_Cash.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_cashKeypress);
            this.txt_Cash.Leave += new System.EventHandler(this.txt_cashLeave);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Green;
            this.label13.Location = new System.Drawing.Point(28, 320);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(61, 17);
            this.label13.TabIndex = 19;
            this.label13.Text = "Cambio";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Blue;
            this.label12.Location = new System.Drawing.Point(28, 293);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(66, 17);
            this.label12.TabIndex = 18;
            this.label12.Text = "Efectivo";
            // 
            // lbl_estadoFactura
            // 
            this.lbl_estadoFactura.AutoSize = true;
            this.lbl_estadoFactura.BackColor = System.Drawing.Color.Transparent;
            this.lbl_estadoFactura.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_estadoFactura.ForeColor = System.Drawing.Color.Red;
            this.lbl_estadoFactura.Location = new System.Drawing.Point(680, 22);
            this.lbl_estadoFactura.Name = "lbl_estadoFactura";
            this.lbl_estadoFactura.Size = new System.Drawing.Size(57, 17);
            this.lbl_estadoFactura.TabIndex = 17;
            this.lbl_estadoFactura.Text = "estado";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(570, 27);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(104, 13);
            this.label10.TabIndex = 16;
            this.label10.Text = "ESTADO FACTURA";
            // 
            // txt_total
            // 
            this.txt_total.Enabled = false;
            this.txt_total.Location = new System.Drawing.Point(128, 229);
            this.txt_total.Name = "txt_total";
            this.txt_total.Size = new System.Drawing.Size(100, 20);
            this.txt_total.TabIndex = 15;
            this.txt_total.TextChanged += new System.EventHandler(this.txtvalortotalChanged);
            this.txt_total.Leave += new System.EventHandler(this.txt_total_Leave);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Crimson;
            this.label9.Location = new System.Drawing.Point(28, 237);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(45, 17);
            this.label9.TabIndex = 14;
            this.label9.Text = "Total";
            // 
            // txt_mora
            // 
            this.txt_mora.Enabled = false;
            this.txt_mora.Location = new System.Drawing.Point(128, 200);
            this.txt_mora.Name = "txt_mora";
            this.txt_mora.Size = new System.Drawing.Size(100, 20);
            this.txt_mora.TabIndex = 13;
            this.txt_mora.TextChanged += new System.EventHandler(this.txtvalortotalchanged2);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(28, 207);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 17);
            this.label8.TabIndex = 12;
            this.label8.Text = "Mora";
            // 
            // txt_valor
            // 
            this.txt_valor.Location = new System.Drawing.Point(128, 170);
            this.txt_valor.MaxLength = 10;
            this.txt_valor.Name = "txt_valor";
            this.txt_valor.Size = new System.Drawing.Size(100, 20);
            this.txt_valor.TabIndex = 11;
            this.txt_valor.TextChanged += new System.EventHandler(this.txtvalorchanged);
            this.txt_valor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_valor_KeyDown);
            this.txt_valor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.valor_keypress);
            this.txt_valor.Leave += new System.EventHandler(this.txt_valorLeave);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(28, 177);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 17);
            this.label7.TabIndex = 10;
            this.label7.Text = "Valor";
            // 
            // txt_FechaVencimiento
            // 
            this.txt_FechaVencimiento.Enabled = false;
            this.txt_FechaVencimiento.Location = new System.Drawing.Point(553, 88);
            this.txt_FechaVencimiento.Name = "txt_FechaVencimiento";
            this.txt_FechaVencimiento.Size = new System.Drawing.Size(129, 20);
            this.txt_FechaVencimiento.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Crimson;
            this.label6.Location = new System.Drawing.Point(379, 89);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(145, 17);
            this.label6.TabIndex = 8;
            this.label6.Text = "Fecha Vencimiento";
            // 
            // txt_busquedaInteligente
            // 
            this.txt_busquedaInteligente.Enabled = false;
            this.txt_busquedaInteligente.Location = new System.Drawing.Point(371, 137);
            this.txt_busquedaInteligente.Name = "txt_busquedaInteligente";
            this.txt_busquedaInteligente.Size = new System.Drawing.Size(153, 20);
            this.txt_busquedaInteligente.TabIndex = 7;
            this.txt_busquedaInteligente.TextChanged += new System.EventHandler(this.txt_busquedaFacturasChanged);
            // 
            // lbl_numFactura
            // 
            this.lbl_numFactura.AutoSize = true;
            this.lbl_numFactura.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_numFactura.Location = new System.Drawing.Point(125, 22);
            this.lbl_numFactura.Name = "lbl_numFactura";
            this.lbl_numFactura.Size = new System.Drawing.Size(98, 17);
            this.lbl_numFactura.TabIndex = 5;
            this.lbl_numFactura.Text = "0000000000";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(25, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "N° Factura";
            // 
            // txt_FechaActual
            // 
            this.txt_FechaActual.Enabled = false;
            this.txt_FechaActual.Location = new System.Drawing.Point(553, 57);
            this.txt_FechaActual.Name = "txt_FechaActual";
            this.txt_FechaActual.Size = new System.Drawing.Size(129, 20);
            this.txt_FechaActual.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.SeaGreen;
            this.label2.Location = new System.Drawing.Point(379, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Fecha Emisión";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txt_cedulaFactura
            // 
            this.txt_cedulaFactura.Location = new System.Drawing.Point(128, 60);
            this.txt_cedulaFactura.MaxLength = 10;
            this.txt_cedulaFactura.Name = "txt_cedulaFactura";
            this.txt_cedulaFactura.Size = new System.Drawing.Size(100, 20);
            this.txt_cedulaFactura.TabIndex = 1;
            this.txt_cedulaFactura.TextChanged += new System.EventHandler(this.txt_cedulaFactura_TextChanged);
            this.txt_cedulaFactura.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_cedulaFactura_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cédula";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btn_importar);
            this.tabPage2.Controls.Add(this.btn_listaClientes);
            this.tabPage2.Controls.Add(this.label21);
            this.tabPage2.Controls.Add(this.txt_observacion);
            this.tabPage2.Controls.Add(this.label20);
            this.tabPage2.Controls.Add(this.btn_Actualizar);
            this.tabPage2.Controls.Add(this.dtgv_datos);
            this.tabPage2.Controls.Add(this.btn_eliminarCliente);
            this.tabPage2.Controls.Add(this.btn_BuscarCliente);
            this.tabPage2.Controls.Add(this.btn_nuevoCliente);
            this.tabPage2.Controls.Add(this.btn_guardarClientes);
            this.tabPage2.Controls.Add(this.txt_Telefono);
            this.tabPage2.Controls.Add(this.txt_Direcion);
            this.tabPage2.Controls.Add(this.txt_Apellido);
            this.tabPage2.Controls.Add(this.txt_Nombre);
            this.tabPage2.Controls.Add(this.txt_Ced);
            this.tabPage2.Controls.Add(this.label19);
            this.tabPage2.Controls.Add(this.label18);
            this.tabPage2.Controls.Add(this.label17);
            this.tabPage2.Controls.Add(this.label16);
            this.tabPage2.Controls.Add(this.label15);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(768, 400);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Clientes";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btn_importar
            // 
            this.btn_importar.Location = new System.Drawing.Point(561, 9);
            this.btn_importar.Name = "btn_importar";
            this.btn_importar.Size = new System.Drawing.Size(80, 23);
            this.btn_importar.TabIndex = 20;
            this.btn_importar.Text = "Exportar Lista";
            this.btn_importar.UseVisualStyleBackColor = true;
            this.btn_importar.Visible = false;
            this.btn_importar.Click += new System.EventHandler(this.btn_importar_Click);
            // 
            // btn_listaClientes
            // 
            this.btn_listaClientes.Location = new System.Drawing.Point(647, 9);
            this.btn_listaClientes.Name = "btn_listaClientes";
            this.btn_listaClientes.Size = new System.Drawing.Size(91, 23);
            this.btn_listaClientes.TabIndex = 19;
            this.btn_listaClientes.Text = "Lista Clientes";
            this.btn_listaClientes.UseVisualStyleBackColor = true;
            this.btn_listaClientes.Click += new System.EventHandler(this.btn_listaClientes_Click);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(357, 19);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(124, 13);
            this.label21.TabIndex = 18;
            this.label21.Text = "Detalles Facturas Cliente";
            // 
            // txt_observacion
            // 
            this.txt_observacion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txt_observacion.Enabled = false;
            this.txt_observacion.Location = new System.Drawing.Point(135, 207);
            this.txt_observacion.Multiline = true;
            this.txt_observacion.Name = "txt_observacion";
            this.txt_observacion.Size = new System.Drawing.Size(193, 50);
            this.txt_observacion.TabIndex = 17;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(37, 207);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(67, 13);
            this.label20.TabIndex = 16;
            this.label20.Text = "Observación";
            // 
            // btn_Actualizar
            // 
            this.btn_Actualizar.Location = new System.Drawing.Point(266, 355);
            this.btn_Actualizar.Name = "btn_Actualizar";
            this.btn_Actualizar.Size = new System.Drawing.Size(75, 23);
            this.btn_Actualizar.TabIndex = 15;
            this.btn_Actualizar.Text = "Modificar";
            this.btn_Actualizar.UseVisualStyleBackColor = true;
            this.btn_Actualizar.Click += new System.EventHandler(this.btn_Actualizar_Click);
            // 
            // dtgv_datos
            // 
            this.dtgv_datos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_datos.Location = new System.Drawing.Point(360, 35);
            this.dtgv_datos.Name = "dtgv_datos";
            this.dtgv_datos.Size = new System.Drawing.Size(378, 343);
            this.dtgv_datos.TabIndex = 14;
            this.dtgv_datos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // btn_eliminarCliente
            // 
            this.btn_eliminarCliente.Location = new System.Drawing.Point(185, 355);
            this.btn_eliminarCliente.Name = "btn_eliminarCliente";
            this.btn_eliminarCliente.Size = new System.Drawing.Size(75, 23);
            this.btn_eliminarCliente.TabIndex = 13;
            this.btn_eliminarCliente.Text = "Eliminar";
            this.btn_eliminarCliente.UseVisualStyleBackColor = true;
            this.btn_eliminarCliente.Click += new System.EventHandler(this.btn_eliminarCliente_Click);
            // 
            // btn_BuscarCliente
            // 
            this.btn_BuscarCliente.Location = new System.Drawing.Point(253, 32);
            this.btn_BuscarCliente.Name = "btn_BuscarCliente";
            this.btn_BuscarCliente.Size = new System.Drawing.Size(75, 23);
            this.btn_BuscarCliente.TabIndex = 12;
            this.btn_BuscarCliente.Text = "Buscar";
            this.btn_BuscarCliente.UseVisualStyleBackColor = true;
            this.btn_BuscarCliente.Click += new System.EventHandler(this.btn_BuscarCliente_Click);
            // 
            // btn_nuevoCliente
            // 
            this.btn_nuevoCliente.Location = new System.Drawing.Point(12, 355);
            this.btn_nuevoCliente.Name = "btn_nuevoCliente";
            this.btn_nuevoCliente.Size = new System.Drawing.Size(86, 23);
            this.btn_nuevoCliente.TabIndex = 11;
            this.btn_nuevoCliente.Text = "Nuevo Cliente";
            this.btn_nuevoCliente.UseVisualStyleBackColor = true;
            this.btn_nuevoCliente.Click += new System.EventHandler(this.btn_nuevoCliente_Click);
            // 
            // btn_guardarClientes
            // 
            this.btn_guardarClientes.Location = new System.Drawing.Point(104, 355);
            this.btn_guardarClientes.Name = "btn_guardarClientes";
            this.btn_guardarClientes.Size = new System.Drawing.Size(75, 23);
            this.btn_guardarClientes.TabIndex = 10;
            this.btn_guardarClientes.Text = "Guardar";
            this.btn_guardarClientes.UseVisualStyleBackColor = true;
            this.btn_guardarClientes.Click += new System.EventHandler(this.button2_Click);
            // 
            // txt_Telefono
            // 
            this.txt_Telefono.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txt_Telefono.Enabled = false;
            this.txt_Telefono.Location = new System.Drawing.Point(135, 165);
            this.txt_Telefono.Name = "txt_Telefono";
            this.txt_Telefono.Size = new System.Drawing.Size(100, 20);
            this.txt_Telefono.TabIndex = 9;
            this.txt_Telefono.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_Telefono_KeyPress);
            // 
            // txt_Direcion
            // 
            this.txt_Direcion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txt_Direcion.Enabled = false;
            this.txt_Direcion.Location = new System.Drawing.Point(135, 134);
            this.txt_Direcion.Name = "txt_Direcion";
            this.txt_Direcion.Size = new System.Drawing.Size(193, 20);
            this.txt_Direcion.TabIndex = 8;
            // 
            // txt_Apellido
            // 
            this.txt_Apellido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txt_Apellido.Enabled = false;
            this.txt_Apellido.Location = new System.Drawing.Point(135, 101);
            this.txt_Apellido.Name = "txt_Apellido";
            this.txt_Apellido.Size = new System.Drawing.Size(193, 20);
            this.txt_Apellido.TabIndex = 7;
            // 
            // txt_Nombre
            // 
            this.txt_Nombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txt_Nombre.Enabled = false;
            this.txt_Nombre.Location = new System.Drawing.Point(135, 69);
            this.txt_Nombre.Name = "txt_Nombre";
            this.txt_Nombre.Size = new System.Drawing.Size(193, 20);
            this.txt_Nombre.TabIndex = 6;
            // 
            // txt_Ced
            // 
            this.txt_Ced.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txt_Ced.Location = new System.Drawing.Point(135, 34);
            this.txt_Ced.MaxLength = 10;
            this.txt_Ced.Name = "txt_Ced";
            this.txt_Ced.Size = new System.Drawing.Size(100, 20);
            this.txt_Ced.TabIndex = 5;
            this.txt_Ced.TextChanged += new System.EventHandler(this.txtBuscarCedula_TextChanged);
            this.txt_Ced.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_Ced_KeyPress);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(37, 172);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(49, 13);
            this.label19.TabIndex = 4;
            this.label19.Text = "Telefono";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(37, 134);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(52, 13);
            this.label18.TabIndex = 3;
            this.label18.Text = "Direccion";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(37, 101);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(49, 13);
            this.label17.TabIndex = 2;
            this.label17.Text = "Apeliidos";
            this.label17.Click += new System.EventHandler(this.label17_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(37, 69);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(49, 13);
            this.label16.TabIndex = 1;
            this.label16.Text = "Nombres";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(37, 34);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(55, 13);
            this.label15.TabIndex = 0;
            this.label15.Text = "N° Cedula";
            // 
            // btn_Editar
            // 
            this.btn_Editar.Location = new System.Drawing.Point(603, 349);
            this.btn_Editar.Name = "btn_Editar";
            this.btn_Editar.Size = new System.Drawing.Size(75, 23);
            this.btn_Editar.TabIndex = 31;
            this.btn_Editar.Text = "Editar";
            this.btn_Editar.UseVisualStyleBackColor = true;
            this.btn_Editar.Click += new System.EventHandler(this.btn_Editar_Click);
            // 
            // cb_EstadoFactura
            // 
            this.cb_EstadoFactura.FormattingEnabled = true;
            this.cb_EstadoFactura.Location = new System.Drawing.Point(433, 27);
            this.cb_EstadoFactura.Name = "cb_EstadoFactura";
            this.cb_EstadoFactura.Size = new System.Drawing.Size(121, 21);
            this.cb_EstadoFactura.TabIndex = 33;
            this.cb_EstadoFactura.Visible = false;
            this.cb_EstadoFactura.SelectedIndexChanged += new System.EventHandler(this.cb_EstadoFactura_SelectedIndexChanged);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Controls.Add(this.dgv_consumo);
            this.tabPage3.Controls.Add(this.button3);
            this.tabPage3.Controls.Add(this.button2);
            this.tabPage3.Controls.Add(this.btn_cargar);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(768, 400);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Consumo";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btn_cargar
            // 
            this.btn_cargar.Location = new System.Drawing.Point(16, 18);
            this.btn_cargar.Name = "btn_cargar";
            this.btn_cargar.Size = new System.Drawing.Size(75, 23);
            this.btn_cargar.TabIndex = 0;
            this.btn_cargar.Text = "Ingresar";
            this.btn_cargar.UseVisualStyleBackColor = true;
            this.btn_cargar.Click += new System.EventHandler(this.btn_cargar_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(98, 18);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 1;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(180, 18);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 2;
            this.button3.Text = "button3";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // dgv_consumo
            // 
            this.dgv_consumo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_consumo.Location = new System.Drawing.Point(16, 72);
            this.dgv_consumo.Name = "dgv_consumo";
            this.dgv_consumo.Size = new System.Drawing.Size(573, 306);
            this.dgv_consumo.TabIndex = 3;
            this.dgv_consumo.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_consumo_CellEndEdit);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Consumo";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 445);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Cobro de Agua - Comunidad \"El Lindero\"";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_facturas)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_datos)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_consumo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_cedulaFactura;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_FechaActual;
        private System.Windows.Forms.TextBox txt_busquedaInteligente;
        private System.Windows.Forms.Label lbl_numFactura;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_total;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_mora;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_valor;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_FechaVencimiento;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_cambio;
        private System.Windows.Forms.TextBox txt_Cash;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lbl_estadoFactura;
        private System.Windows.Forms.TextBox txt_nombreFactura;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btn_buscarClienteFactura;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btn_guardarClientes;
        private System.Windows.Forms.TextBox txt_Telefono;
        private System.Windows.Forms.TextBox txt_Direcion;
        private System.Windows.Forms.TextBox txt_Apellido;
        private System.Windows.Forms.TextBox txt_Nombre;
        private System.Windows.Forms.TextBox txt_Ced;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Button btn_nuevoCliente;
        private System.Windows.Forms.Button btn_BuscarCliente;
        private System.Windows.Forms.Button btn_eliminarCliente;
        private System.Windows.Forms.DataGridView dtgv_datos;
        private System.Windows.Forms.Button btn_Actualizar;
        private System.Windows.Forms.TextBox txt_observacion;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Button btn_listaClientes;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Button btn_importar;
        private System.Windows.Forms.DataGridView dtgv_facturas;
        private System.Windows.Forms.Button btn_Cancelar;
        private System.Windows.Forms.Button btn_pagar;
        private System.Windows.Forms.Button btn_Eliminar;
        private System.Windows.Forms.Button btn_InsertarFactura;
        private System.Windows.Forms.Button btnInsertarFacturas;
        private System.Windows.Forms.Button btn_Editar;
        private System.Windows.Forms.ComboBox cb_EstadoFactura;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btn_cargar;
        private System.Windows.Forms.DataGridView dgv_consumo;
        private System.Windows.Forms.Label label4;
    }
}

