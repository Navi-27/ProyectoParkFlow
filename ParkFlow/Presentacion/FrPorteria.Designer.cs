namespace ParkFlow.Presentacion
{
    partial class FrPorteria
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloTiempo = new DataGridViewCellStyle();
            tlpPrincipal = new TableLayoutPanel();
            lblTituloPagina = new Label();
            tlpContadores = new TableLayoutPanel();
            pnlLibres = new Panel();
            lblLibres = new Label();
            lblLibresTitulo = new Label();
            pnlOcupadas = new Panel();
            lblOcupadas = new Label();
            lblOcupadasTitulo = new Label();
            pnlOcupacion = new Panel();
            lblOcupacion = new Label();
            lblOcupacionTitulo = new Label();
            pnlFormulario = new Panel();
            tlpCampos = new TableLayoutPanel();
            lblVehiculo = new Label();
            lblPlaca = new Label();
            pnlPlaca = new Panel();
            txtPlaca = new TextBox();
            lblPropietario = new Label();
            pnlPropietario = new Panel();
            txtPropietario = new TextBox();
            lblPlaza = new Label();
            pnlPlaza = new Panel();
            txtPlaza = new TextBox();
            lblRuta = new Label();
            pnlRuta = new Panel();
            txtRuta = new TextBox();
            btnRegistrarIngreso = new Button();
            btnLimpiar = new Button();
            pnlLista = new Panel();
            tlpLista = new TableLayoutPanel();
            lblVehiculosDentro = new Label();
            pnlBuscar = new Panel();
            txtBuscar = new TextBox();
            lblLupa = new Label();
            btnRegistrarSalida = new Button();
            dgvDentro = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colPlaca = new DataGridViewTextBoxColumn();
            colPropietario = new DataGridViewTextBoxColumn();
            colNombrePropietario = new DataGridViewTextBoxColumn();
            colPlaza = new DataGridViewTextBoxColumn();
            colLlegada = new DataGridViewTextBoxColumn();
            colSalida = new DataGridViewTextBoxColumn();
            colTiempo = new DataGridViewTextBoxColumn();
            pnlPagina = new Panel();
            tlpPrincipal.SuspendLayout();
            tlpContadores.SuspendLayout();
            pnlLibres.SuspendLayout();
            pnlOcupadas.SuspendLayout();
            pnlOcupacion.SuspendLayout();
            pnlFormulario.SuspendLayout();
            tlpCampos.SuspendLayout();
            pnlPlaca.SuspendLayout();
            pnlPropietario.SuspendLayout();
            pnlPlaza.SuspendLayout();
            pnlRuta.SuspendLayout();
            pnlLista.SuspendLayout();
            tlpLista.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlPagina.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDentro).BeginInit();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.Controls.Add(lblTituloPagina, 0, 0);
            tlpPrincipal.Controls.Add(tlpContadores, 0, 1);
            tlpPrincipal.Controls.Add(pnlFormulario, 0, 2);
            tlpPrincipal.Controls.Add(pnlLista, 1, 2);
            tlpPrincipal.Name = "tlpPrincipal";
            tlpPrincipal.ColumnCount = 2;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tlpPrincipal.RowCount = 3;
            tlpPrincipal.RowStyles.Add(new RowStyle());
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPrincipal.Dock = DockStyle.Fill;
            tlpPrincipal.Padding = new Padding(32, 22, 32, 32);
            tlpPrincipal.Size = new Size(1500, 820);
            tlpPrincipal.TabIndex = 0;
            // 
            // lblTituloPagina
            // 
            lblTituloPagina.Name = "lblTituloPagina";
            lblTituloPagina.AutoSize = true;
            lblTituloPagina.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTituloPagina.ForeColor = Color.FromArgb(31, 41, 55);
            lblTituloPagina.Margin = new Padding(0, 0, 0, 20);
            lblTituloPagina.TabIndex = 90;
            lblTituloPagina.Text = "Portería";
            tlpPrincipal.SetColumnSpan(lblTituloPagina, 2);
            // 
            // tlpContadores
            // 
            tlpContadores.Controls.Add(pnlLibres, 0, 0);
            tlpContadores.Controls.Add(pnlOcupadas, 1, 0);
            tlpContadores.Controls.Add(pnlOcupacion, 2, 0);
            tlpContadores.Name = "tlpContadores";
            tlpContadores.ColumnCount = 3;
            tlpContadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpContadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpContadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpContadores.RowCount = 1;
            tlpContadores.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPrincipal.SetColumnSpan(tlpContadores, 2);
            tlpContadores.Dock = DockStyle.Fill;
            tlpContadores.Margin = new Padding(0, 0, 0, 20);
            tlpContadores.Size = new Size(1436, 88);
            tlpContadores.TabIndex = 0;
            // 
            // pnlLibres
            // 
            pnlLibres.Controls.Add(lblLibres);
            pnlLibres.Controls.Add(lblLibresTitulo);
            pnlLibres.Name = "pnlLibres";
            pnlLibres.BackColor = Color.White;
            pnlLibres.Dock = DockStyle.Fill;
            pnlLibres.Margin = new Padding(0, 0, 16, 0);
            pnlLibres.Size = new Size(300, 88);
            pnlLibres.TabIndex = 0;
            // 
            // lblLibres
            // 
            lblLibres.Name = "lblLibres";
            lblLibres.AutoSize = true;
            lblLibres.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblLibres.ForeColor = Color.FromArgb(30, 64, 130);
            lblLibres.Location = new Point(16, 38);
            lblLibres.TabIndex = 1;
            lblLibres.Text = "0";
            // 
            // lblLibresTitulo
            // 
            lblLibresTitulo.Name = "lblLibresTitulo";
            lblLibresTitulo.AutoSize = true;
            lblLibresTitulo.ForeColor = Color.FromArgb(107, 114, 128);
            lblLibresTitulo.Location = new Point(20, 14);
            lblLibresTitulo.TabIndex = 0;
            lblLibresTitulo.Text = "Plazas libres";
            // 
            // pnlOcupadas
            // 
            pnlOcupadas.Controls.Add(lblOcupadas);
            pnlOcupadas.Controls.Add(lblOcupadasTitulo);
            pnlOcupadas.Name = "pnlOcupadas";
            pnlOcupadas.BackColor = Color.White;
            pnlOcupadas.Dock = DockStyle.Fill;
            pnlOcupadas.Margin = new Padding(8, 0, 8, 0);
            pnlOcupadas.Size = new Size(300, 88);
            pnlOcupadas.TabIndex = 1;
            // 
            // lblOcupadas
            // 
            lblOcupadas.Name = "lblOcupadas";
            lblOcupadas.AutoSize = true;
            lblOcupadas.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblOcupadas.ForeColor = Color.FromArgb(30, 64, 130);
            lblOcupadas.Location = new Point(16, 38);
            lblOcupadas.TabIndex = 1;
            lblOcupadas.Text = "0";
            // 
            // lblOcupadasTitulo
            // 
            lblOcupadasTitulo.Name = "lblOcupadasTitulo";
            lblOcupadasTitulo.AutoSize = true;
            lblOcupadasTitulo.ForeColor = Color.FromArgb(107, 114, 128);
            lblOcupadasTitulo.Location = new Point(20, 14);
            lblOcupadasTitulo.TabIndex = 0;
            lblOcupadasTitulo.Text = "Ocupadas";
            // 
            // pnlOcupacion
            // 
            pnlOcupacion.Controls.Add(lblOcupacion);
            pnlOcupacion.Controls.Add(lblOcupacionTitulo);
            pnlOcupacion.Name = "pnlOcupacion";
            pnlOcupacion.BackColor = Color.White;
            pnlOcupacion.Dock = DockStyle.Fill;
            pnlOcupacion.Margin = new Padding(16, 0, 0, 0);
            pnlOcupacion.Size = new Size(300, 88);
            pnlOcupacion.TabIndex = 2;
            // 
            // lblOcupacion
            // 
            lblOcupacion.Name = "lblOcupacion";
            lblOcupacion.AutoSize = true;
            lblOcupacion.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblOcupacion.ForeColor = Color.FromArgb(30, 64, 130);
            lblOcupacion.Location = new Point(16, 38);
            lblOcupacion.TabIndex = 1;
            lblOcupacion.Text = "0 %";
            // 
            // lblOcupacionTitulo
            // 
            lblOcupacionTitulo.Name = "lblOcupacionTitulo";
            lblOcupacionTitulo.AutoSize = true;
            lblOcupacionTitulo.ForeColor = Color.FromArgb(107, 114, 128);
            lblOcupacionTitulo.Location = new Point(20, 14);
            lblOcupacionTitulo.TabIndex = 0;
            lblOcupacionTitulo.Text = "Ocupación";
            // 
            // pnlFormulario
            // 
            pnlFormulario.Controls.Add(tlpCampos);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFormulario.AutoSize = true;
            pnlFormulario.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.Margin = new Padding(0, 0, 24, 0);
            pnlFormulario.Padding = new Padding(28, 24, 28, 28);
            pnlFormulario.Size = new Size(440, 520);
            pnlFormulario.TabIndex = 1;
            // 
            // tlpCampos
            // 
            tlpCampos.Controls.Add(lblVehiculo, 0, 0);
            tlpCampos.Controls.Add(lblPlaca, 0, 1);
            tlpCampos.Controls.Add(pnlPlaca, 0, 2);
            tlpCampos.Controls.Add(lblPropietario, 0, 3);
            tlpCampos.Controls.Add(pnlPropietario, 0, 4);
            tlpCampos.Controls.Add(lblPlaza, 0, 5);
            tlpCampos.Controls.Add(pnlPlaza, 0, 6);
            tlpCampos.Controls.Add(lblRuta, 0, 7);
            tlpCampos.Controls.Add(pnlRuta, 0, 8);
            tlpCampos.Controls.Add(btnRegistrarIngreso, 0, 9);
            tlpCampos.Controls.Add(btnLimpiar, 0, 10);
            tlpCampos.Name = "tlpCampos";
            tlpCampos.ColumnCount = 1;
            tlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCampos.RowCount = 11;
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.AutoSize = true;
            tlpCampos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCampos.Dock = DockStyle.Top;
            tlpCampos.TabIndex = 0;
            tlpCampos.Size = new Size(384, 460);
            // 
            // lblVehiculo
            // 
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.AutoSize = true;
            lblVehiculo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblVehiculo.ForeColor = Color.FromArgb(31, 41, 55);
            lblVehiculo.Margin = new Padding(0, 0, 0, 14);
            lblVehiculo.TabIndex = 91;
            lblVehiculo.Text = "Vehículo";
            // 
            // lblPlaca
            // 
            lblPlaca.Name = "lblPlaca";
            lblPlaca.AutoSize = true;
            lblPlaca.ForeColor = Color.FromArgb(107, 114, 128);
            lblPlaca.Margin = new Padding(0, 0, 0, 3);
            lblPlaca.TabIndex = 92;
            lblPlaca.Text = "Placa";
            // 
            // pnlPlaca
            // 
            pnlPlaca.Controls.Add(txtPlaca);
            pnlPlaca.Name = "pnlPlaca";
            pnlPlaca.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlPlaca.BackColor = Color.White;
            pnlPlaca.Margin = new Padding(0, 0, 0, 16);
            pnlPlaca.Padding = new Padding(10, 8, 10, 6);
            pnlPlaca.Size = new Size(300, 36);
            pnlPlaca.TabIndex = 1;
            pnlPlaca.Tag = "campo";
            // 
            // txtPlaca
            // 
            txtPlaca.Name = "txtPlaca";
            txtPlaca.BackColor = Color.White;
            txtPlaca.Dock = DockStyle.Fill;
            txtPlaca.ForeColor = Color.FromArgb(31, 41, 55);
            txtPlaca.TabIndex = 0;
            txtPlaca.BorderStyle = BorderStyle.None;
            txtPlaca.CharacterCasing = CharacterCasing.Upper;
            txtPlaca.MaxLength = 6;
            txtPlaca.Leave += txtPlaca_Leave;
            // 
            // lblPropietario
            // 
            lblPropietario.Name = "lblPropietario";
            lblPropietario.AutoSize = true;
            lblPropietario.ForeColor = Color.FromArgb(107, 114, 128);
            lblPropietario.Margin = new Padding(0, 0, 0, 3);
            lblPropietario.TabIndex = 92;
            lblPropietario.Text = "Propietario";
            // 
            // pnlPropietario
            // 
            pnlPropietario.Controls.Add(txtPropietario);
            pnlPropietario.Name = "pnlPropietario";
            pnlPropietario.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlPropietario.BackColor = Color.White;
            pnlPropietario.Margin = new Padding(0, 0, 0, 16);
            pnlPropietario.Padding = new Padding(10, 8, 10, 6);
            pnlPropietario.Size = new Size(300, 36);
            pnlPropietario.TabIndex = 2;
            pnlPropietario.Tag = "campo";
            // 
            // txtPropietario
            // 
            txtPropietario.Name = "txtPropietario";
            txtPropietario.BackColor = Color.White;
            txtPropietario.Dock = DockStyle.Fill;
            txtPropietario.ForeColor = Color.FromArgb(31, 41, 55);
            txtPropietario.TabIndex = 0;
            txtPropietario.BorderStyle = BorderStyle.None;
            txtPropietario.ReadOnly = true;
            txtPropietario.TabStop = false;
            // 
            // lblPlaza
            // 
            lblPlaza.Name = "lblPlaza";
            lblPlaza.AutoSize = true;
            lblPlaza.ForeColor = Color.FromArgb(107, 114, 128);
            lblPlaza.Margin = new Padding(0, 0, 0, 3);
            lblPlaza.TabIndex = 92;
            lblPlaza.Text = "Plaza asignada";
            // 
            // pnlPlaza
            // 
            pnlPlaza.Controls.Add(txtPlaza);
            pnlPlaza.Name = "pnlPlaza";
            pnlPlaza.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlPlaza.BackColor = Color.White;
            pnlPlaza.Margin = new Padding(0, 0, 0, 16);
            pnlPlaza.Padding = new Padding(10, 8, 10, 6);
            pnlPlaza.Size = new Size(300, 36);
            pnlPlaza.TabIndex = 3;
            pnlPlaza.Tag = "campo";
            // 
            // txtPlaza
            // 
            txtPlaza.Name = "txtPlaza";
            txtPlaza.BackColor = Color.White;
            txtPlaza.Dock = DockStyle.Fill;
            txtPlaza.ForeColor = Color.FromArgb(31, 41, 55);
            txtPlaza.TabIndex = 0;
            txtPlaza.BorderStyle = BorderStyle.None;
            txtPlaza.ReadOnly = true;
            txtPlaza.TabStop = false;
            // 
            // lblRuta
            // 
            lblRuta.Name = "lblRuta";
            lblRuta.AutoSize = true;
            lblRuta.ForeColor = Color.FromArgb(107, 114, 128);
            lblRuta.Margin = new Padding(0, 0, 0, 3);
            lblRuta.TabIndex = 92;
            lblRuta.Text = "Ruta desde la entrada";
            // 
            // pnlRuta
            // 
            pnlRuta.Controls.Add(txtRuta);
            pnlRuta.Name = "pnlRuta";
            pnlRuta.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlRuta.BackColor = Color.White;
            pnlRuta.Margin = new Padding(0, 0, 0, 22);
            pnlRuta.Padding = new Padding(10, 8, 10, 6);
            pnlRuta.Size = new Size(300, 62);
            pnlRuta.TabIndex = 4;
            pnlRuta.Tag = "campo";
            // 
            // txtRuta
            // 
            txtRuta.Name = "txtRuta";
            txtRuta.BackColor = Color.White;
            txtRuta.Dock = DockStyle.Fill;
            txtRuta.ForeColor = Color.FromArgb(31, 41, 55);
            txtRuta.TabIndex = 0;
            txtRuta.BorderStyle = BorderStyle.None;
            txtRuta.Multiline = true;
            txtRuta.ReadOnly = true;
            txtRuta.TabStop = false;
            // 
            // btnRegistrarIngreso
            // 
            btnRegistrarIngreso.Name = "btnRegistrarIngreso";
            btnRegistrarIngreso.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRegistrarIngreso.BackColor = Color.FromArgb(30, 64, 130);
            btnRegistrarIngreso.FlatAppearance.BorderColor = Color.FromArgb(30, 64, 130);
            btnRegistrarIngreso.FlatStyle = FlatStyle.Flat;
            btnRegistrarIngreso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegistrarIngreso.ForeColor = Color.White;
            btnRegistrarIngreso.Margin = new Padding(0, 0, 0, 12);
            btnRegistrarIngreso.Size = new Size(226, 40);
            btnRegistrarIngreso.TabIndex = 5;
            btnRegistrarIngreso.Text = "Registrar ingreso";
            btnRegistrarIngreso.UseVisualStyleBackColor = false;
            btnRegistrarIngreso.Click += btnRegistrarIngreso_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnLimpiar.BackColor = Color.White;
            btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.FromArgb(31, 41, 55);
            btnLimpiar.Margin = new Padding(0, 0, 0, 0);
            btnLimpiar.Size = new Size(226, 40);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // pnlLista
            // 
            pnlLista.Controls.Add(tlpLista);
            pnlLista.Name = "pnlLista";
            pnlLista.BackColor = Color.White;
            pnlLista.Dock = DockStyle.Fill;
            pnlLista.Margin = new Padding(0);
            pnlLista.Padding = new Padding(24);
            pnlLista.Size = new Size(900, 560);
            pnlLista.TabIndex = 2;
            // 
            // tlpLista
            // 
            tlpLista.Controls.Add(lblVehiculosDentro, 0, 0);
            tlpLista.Controls.Add(pnlBuscar, 0, 1);
            tlpLista.Controls.Add(btnRegistrarSalida, 1, 1);
            tlpLista.Controls.Add(dgvDentro, 0, 2);
            tlpLista.Name = "tlpLista";
            tlpLista.ColumnCount = 2;
            tlpLista.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLista.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 202F));
            tlpLista.RowCount = 3;
            tlpLista.RowStyles.Add(new RowStyle());
            tlpLista.RowStyles.Add(new RowStyle());
            tlpLista.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLista.Dock = DockStyle.Fill;
            tlpLista.Size = new Size(852, 512);
            tlpLista.TabIndex = 0;
            // 
            // lblVehiculosDentro
            // 
            lblVehiculosDentro.Name = "lblVehiculosDentro";
            lblVehiculosDentro.AutoSize = true;
            lblVehiculosDentro.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblVehiculosDentro.ForeColor = Color.FromArgb(31, 41, 55);
            lblVehiculosDentro.Margin = new Padding(0, 0, 0, 14);
            lblVehiculosDentro.TabIndex = 91;
            lblVehiculosDentro.Text = "Historial de vehículos";
            tlpLista.SetColumnSpan(lblVehiculosDentro, 2);
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Controls.Add(lblLupa);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlBuscar.BackColor = Color.White;
            pnlBuscar.Margin = new Padding(0, 0, 0, 14);
            pnlBuscar.Padding = new Padding(8, 9, 10, 6);
            pnlBuscar.Size = new Size(300, 38);
            pnlBuscar.TabIndex = 0;
            pnlBuscar.Tag = "campo";
            // 
            // txtBuscar
            // 
            txtBuscar.Name = "txtBuscar";
            txtBuscar.BackColor = Color.White;
            txtBuscar.Dock = DockStyle.Fill;
            txtBuscar.ForeColor = Color.FromArgb(31, 41, 55);
            txtBuscar.TabIndex = 0;
            txtBuscar.BorderStyle = BorderStyle.None;
            txtBuscar.CharacterCasing = CharacterCasing.Upper;
            txtBuscar.PlaceholderText = "Buscar por placa";
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblLupa
            // 
            lblLupa.Name = "lblLupa";
            lblLupa.Dock = DockStyle.Left;
            lblLupa.Font = new Font("Segoe MDL2 Assets", 9F);
            lblLupa.ForeColor = Color.FromArgb(107, 114, 128);
            lblLupa.Size = new Size(30, 23);
            lblLupa.TabIndex = 1;
            lblLupa.Text = "\uE721";
            lblLupa.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnRegistrarSalida
            // 
            btnRegistrarSalida.Name = "btnRegistrarSalida";
            btnRegistrarSalida.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRegistrarSalida.BackColor = Color.White;
            btnRegistrarSalida.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnRegistrarSalida.FlatStyle = FlatStyle.Flat;
            btnRegistrarSalida.ForeColor = Color.FromArgb(31, 41, 55);
            btnRegistrarSalida.Margin = new Padding(16, 0, 0, 14);
            btnRegistrarSalida.Size = new Size(186, 38);
            btnRegistrarSalida.TabIndex = 1;
            btnRegistrarSalida.Text = "Registrar salida";
            btnRegistrarSalida.UseVisualStyleBackColor = false;
            btnRegistrarSalida.Click += btnRegistrarSalida_Click;
            // 
            // dgvDentro
            // 
            dgvDentro.AllowUserToAddRows = false;
            dgvDentro.AllowUserToDeleteRows = false;
            dgvDentro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDentro.Columns.AddRange(new DataGridViewColumn[] { colId, colPlaca, colPropietario, colNombrePropietario, colPlaza, colLlegada, colSalida, colTiempo });
            dgvDentro.MultiSelect = false;
            dgvDentro.Name = "dgvDentro";
            dgvDentro.ReadOnly = true;
            dgvDentro.RowHeadersVisible = false;
            dgvDentro.RowHeadersWidth = 51;
            dgvDentro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDentro.CellClick += dgvDentro_CellClick;
            dgvDentro.Dock = DockStyle.Fill;
            dgvDentro.Margin = new Padding(0);
            dgvDentro.TabIndex = 2;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "N°";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // colPlaca
            // 
            colPlaca.DataPropertyName = "VehiculoPlaca";
            colPlaca.FillWeight = 80F;
            colPlaca.HeaderText = "Placa";
            colPlaca.MinimumWidth = 6;
            colPlaca.Name = "colPlaca";
            colPlaca.ReadOnly = true;
            // 
            // colPropietario
            // 
            colPropietario.DataPropertyName = "DocPropietario";
            colPropietario.FillWeight = 104F;
            colPropietario.HeaderText = "Doc. propietario";
            colPropietario.MinimumWidth = 100;
            colPropietario.Name = "colPropietario";
            colPropietario.ReadOnly = true;
            // 
            // colNombrePropietario
            // 
            colNombrePropietario.DataPropertyName = "NombrePropietario";
            colNombrePropietario.FillWeight = 100F;
            colNombrePropietario.HeaderText = "Propietario";
            colNombrePropietario.MinimumWidth = 6;
            colNombrePropietario.Name = "colNombrePropietario";
            colNombrePropietario.ReadOnly = true;
            // 
            // colPlaza
            // 
            colPlaza.DataPropertyName = "Plaza";
            colPlaza.FillWeight = 66F;
            colPlaza.HeaderText = "Plaza";
            colPlaza.MinimumWidth = 6;
            colPlaza.Name = "colPlaza";
            colPlaza.ReadOnly = true;
            // 
            // colLlegada
            // 
            colLlegada.DataPropertyName = "FechaLlegada";
            colLlegada.FillWeight = 118F;
            dataGridViewCellStyle1.Format = "dd/MM/yyyy\nhh:mm tt";
            colLlegada.DefaultCellStyle = dataGridViewCellStyle1;
            colLlegada.HeaderText = "Fecha llegada";
            colLlegada.MinimumWidth = 100;
            colLlegada.Name = "colLlegada";
            colLlegada.ReadOnly = true;
            // 
            // colSalida
            // 
            colSalida.DataPropertyName = "FechaSalida";
            colSalida.FillWeight = 118F;
            dataGridViewCellStyle2.Format = "dd/MM/yyyy\nhh:mm tt";
            colSalida.DefaultCellStyle = dataGridViewCellStyle2;
            colSalida.HeaderText = "Fecha salida";
            colSalida.MinimumWidth = 100;
            colSalida.Name = "colSalida";
            colSalida.ReadOnly = true;
            // 
            // colTiempo
            // 
            colTiempo.DataPropertyName = "TiempoOcupado";
            colTiempo.FillWeight = 114F;
            estiloTiempo.Format = "d'd 'hh'h 'mm'm'";
            colTiempo.DefaultCellStyle = estiloTiempo;
            colTiempo.HeaderText = "Tiempo";
            colTiempo.MinimumWidth = 6;
            colTiempo.Name = "colTiempo";
            colTiempo.ReadOnly = true;
            tlpLista.SetColumnSpan(dgvDentro, 2);
            // 
            // pnlPagina
            // 
            pnlPagina.Controls.Add(tlpPrincipal);
            pnlPagina.Name = "pnlPagina";
            pnlPagina.AutoScroll = true;
            pnlPagina.AutoScrollMinSize = new Size(1180, 750);
            pnlPagina.Dock = DockStyle.Fill;
            pnlPagina.Size = new Size(1500, 820);
            pnlPagina.TabIndex = 0;
            // 
            // FrPorteria
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            Controls.Add(pnlPagina);
            ClientSize = new Size(1500, 820);
            Text = "Portería";
            Activated += FrPorteria_Activated;
            Load += FrPorteria_Load;
            Name = "FrPorteria";
            tlpPrincipal.ResumeLayout(false);
            tlpPrincipal.PerformLayout();
            tlpContadores.ResumeLayout(false);
            tlpContadores.PerformLayout();
            pnlLibres.ResumeLayout(false);
            pnlLibres.PerformLayout();
            pnlOcupadas.ResumeLayout(false);
            pnlOcupadas.PerformLayout();
            pnlOcupacion.ResumeLayout(false);
            pnlOcupacion.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            tlpCampos.ResumeLayout(false);
            tlpCampos.PerformLayout();
            pnlPlaca.ResumeLayout(false);
            pnlPlaca.PerformLayout();
            pnlPropietario.ResumeLayout(false);
            pnlPropietario.PerformLayout();
            pnlPlaza.ResumeLayout(false);
            pnlPlaza.PerformLayout();
            pnlRuta.ResumeLayout(false);
            pnlRuta.PerformLayout();
            pnlLista.ResumeLayout(false);
            pnlLista.PerformLayout();
            tlpLista.ResumeLayout(false);
            tlpLista.PerformLayout();
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlPagina.ResumeLayout(false);
            pnlPagina.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDentro).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tlpPrincipal;
        private Label lblTituloPagina;
        private TableLayoutPanel tlpContadores;
        private Panel pnlLibres;
        private Label lblLibres;
        private Label lblLibresTitulo;
        private Panel pnlOcupadas;
        private Label lblOcupadas;
        private Label lblOcupadasTitulo;
        private Panel pnlOcupacion;
        private Label lblOcupacion;
        private Label lblOcupacionTitulo;
        private Panel pnlFormulario;
        private TableLayoutPanel tlpCampos;
        private Label lblVehiculo;
        private Label lblPlaca;
        private Panel pnlPlaca;
        private TextBox txtPlaca;
        private Label lblPropietario;
        private Panel pnlPropietario;
        private TextBox txtPropietario;
        private Label lblPlaza;
        private Panel pnlPlaza;
        private TextBox txtPlaza;
        private Label lblRuta;
        private Panel pnlRuta;
        private TextBox txtRuta;
        private Button btnRegistrarIngreso;
        private Button btnLimpiar;
        private Panel pnlLista;
        private TableLayoutPanel tlpLista;
        private Label lblVehiculosDentro;
        private Panel pnlBuscar;
        private TextBox txtBuscar;
        private Label lblLupa;
        private Button btnRegistrarSalida;
        private DataGridView dgvDentro;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colPlaca;
        private DataGridViewTextBoxColumn colPropietario;
        private DataGridViewTextBoxColumn colNombrePropietario;
        private DataGridViewTextBoxColumn colPlaza;
        private DataGridViewTextBoxColumn colLlegada;
        private DataGridViewTextBoxColumn colSalida;
        private DataGridViewTextBoxColumn colTiempo;
        private Panel pnlPagina;
    }
}
