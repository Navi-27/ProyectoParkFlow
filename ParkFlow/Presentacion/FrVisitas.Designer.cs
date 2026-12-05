namespace ParkFlow.Presentacion
{
    partial class FrVisitas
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
            pnlFormulario = new Panel();
            tlpCampos = new TableLayoutPanel();
            lblVisitante = new Label();
            lblTipoDocumento = new Label();
            pnlTipoDocumento = new Panel();
            cmbTipoDocumento = new ComboBox();
            lblDocumento = new Label();
            pnlDocumento = new Panel();
            txtDocumento = new TextBox();
            lblNombre = new Label();
            pnlNombre = new Panel();
            txtNombre = new TextBox();
            lblApellido = new Label();
            pnlApellido = new Panel();
            txtApellido = new TextBox();
            lblTelefono = new Label();
            pnlTelefono = new Panel();
            txtTelefono = new TextBox();
            chkMovilidad = new CheckBox();
            lblVisita = new Label();
            lblResidente = new Label();
            pnlResidente = new Panel();
            cmbResidente = new ComboBox();
            lblVivienda = new Label();
            pnlVivienda = new Panel();
            cmbVivienda = new ComboBox();
            flpComoLlega = new FlowLayoutPanel();
            lblComoLlega = new Label();
            rbAPie = new RadioButton();
            rbVehiculo = new RadioButton();
            btnRegistrarIngreso = new Button();
            btnLimpiar = new Button();
            pnlLista = new Panel();
            tlpLista = new TableLayoutPanel();
            pnlBuscar = new Panel();
            txtBuscar = new TextBox();
            cmbOrdenar = new ComboBox();
            lblLupa = new Label();
            btnRegistrarSalida = new Button();
            dgvVisitas = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colDocVisitante = new DataGridViewTextBoxColumn();
            colVisitante = new DataGridViewTextBoxColumn();
            colDocVisitado = new DataGridViewTextBoxColumn();
            colVisitado = new DataGridViewTextBoxColumn();
            colVivienda = new DataGridViewTextBoxColumn();
            colIngreso = new DataGridViewTextBoxColumn();
            colSalida = new DataGridViewTextBoxColumn();
            colTiempo = new DataGridViewTextBoxColumn();
            pnlPagina = new Panel();
            tlpPrincipal.SuspendLayout();
            pnlFormulario.SuspendLayout();
            tlpCampos.SuspendLayout();
            pnlTipoDocumento.SuspendLayout();
            pnlDocumento.SuspendLayout();
            pnlNombre.SuspendLayout();
            pnlApellido.SuspendLayout();
            pnlTelefono.SuspendLayout();
            pnlResidente.SuspendLayout();
            pnlVivienda.SuspendLayout();
            flpComoLlega.SuspendLayout();
            pnlLista.SuspendLayout();
            tlpLista.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlPagina.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVisitas).BeginInit();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.Controls.Add(lblTituloPagina, 0, 0);
            tlpPrincipal.Controls.Add(pnlFormulario, 0, 1);
            tlpPrincipal.Controls.Add(pnlLista, 1, 1);
            tlpPrincipal.Name = "tlpPrincipal";
            tlpPrincipal.ColumnCount = 2;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tlpPrincipal.RowCount = 2;
            tlpPrincipal.RowStyles.Add(new RowStyle());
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
            lblTituloPagina.Text = "Visitas";
            tlpPrincipal.SetColumnSpan(lblTituloPagina, 2);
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
            pnlFormulario.Padding = new Padding(28, 20, 28, 24);
            pnlFormulario.Size = new Size(500, 680);
            pnlFormulario.TabIndex = 0;
            // 
            // tlpCampos
            // 
            tlpCampos.Controls.Add(lblVisitante, 0, 0);
            tlpCampos.Controls.Add(lblTipoDocumento, 0, 1);
            tlpCampos.Controls.Add(pnlTipoDocumento, 0, 2);
            tlpCampos.Controls.Add(lblDocumento, 0, 3);
            tlpCampos.Controls.Add(lblTelefono, 1, 3);
            tlpCampos.Controls.Add(pnlDocumento, 0, 4);
            tlpCampos.Controls.Add(pnlTelefono, 1, 4);
            tlpCampos.Controls.Add(lblNombre, 0, 5);
            tlpCampos.Controls.Add(lblApellido, 1, 5);
            tlpCampos.Controls.Add(pnlNombre, 0, 6);
            tlpCampos.Controls.Add(pnlApellido, 1, 6);
            tlpCampos.Controls.Add(chkMovilidad, 0, 7);
            tlpCampos.Controls.Add(lblVisita, 0, 8);
            tlpCampos.Controls.Add(lblResidente, 0, 9);
            tlpCampos.Controls.Add(pnlResidente, 0, 10);
            tlpCampos.Controls.Add(lblVivienda, 0, 11);
            tlpCampos.Controls.Add(pnlVivienda, 0, 12);
            tlpCampos.Controls.Add(flpComoLlega, 0, 13);
            tlpCampos.Controls.Add(btnRegistrarIngreso, 0, 14);
            tlpCampos.Controls.Add(btnLimpiar, 1, 14);
            tlpCampos.Name = "tlpCampos";
            tlpCampos.ColumnCount = 2;
            tlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCampos.RowCount = 15;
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
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.RowStyles.Add(new RowStyle());
            tlpCampos.AutoSize = true;
            tlpCampos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCampos.Dock = DockStyle.Top;
            tlpCampos.TabIndex = 0;
            tlpCampos.Size = new Size(444, 620);
            // 
            // lblVisitante
            // 
            lblVisitante.Name = "lblVisitante";
            lblVisitante.AutoSize = true;
            lblVisitante.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblVisitante.ForeColor = Color.FromArgb(31, 41, 55);
            lblVisitante.Margin = new Padding(0, 0, 0, 10);
            lblVisitante.TabIndex = 91;
            lblVisitante.Text = "Visitante";
            tlpCampos.SetColumnSpan(lblVisitante, 2);
            // 
            // lblTipoDocumento
            // 
            lblTipoDocumento.Name = "lblTipoDocumento";
            lblTipoDocumento.AutoSize = true;
            lblTipoDocumento.ForeColor = Color.FromArgb(107, 114, 128);
            lblTipoDocumento.Margin = new Padding(0, 0, 0, 3);
            lblTipoDocumento.TabIndex = 92;
            lblTipoDocumento.Text = "Tipo de documento";
            tlpCampos.SetColumnSpan(lblTipoDocumento, 2);
            // 
            // pnlTipoDocumento
            // 
            pnlTipoDocumento.Controls.Add(cmbTipoDocumento);
            pnlTipoDocumento.Name = "pnlTipoDocumento";
            pnlTipoDocumento.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlTipoDocumento.BackColor = Color.White;
            pnlTipoDocumento.Margin = new Padding(0, 0, 0, 12);
            pnlTipoDocumento.Padding = new Padding(6, 4, 4, 3);
            pnlTipoDocumento.Size = new Size(300, 36);
            pnlTipoDocumento.TabIndex = 0;
            pnlTipoDocumento.Tag = "campo";
            // 
            // cmbTipoDocumento
            // 
            cmbTipoDocumento.Name = "cmbTipoDocumento";
            cmbTipoDocumento.BackColor = Color.White;
            cmbTipoDocumento.Dock = DockStyle.Fill;
            cmbTipoDocumento.ForeColor = Color.FromArgb(31, 41, 55);
            cmbTipoDocumento.TabIndex = 0;
            cmbTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoDocumento.FlatStyle = FlatStyle.Flat;
            cmbTipoDocumento.FormattingEnabled = true;
            cmbTipoDocumento.Items.AddRange(new object[] { "CC - Cédula de Ciudadanía", "CE - Cédula de Extranjería", "TI - Tarjeta de Identidad", "PA - Pasaporte", "DNI - Documento Nacional de Identidad" });
            tlpCampos.SetColumnSpan(pnlTipoDocumento, 2);
            // 
            // lblDocumento
            // 
            lblDocumento.Name = "lblDocumento";
            lblDocumento.AutoSize = true;
            lblDocumento.ForeColor = Color.FromArgb(107, 114, 128);
            lblDocumento.Margin = new Padding(0, 0, 0, 3);
            lblDocumento.TabIndex = 92;
            lblDocumento.Text = "Documento";
            // 
            // pnlDocumento
            // 
            pnlDocumento.Controls.Add(txtDocumento);
            pnlDocumento.Name = "pnlDocumento";
            pnlDocumento.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlDocumento.BackColor = Color.White;
            pnlDocumento.Margin = new Padding(0, 0, 12, 12);
            pnlDocumento.Padding = new Padding(10, 8, 10, 6);
            pnlDocumento.Size = new Size(300, 36);
            pnlDocumento.TabIndex = 1;
            pnlDocumento.Tag = "campo";
            // 
            // txtDocumento
            // 
            txtDocumento.Name = "txtDocumento";
            txtDocumento.BackColor = Color.White;
            txtDocumento.Dock = DockStyle.Fill;
            txtDocumento.ForeColor = Color.FromArgb(31, 41, 55);
            txtDocumento.TabIndex = 0;
            txtDocumento.BorderStyle = BorderStyle.None;
            txtDocumento.MaxLength = 20;
            txtDocumento.Leave += txtDocumento_Leave;
            // 
            // lblNombre
            // 
            lblNombre.Name = "lblNombre";
            lblNombre.AutoSize = true;
            lblNombre.ForeColor = Color.FromArgb(107, 114, 128);
            lblNombre.Margin = new Padding(0, 0, 0, 3);
            lblNombre.TabIndex = 92;
            lblNombre.Text = "Nombre";
            // 
            // pnlNombre
            // 
            pnlNombre.Controls.Add(txtNombre);
            pnlNombre.Name = "pnlNombre";
            pnlNombre.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlNombre.BackColor = Color.White;
            pnlNombre.Margin = new Padding(0, 0, 12, 12);
            pnlNombre.Padding = new Padding(10, 8, 10, 6);
            pnlNombre.Size = new Size(300, 36);
            pnlNombre.TabIndex = 2;
            pnlNombre.Tag = "campo";
            // 
            // txtNombre
            // 
            txtNombre.Name = "txtNombre";
            txtNombre.BackColor = Color.White;
            txtNombre.Dock = DockStyle.Fill;
            txtNombre.ForeColor = Color.FromArgb(31, 41, 55);
            txtNombre.TabIndex = 0;
            txtNombre.BorderStyle = BorderStyle.None;
            txtNombre.CharacterCasing = CharacterCasing.Upper;
            txtNombre.MaxLength = 45;
            // 
            // lblApellido
            // 
            lblApellido.Name = "lblApellido";
            lblApellido.AutoSize = true;
            lblApellido.ForeColor = Color.FromArgb(107, 114, 128);
            lblApellido.Margin = new Padding(8, 0, 0, 3);
            lblApellido.TabIndex = 92;
            lblApellido.Text = "Apellidos";
            // 
            // pnlApellido
            // 
            pnlApellido.Controls.Add(txtApellido);
            pnlApellido.Name = "pnlApellido";
            pnlApellido.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlApellido.BackColor = Color.White;
            pnlApellido.Margin = new Padding(12, 0, 0, 12);
            pnlApellido.Padding = new Padding(10, 8, 10, 6);
            pnlApellido.Size = new Size(300, 36);
            pnlApellido.TabIndex = 3;
            pnlApellido.Tag = "campo";
            // 
            // txtApellido
            // 
            txtApellido.Name = "txtApellido";
            txtApellido.BackColor = Color.White;
            txtApellido.Dock = DockStyle.Fill;
            txtApellido.ForeColor = Color.FromArgb(31, 41, 55);
            txtApellido.TabIndex = 0;
            txtApellido.BorderStyle = BorderStyle.None;
            txtApellido.CharacterCasing = CharacterCasing.Upper;
            txtApellido.MaxLength = 100;
            // 
            // lblTelefono
            // 
            lblTelefono.Name = "lblTelefono";
            lblTelefono.AutoSize = true;
            lblTelefono.ForeColor = Color.FromArgb(107, 114, 128);
            lblTelefono.Margin = new Padding(8, 0, 0, 3);
            lblTelefono.TabIndex = 92;
            lblTelefono.Text = "Teléfono";
            // 
            // pnlTelefono
            // 
            pnlTelefono.Controls.Add(txtTelefono);
            pnlTelefono.Name = "pnlTelefono";
            pnlTelefono.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlTelefono.BackColor = Color.White;
            pnlTelefono.Margin = new Padding(12, 0, 0, 12);
            pnlTelefono.Padding = new Padding(10, 8, 10, 6);
            pnlTelefono.Size = new Size(300, 36);
            pnlTelefono.TabIndex = 4;
            pnlTelefono.Tag = "campo";
            // 
            // txtTelefono
            // 
            txtTelefono.Name = "txtTelefono";
            txtTelefono.BackColor = Color.White;
            txtTelefono.Dock = DockStyle.Fill;
            txtTelefono.ForeColor = Color.FromArgb(31, 41, 55);
            txtTelefono.TabIndex = 0;
            txtTelefono.BorderStyle = BorderStyle.None;
            txtTelefono.MaxLength = 15;
            // 
            // chkMovilidad
            // 
            chkMovilidad.Name = "chkMovilidad";
            chkMovilidad.AutoSize = true;
            chkMovilidad.ForeColor = Color.FromArgb(31, 41, 55);
            chkMovilidad.Margin = new Padding(2, 2, 0, 16);
            chkMovilidad.TabIndex = 5;
            chkMovilidad.Text = "Movilidad reducida";
            chkMovilidad.UseVisualStyleBackColor = true;
            tlpCampos.SetColumnSpan(chkMovilidad, 2);
            // 
            // lblVisita
            // 
            lblVisita.Name = "lblVisita";
            lblVisita.AutoSize = true;
            lblVisita.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblVisita.ForeColor = Color.FromArgb(31, 41, 55);
            lblVisita.Margin = new Padding(0, 0, 0, 10);
            lblVisita.TabIndex = 91;
            lblVisita.Text = "Visita a";
            tlpCampos.SetColumnSpan(lblVisita, 2);
            // 
            // lblResidente
            // 
            lblResidente.Name = "lblResidente";
            lblResidente.AutoSize = true;
            lblResidente.ForeColor = Color.FromArgb(107, 114, 128);
            lblResidente.Margin = new Padding(0, 0, 0, 3);
            lblResidente.TabIndex = 92;
            lblResidente.Text = "Residente";
            tlpCampos.SetColumnSpan(lblResidente, 2);
            // 
            // pnlResidente
            // 
            pnlResidente.Controls.Add(cmbResidente);
            pnlResidente.Name = "pnlResidente";
            pnlResidente.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlResidente.BackColor = Color.White;
            pnlResidente.Margin = new Padding(0, 0, 0, 12);
            pnlResidente.Padding = new Padding(6, 4, 4, 3);
            pnlResidente.Size = new Size(300, 36);
            pnlResidente.TabIndex = 6;
            pnlResidente.Tag = "campo";
            // 
            // cmbResidente
            // 
            cmbResidente.Name = "cmbResidente";
            cmbResidente.BackColor = Color.White;
            cmbResidente.Dock = DockStyle.Fill;
            cmbResidente.ForeColor = Color.FromArgb(31, 41, 55);
            cmbResidente.TabIndex = 0;
            cmbResidente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResidente.FlatStyle = FlatStyle.Flat;
            cmbResidente.FormattingEnabled = true;
            cmbResidente.SelectedIndexChanged += cmbResidente_SelectedIndexChanged;
            tlpCampos.SetColumnSpan(pnlResidente, 2);
            // 
            // lblVivienda
            // 
            lblVivienda.Name = "lblVivienda";
            lblVivienda.AutoSize = true;
            lblVivienda.ForeColor = Color.FromArgb(107, 114, 128);
            lblVivienda.Margin = new Padding(0, 0, 0, 3);
            lblVivienda.TabIndex = 92;
            lblVivienda.Text = "Vivienda";
            tlpCampos.SetColumnSpan(lblVivienda, 2);
            // 
            // pnlVivienda
            // 
            pnlVivienda.Controls.Add(cmbVivienda);
            pnlVivienda.Name = "pnlVivienda";
            pnlVivienda.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlVivienda.BackColor = Color.White;
            pnlVivienda.Margin = new Padding(0, 0, 0, 12);
            pnlVivienda.Padding = new Padding(6, 4, 4, 3);
            pnlVivienda.Size = new Size(300, 36);
            pnlVivienda.TabIndex = 7;
            pnlVivienda.Tag = "campo";
            // 
            // cmbVivienda
            // 
            cmbVivienda.Name = "cmbVivienda";
            cmbVivienda.BackColor = Color.White;
            cmbVivienda.Dock = DockStyle.Fill;
            cmbVivienda.ForeColor = Color.FromArgb(31, 41, 55);
            cmbVivienda.TabIndex = 0;
            cmbVivienda.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVivienda.FlatStyle = FlatStyle.Flat;
            cmbVivienda.FormattingEnabled = true;
            tlpCampos.SetColumnSpan(pnlVivienda, 2);
            // 
            // flpComoLlega
            // 
            flpComoLlega.Controls.Add(lblComoLlega);
            flpComoLlega.Controls.Add(rbAPie);
            flpComoLlega.Controls.Add(rbVehiculo);
            flpComoLlega.Name = "flpComoLlega";
            flpComoLlega.AutoSize = true;
            flpComoLlega.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpComoLlega.Margin = new Padding(0, 2, 0, 16);
            flpComoLlega.TabIndex = 8;
            flpComoLlega.WrapContents = false;
            tlpCampos.SetColumnSpan(flpComoLlega, 2);
            // 
            // lblComoLlega
            // 
            lblComoLlega.Name = "lblComoLlega";
            lblComoLlega.AutoSize = true;
            lblComoLlega.ForeColor = Color.FromArgb(107, 114, 128);
            lblComoLlega.Margin = new Padding(0, 2, 16, 0);
            lblComoLlega.TabIndex = 92;
            lblComoLlega.Text = "¿Cómo llega?";
            // 
            // rbAPie
            // 
            rbAPie.Name = "rbAPie";
            rbAPie.AutoSize = true;
            rbAPie.Checked = true;
            rbAPie.ForeColor = Color.FromArgb(31, 41, 55);
            rbAPie.Margin = new Padding(0, 0, 16, 0);
            rbAPie.TabIndex = 0;
            rbAPie.TabStop = true;
            rbAPie.Text = "A pie";
            rbAPie.UseVisualStyleBackColor = true;
            // 
            // rbVehiculo
            // 
            rbVehiculo.Name = "rbVehiculo";
            rbVehiculo.AutoSize = true;
            rbVehiculo.ForeColor = Color.FromArgb(31, 41, 55);
            rbVehiculo.Margin = new Padding(0);
            rbVehiculo.TabIndex = 1;
            rbVehiculo.Text = "En vehículo";
            rbVehiculo.UseVisualStyleBackColor = true;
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
            btnRegistrarIngreso.Margin = new Padding(0, 0, 12, 0);
            btnRegistrarIngreso.Size = new Size(226, 40);
            btnRegistrarIngreso.TabIndex = 9;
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
            btnLimpiar.Margin = new Padding(12, 0, 0, 0);
            btnLimpiar.Size = new Size(226, 40);
            btnLimpiar.TabIndex = 10;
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
            pnlLista.Size = new Size(900, 680);
            pnlLista.TabIndex = 1;
            // 
            // tlpLista
            // 
            tlpLista.Controls.Add(pnlBuscar, 0, 0);
            tlpLista.Controls.Add(btnRegistrarSalida, 1, 0);
            tlpLista.Controls.Add(dgvVisitas, 0, 1);
            tlpLista.Name = "tlpLista";
            tlpLista.ColumnCount = 2;
            tlpLista.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLista.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 202F));
            tlpLista.RowCount = 2;
            tlpLista.RowStyles.Add(new RowStyle());
            tlpLista.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLista.Dock = DockStyle.Fill;
            tlpLista.Size = new Size(852, 632);
            tlpLista.TabIndex = 0;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Controls.Add(lblLupa);
            pnlBuscar.Controls.Add(cmbOrdenar);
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
            txtBuscar.PlaceholderText = "Buscar por documento o nombre";
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // cmbOrdenar
            // 
            cmbOrdenar.Dock = DockStyle.Right;
            cmbOrdenar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrdenar.FlatStyle = FlatStyle.Flat;
            cmbOrdenar.FormattingEnabled = true;
            cmbOrdenar.Items.AddRange(new object[] { "Más recientes", "Doc. visitante", "Doc. residente" });
            cmbOrdenar.Name = "cmbOrdenar";
            cmbOrdenar.Size = new Size(140, 28);
            cmbOrdenar.TabIndex = 2;
            cmbOrdenar.SelectedIndexChanged += cmbOrdenar_SelectedIndexChanged;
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
            // dgvVisitas
            // 
            dgvVisitas.AllowUserToAddRows = false;
            dgvVisitas.AllowUserToDeleteRows = false;
            dgvVisitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVisitas.Columns.AddRange(new DataGridViewColumn[] { colId, colDocVisitante, colVisitante, colDocVisitado, colVisitado, colVivienda, colIngreso, colSalida, colTiempo });
            dgvVisitas.MultiSelect = false;
            dgvVisitas.Name = "dgvVisitas";
            dgvVisitas.ReadOnly = true;
            dgvVisitas.RowHeadersVisible = false;
            dgvVisitas.RowHeadersWidth = 51;
            dgvVisitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVisitas.CellClick += dgvVisitas_CellClick;
            dgvVisitas.Dock = DockStyle.Fill;
            dgvVisitas.Margin = new Padding(0);
            dgvVisitas.TabIndex = 2;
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
            // colDocVisitante
            // 
            colDocVisitante.DataPropertyName = "PersonaVisitante";
            colDocVisitante.FillWeight = 108F;
            colDocVisitante.HeaderText = "Doc. visitante";
            colDocVisitante.MinimumWidth = 96;
            colDocVisitante.Name = "colDocVisitante";
            colDocVisitante.ReadOnly = true;
            // 
            // colVisitante
            // 
            colVisitante.DataPropertyName = "NombreVisitante";
            colVisitante.FillWeight = 108F;
            colVisitante.HeaderText = "Visitante";
            colVisitante.MinimumWidth = 84;
            colVisitante.Name = "colVisitante";
            colVisitante.ReadOnly = true;
            // 
            // colDocVisitado
            // 
            colDocVisitado.DataPropertyName = "PersonaVisitada";
            colDocVisitado.FillWeight = 88F;
            colDocVisitado.HeaderText = "Doc. residente";
            colDocVisitado.MinimumWidth = 90;
            colDocVisitado.Name = "colDocVisitado";
            colDocVisitado.ReadOnly = true;
            // 
            // colVisitado
            // 
            colVisitado.DataPropertyName = "NombreVisitado";
            colVisitado.FillWeight = 108F;
            colVisitado.HeaderText = "Visita a";
            colVisitado.MinimumWidth = 84;
            colVisitado.Name = "colVisitado";
            colVisitado.ReadOnly = true;
            // 
            // colVivienda
            // 
            colVivienda.DataPropertyName = "IdVivienda";
            colVivienda.FillWeight = 84F;
            colVivienda.HeaderText = "Vivienda";
            colVivienda.MinimumWidth = 88;
            colVivienda.Name = "colVivienda";
            colVivienda.ReadOnly = true;
            // 
            // colIngreso
            // 
            colIngreso.DataPropertyName = "FechaIngreso";
            colIngreso.FillWeight = 106F;
            dataGridViewCellStyle1.Format = "dd/MM/yyyy\nhh:mm tt";
            colIngreso.DefaultCellStyle = dataGridViewCellStyle1;
            colIngreso.HeaderText = "Fecha ingreso";
            colIngreso.MinimumWidth = 100;
            colIngreso.Name = "colIngreso";
            colIngreso.ReadOnly = true;
            // 
            // colSalida
            // 
            colSalida.DataPropertyName = "FechaSalida";
            colSalida.FillWeight = 106F;
            dataGridViewCellStyle2.Format = "dd/MM/yyyy\nhh:mm tt";
            colSalida.DefaultCellStyle = dataGridViewCellStyle2;
            colSalida.HeaderText = "Fecha salida";
            colSalida.MinimumWidth = 100;
            colSalida.Name = "colSalida";
            colSalida.ReadOnly = true;
            // 
            // colTiempo
            // 
            colTiempo.DataPropertyName = "TiempoVisita";
            colTiempo.FillWeight = 106F;
            estiloTiempo.Format = "d'd 'hh'h 'mm'm'";
            colTiempo.DefaultCellStyle = estiloTiempo;
            colTiempo.HeaderText = "Tiempo";
            colTiempo.MinimumWidth = 84;
            colTiempo.Name = "colTiempo";
            colTiempo.ReadOnly = true;
            tlpLista.SetColumnSpan(dgvVisitas, 2);
            // 
            // pnlPagina
            // 
            pnlPagina.Controls.Add(tlpPrincipal);
            pnlPagina.Name = "pnlPagina";
            pnlPagina.AutoScroll = true;
            pnlPagina.AutoScrollMinSize = new Size(1260, 780);
            pnlPagina.Dock = DockStyle.Fill;
            pnlPagina.Size = new Size(1500, 820);
            pnlPagina.TabIndex = 0;
            // 
            // FrVisitas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            Controls.Add(pnlPagina);
            ClientSize = new Size(1500, 820);
            Text = "Visitas";
            Activated += FrVisitas_Activated;
            Load += FrVisitas_Load;
            Name = "FrVisitas";
            tlpPrincipal.ResumeLayout(false);
            tlpPrincipal.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            tlpCampos.ResumeLayout(false);
            tlpCampos.PerformLayout();
            pnlTipoDocumento.ResumeLayout(false);
            pnlTipoDocumento.PerformLayout();
            pnlDocumento.ResumeLayout(false);
            pnlDocumento.PerformLayout();
            pnlNombre.ResumeLayout(false);
            pnlNombre.PerformLayout();
            pnlApellido.ResumeLayout(false);
            pnlApellido.PerformLayout();
            pnlTelefono.ResumeLayout(false);
            pnlTelefono.PerformLayout();
            pnlResidente.ResumeLayout(false);
            pnlResidente.PerformLayout();
            pnlVivienda.ResumeLayout(false);
            pnlVivienda.PerformLayout();
            flpComoLlega.ResumeLayout(false);
            flpComoLlega.PerformLayout();
            pnlLista.ResumeLayout(false);
            pnlLista.PerformLayout();
            tlpLista.ResumeLayout(false);
            tlpLista.PerformLayout();
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlPagina.ResumeLayout(false);
            pnlPagina.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVisitas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tlpPrincipal;
        private Label lblTituloPagina;
        private Panel pnlFormulario;
        private TableLayoutPanel tlpCampos;
        private Label lblVisitante;
        private Label lblTipoDocumento;
        private Panel pnlTipoDocumento;
        private ComboBox cmbTipoDocumento;
        private Label lblDocumento;
        private Panel pnlDocumento;
        private TextBox txtDocumento;
        private Label lblNombre;
        private Panel pnlNombre;
        private TextBox txtNombre;
        private Label lblApellido;
        private Panel pnlApellido;
        private TextBox txtApellido;
        private Label lblTelefono;
        private Panel pnlTelefono;
        private TextBox txtTelefono;
        private CheckBox chkMovilidad;
        private Label lblVisita;
        private Label lblResidente;
        private Panel pnlResidente;
        private ComboBox cmbResidente;
        private Label lblVivienda;
        private Panel pnlVivienda;
        private ComboBox cmbVivienda;
        private FlowLayoutPanel flpComoLlega;
        private Label lblComoLlega;
        private RadioButton rbAPie;
        private RadioButton rbVehiculo;
        private Button btnRegistrarIngreso;
        private Button btnLimpiar;
        private Panel pnlLista;
        private TableLayoutPanel tlpLista;
        private Panel pnlBuscar;
        private TextBox txtBuscar;
        private ComboBox cmbOrdenar;
        private Label lblLupa;
        private Button btnRegistrarSalida;
        private DataGridView dgvVisitas;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colDocVisitante;
        private DataGridViewTextBoxColumn colVisitante;
        private DataGridViewTextBoxColumn colDocVisitado;
        private DataGridViewTextBoxColumn colVisitado;
        private DataGridViewTextBoxColumn colVivienda;
        private DataGridViewTextBoxColumn colIngreso;
        private DataGridViewTextBoxColumn colSalida;
        private DataGridViewTextBoxColumn colTiempo;
        private Panel pnlPagina;
    }
}
