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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tlpPrincipal = new TableLayoutPanel();
            lblTituloPagina = new Label();
            pnlFormulario = new Panel();
            tlpCampos = new TableLayoutPanel();
            lblVisitante = new Label();
            lblTipoDocumento = new Label();
            pnlTipoDocumento = new Panel();
            cmbTipoDocumento = new ComboBox();
            lblDocumento = new Label();
            lblTelefono = new Label();
            pnlDocumento = new Panel();
            txtDocumento = new TextBox();
            pnlTelefono = new Panel();
            txtTelefono = new TextBox();
            lblNombre = new Label();
            lblApellido = new Label();
            pnlNombre = new Panel();
            txtNombre = new TextBox();
            pnlApellido = new Panel();
            txtApellido = new TextBox();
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
            lblLupa = new Label();
            cmbOrdenar = new ComboBox();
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
            pnlTelefono.SuspendLayout();
            pnlNombre.SuspendLayout();
            pnlApellido.SuspendLayout();
            pnlResidente.SuspendLayout();
            pnlVivienda.SuspendLayout();
            flpComoLlega.SuspendLayout();
            pnlLista.SuspendLayout();
            tlpLista.SuspendLayout();
            pnlBuscar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVisitas).BeginInit();
            pnlPagina.SuspendLayout();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.ColumnCount = 2;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tlpPrincipal.Controls.Add(lblTituloPagina, 0, 0);
            tlpPrincipal.Controls.Add(pnlFormulario, 0, 1);
            tlpPrincipal.Controls.Add(pnlLista, 1, 1);
            tlpPrincipal.Dock = DockStyle.Fill;
            tlpPrincipal.Location = new Point(0, 0);
            tlpPrincipal.Name = "tlpPrincipal";
            tlpPrincipal.Padding = new Padding(32, 22, 32, 32);
            tlpPrincipal.RowCount = 2;
            tlpPrincipal.RowStyles.Add(new RowStyle());
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPrincipal.Size = new Size(1500, 820);
            tlpPrincipal.TabIndex = 0;
            // 
            // lblTituloPagina
            // 
            lblTituloPagina.AutoSize = true;
            tlpPrincipal.SetColumnSpan(lblTituloPagina, 2);
            lblTituloPagina.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTituloPagina.ForeColor = Color.FromArgb(31, 41, 55);
            lblTituloPagina.Location = new Point(32, 22);
            lblTituloPagina.Margin = new Padding(0, 0, 0, 20);
            lblTituloPagina.Name = "lblTituloPagina";
            lblTituloPagina.Size = new Size(105, 40);
            lblTituloPagina.TabIndex = 90;
            lblTituloPagina.Text = "Visitas";
            // 
            // pnlFormulario
            // 
            pnlFormulario.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFormulario.AutoSize = true;
            pnlFormulario.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.Controls.Add(tlpCampos);
            pnlFormulario.Location = new Point(32, 82);
            pnlFormulario.Margin = new Padding(0, 0, 24, 0);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Padding = new Padding(28, 20, 28, 24);
            pnlFormulario.Size = new Size(464, 593);
            pnlFormulario.TabIndex = 0;
            // 
            // tlpCampos
            // 
            tlpCampos.AutoSize = true;
            tlpCampos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCampos.ColumnCount = 2;
            tlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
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
            tlpCampos.Dock = DockStyle.Top;
            tlpCampos.Location = new Point(28, 20);
            tlpCampos.Name = "tlpCampos";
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
            tlpCampos.Size = new Size(408, 549);
            tlpCampos.TabIndex = 0;
            // 
            // lblVisitante
            // 
            lblVisitante.AutoSize = true;
            tlpCampos.SetColumnSpan(lblVisitante, 2);
            lblVisitante.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblVisitante.ForeColor = Color.FromArgb(31, 41, 55);
            lblVisitante.Location = new Point(0, 0);
            lblVisitante.Margin = new Padding(0, 0, 0, 10);
            lblVisitante.Name = "lblVisitante";
            lblVisitante.Size = new Size(89, 25);
            lblVisitante.TabIndex = 91;
            lblVisitante.Text = "Visitante";
            // 
            // lblTipoDocumento
            // 
            lblTipoDocumento.AutoSize = true;
            tlpCampos.SetColumnSpan(lblTipoDocumento, 2);
            lblTipoDocumento.ForeColor = Color.FromArgb(107, 114, 128);
            lblTipoDocumento.Location = new Point(0, 35);
            lblTipoDocumento.Margin = new Padding(0, 0, 0, 3);
            lblTipoDocumento.Name = "lblTipoDocumento";
            lblTipoDocumento.Size = new Size(140, 20);
            lblTipoDocumento.TabIndex = 92;
            lblTipoDocumento.Text = "Tipo de documento";
            // 
            // pnlTipoDocumento
            // 
            pnlTipoDocumento.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlTipoDocumento.BackColor = Color.White;
            tlpCampos.SetColumnSpan(pnlTipoDocumento, 2);
            pnlTipoDocumento.Controls.Add(cmbTipoDocumento);
            pnlTipoDocumento.Location = new Point(0, 58);
            pnlTipoDocumento.Margin = new Padding(0, 0, 0, 12);
            pnlTipoDocumento.Name = "pnlTipoDocumento";
            pnlTipoDocumento.Padding = new Padding(6, 4, 4, 3);
            pnlTipoDocumento.Size = new Size(408, 36);
            pnlTipoDocumento.TabIndex = 0;
            pnlTipoDocumento.Tag = "campo";
            // 
            // cmbTipoDocumento
            // 
            cmbTipoDocumento.BackColor = Color.White;
            cmbTipoDocumento.Dock = DockStyle.Fill;
            cmbTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoDocumento.FlatStyle = FlatStyle.Flat;
            cmbTipoDocumento.ForeColor = Color.FromArgb(31, 41, 55);
            cmbTipoDocumento.FormattingEnabled = true;
            cmbTipoDocumento.Items.AddRange(new object[] { "CC - Cédula de Ciudadanía", "CE - Cédula de Extranjería", "TI - Tarjeta de Identidad", "PA - Pasaporte", "DNI - Documento Nacional de Identidad" });
            cmbTipoDocumento.Location = new Point(6, 4);
            cmbTipoDocumento.Name = "cmbTipoDocumento";
            cmbTipoDocumento.Size = new Size(398, 28);
            cmbTipoDocumento.TabIndex = 0;
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.ForeColor = Color.FromArgb(107, 114, 128);
            lblDocumento.Location = new Point(0, 106);
            lblDocumento.Margin = new Padding(0, 0, 0, 3);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(87, 20);
            lblDocumento.TabIndex = 92;
            lblDocumento.Text = "Documento";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.ForeColor = Color.FromArgb(107, 114, 128);
            lblTelefono.Location = new Point(212, 106);
            lblTelefono.Margin = new Padding(8, 0, 0, 3);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(67, 20);
            lblTelefono.TabIndex = 92;
            lblTelefono.Text = "Teléfono";
            // 
            // pnlDocumento
            // 
            pnlDocumento.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlDocumento.BackColor = Color.White;
            pnlDocumento.Controls.Add(txtDocumento);
            pnlDocumento.Location = new Point(0, 129);
            pnlDocumento.Margin = new Padding(0, 0, 12, 12);
            pnlDocumento.Name = "pnlDocumento";
            pnlDocumento.Padding = new Padding(10, 8, 10, 6);
            pnlDocumento.Size = new Size(192, 36);
            pnlDocumento.TabIndex = 1;
            pnlDocumento.Tag = "campo";
            // 
            // txtDocumento
            // 
            txtDocumento.BackColor = Color.White;
            txtDocumento.BorderStyle = BorderStyle.None;
            txtDocumento.Dock = DockStyle.Fill;
            txtDocumento.ForeColor = Color.FromArgb(31, 41, 55);
            txtDocumento.Location = new Point(10, 8);
            txtDocumento.MaxLength = 20;
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(172, 20);
            txtDocumento.TabIndex = 0;
            // 
            // pnlTelefono
            // 
            pnlTelefono.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlTelefono.BackColor = Color.White;
            pnlTelefono.Controls.Add(txtTelefono);
            pnlTelefono.Location = new Point(216, 129);
            pnlTelefono.Margin = new Padding(12, 0, 0, 12);
            pnlTelefono.Name = "pnlTelefono";
            pnlTelefono.Padding = new Padding(10, 8, 10, 6);
            pnlTelefono.Size = new Size(192, 36);
            pnlTelefono.TabIndex = 4;
            pnlTelefono.Tag = "campo";
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = Color.White;
            txtTelefono.BorderStyle = BorderStyle.None;
            txtTelefono.Dock = DockStyle.Fill;
            txtTelefono.ForeColor = Color.FromArgb(31, 41, 55);
            txtTelefono.Location = new Point(10, 8);
            txtTelefono.MaxLength = 15;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(172, 20);
            txtTelefono.TabIndex = 0;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.ForeColor = Color.FromArgb(107, 114, 128);
            lblNombre.Location = new Point(0, 177);
            lblNombre.Margin = new Padding(0, 0, 0, 3);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 92;
            lblNombre.Text = "Nombre";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.ForeColor = Color.FromArgb(107, 114, 128);
            lblApellido.Location = new Point(212, 177);
            lblApellido.Margin = new Padding(8, 0, 0, 3);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(72, 20);
            lblApellido.TabIndex = 92;
            lblApellido.Text = "Apellidos";
            // 
            // pnlNombre
            // 
            pnlNombre.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlNombre.BackColor = Color.White;
            pnlNombre.Controls.Add(txtNombre);
            pnlNombre.Location = new Point(0, 200);
            pnlNombre.Margin = new Padding(0, 0, 12, 12);
            pnlNombre.Name = "pnlNombre";
            pnlNombre.Padding = new Padding(10, 8, 10, 6);
            pnlNombre.Size = new Size(192, 36);
            pnlNombre.TabIndex = 2;
            pnlNombre.Tag = "campo";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.None;
            txtNombre.CharacterCasing = CharacterCasing.Upper;
            txtNombre.Dock = DockStyle.Fill;
            txtNombre.ForeColor = Color.FromArgb(31, 41, 55);
            txtNombre.Location = new Point(10, 8);
            txtNombre.MaxLength = 45;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(172, 20);
            txtNombre.TabIndex = 0;
            // 
            // pnlApellido
            // 
            pnlApellido.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlApellido.BackColor = Color.White;
            pnlApellido.Controls.Add(txtApellido);
            pnlApellido.Location = new Point(216, 200);
            pnlApellido.Margin = new Padding(12, 0, 0, 12);
            pnlApellido.Name = "pnlApellido";
            pnlApellido.Padding = new Padding(10, 8, 10, 6);
            pnlApellido.Size = new Size(192, 36);
            pnlApellido.TabIndex = 3;
            pnlApellido.Tag = "campo";
            // 
            // txtApellido
            // 
            txtApellido.BackColor = Color.White;
            txtApellido.BorderStyle = BorderStyle.None;
            txtApellido.CharacterCasing = CharacterCasing.Upper;
            txtApellido.Dock = DockStyle.Fill;
            txtApellido.ForeColor = Color.FromArgb(31, 41, 55);
            txtApellido.Location = new Point(10, 8);
            txtApellido.MaxLength = 100;
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(172, 20);
            txtApellido.TabIndex = 0;
            // 
            // chkMovilidad
            // 
            chkMovilidad.AutoSize = true;
            tlpCampos.SetColumnSpan(chkMovilidad, 2);
            chkMovilidad.ForeColor = Color.FromArgb(31, 41, 55);
            chkMovilidad.Location = new Point(2, 250);
            chkMovilidad.Margin = new Padding(2, 2, 0, 16);
            chkMovilidad.Name = "chkMovilidad";
            chkMovilidad.Size = new Size(160, 24);
            chkMovilidad.TabIndex = 5;
            chkMovilidad.Text = "Movilidad reducida";
            chkMovilidad.UseVisualStyleBackColor = true;
            // 
            // lblVisita
            // 
            lblVisita.AutoSize = true;
            tlpCampos.SetColumnSpan(lblVisita, 2);
            lblVisita.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblVisita.ForeColor = Color.FromArgb(31, 41, 55);
            lblVisita.Location = new Point(0, 290);
            lblVisita.Margin = new Padding(0, 0, 0, 10);
            lblVisita.Name = "lblVisita";
            lblVisita.Size = new Size(75, 25);
            lblVisita.TabIndex = 91;
            lblVisita.Text = "Visita a";
            // 
            // lblResidente
            // 
            lblResidente.AutoSize = true;
            tlpCampos.SetColumnSpan(lblResidente, 2);
            lblResidente.ForeColor = Color.FromArgb(107, 114, 128);
            lblResidente.Location = new Point(0, 325);
            lblResidente.Margin = new Padding(0, 0, 0, 3);
            lblResidente.Name = "lblResidente";
            lblResidente.Size = new Size(74, 20);
            lblResidente.TabIndex = 92;
            lblResidente.Text = "Residente";
            // 
            // pnlResidente
            // 
            pnlResidente.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlResidente.BackColor = Color.White;
            tlpCampos.SetColumnSpan(pnlResidente, 2);
            pnlResidente.Controls.Add(cmbResidente);
            pnlResidente.Location = new Point(0, 348);
            pnlResidente.Margin = new Padding(0, 0, 0, 12);
            pnlResidente.Name = "pnlResidente";
            pnlResidente.Padding = new Padding(6, 4, 4, 3);
            pnlResidente.Size = new Size(408, 36);
            pnlResidente.TabIndex = 6;
            pnlResidente.Tag = "campo";
            // 
            // cmbResidente
            // 
            cmbResidente.BackColor = Color.White;
            cmbResidente.Dock = DockStyle.Fill;
            cmbResidente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResidente.FlatStyle = FlatStyle.Flat;
            cmbResidente.ForeColor = Color.FromArgb(31, 41, 55);
            cmbResidente.FormattingEnabled = true;
            cmbResidente.Location = new Point(6, 4);
            cmbResidente.Name = "cmbResidente";
            cmbResidente.Size = new Size(398, 28);
            cmbResidente.TabIndex = 0;
            cmbResidente.SelectedIndexChanged += cmbResidente_SelectedIndexChanged;
            // 
            // lblVivienda
            // 
            lblVivienda.AutoSize = true;
            tlpCampos.SetColumnSpan(lblVivienda, 2);
            lblVivienda.ForeColor = Color.FromArgb(107, 114, 128);
            lblVivienda.Location = new Point(0, 396);
            lblVivienda.Margin = new Padding(0, 0, 0, 3);
            lblVivienda.Name = "lblVivienda";
            lblVivienda.Size = new Size(66, 20);
            lblVivienda.TabIndex = 92;
            lblVivienda.Text = "Vivienda";
            // 
            // pnlVivienda
            // 
            pnlVivienda.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlVivienda.BackColor = Color.White;
            tlpCampos.SetColumnSpan(pnlVivienda, 2);
            pnlVivienda.Controls.Add(cmbVivienda);
            pnlVivienda.Location = new Point(0, 419);
            pnlVivienda.Margin = new Padding(0, 0, 0, 12);
            pnlVivienda.Name = "pnlVivienda";
            pnlVivienda.Padding = new Padding(6, 4, 4, 3);
            pnlVivienda.Size = new Size(408, 36);
            pnlVivienda.TabIndex = 7;
            pnlVivienda.Tag = "campo";
            // 
            // cmbVivienda
            // 
            cmbVivienda.BackColor = Color.White;
            cmbVivienda.Dock = DockStyle.Fill;
            cmbVivienda.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVivienda.FlatStyle = FlatStyle.Flat;
            cmbVivienda.ForeColor = Color.FromArgb(31, 41, 55);
            cmbVivienda.FormattingEnabled = true;
            cmbVivienda.Location = new Point(6, 4);
            cmbVivienda.Name = "cmbVivienda";
            cmbVivienda.Size = new Size(398, 28);
            cmbVivienda.TabIndex = 0;
            // 
            // flpComoLlega
            // 
            flpComoLlega.AutoSize = true;
            flpComoLlega.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCampos.SetColumnSpan(flpComoLlega, 2);
            flpComoLlega.Controls.Add(lblComoLlega);
            flpComoLlega.Controls.Add(rbAPie);
            flpComoLlega.Controls.Add(rbVehiculo);
            flpComoLlega.Location = new Point(0, 469);
            flpComoLlega.Margin = new Padding(0, 2, 0, 16);
            flpComoLlega.Name = "flpComoLlega";
            flpComoLlega.Size = new Size(302, 24);
            flpComoLlega.TabIndex = 8;
            flpComoLlega.WrapContents = false;
            // 
            // lblComoLlega
            // 
            lblComoLlega.AutoSize = true;
            lblComoLlega.ForeColor = Color.FromArgb(107, 114, 128);
            lblComoLlega.Location = new Point(0, 2);
            lblComoLlega.Margin = new Padding(0, 2, 16, 0);
            lblComoLlega.Name = "lblComoLlega";
            lblComoLlega.Size = new Size(100, 20);
            lblComoLlega.TabIndex = 92;
            lblComoLlega.Text = "¿Cómo llega?";
            // 
            // rbAPie
            // 
            rbAPie.AutoSize = true;
            rbAPie.Checked = true;
            rbAPie.ForeColor = Color.FromArgb(31, 41, 55);
            rbAPie.Location = new Point(116, 0);
            rbAPie.Margin = new Padding(0, 0, 16, 0);
            rbAPie.Name = "rbAPie";
            rbAPie.Size = new Size(65, 24);
            rbAPie.TabIndex = 0;
            rbAPie.TabStop = true;
            rbAPie.Text = "A pie";
            rbAPie.UseVisualStyleBackColor = true;
            // 
            // rbVehiculo
            // 
            rbVehiculo.AutoSize = true;
            rbVehiculo.ForeColor = Color.FromArgb(31, 41, 55);
            rbVehiculo.Location = new Point(197, 0);
            rbVehiculo.Margin = new Padding(0);
            rbVehiculo.Name = "rbVehiculo";
            rbVehiculo.Size = new Size(105, 24);
            rbVehiculo.TabIndex = 1;
            rbVehiculo.Text = "En vehículo";
            rbVehiculo.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarIngreso
            // 
            btnRegistrarIngreso.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRegistrarIngreso.BackColor = Color.FromArgb(30, 64, 130);
            btnRegistrarIngreso.FlatAppearance.BorderColor = Color.FromArgb(30, 64, 130);
            btnRegistrarIngreso.FlatStyle = FlatStyle.Flat;
            btnRegistrarIngreso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegistrarIngreso.ForeColor = Color.White;
            btnRegistrarIngreso.Location = new Point(0, 509);
            btnRegistrarIngreso.Margin = new Padding(0, 0, 12, 0);
            btnRegistrarIngreso.Name = "btnRegistrarIngreso";
            btnRegistrarIngreso.Size = new Size(192, 40);
            btnRegistrarIngreso.TabIndex = 9;
            btnRegistrarIngreso.Text = "Registrar ingreso";
            btnRegistrarIngreso.UseVisualStyleBackColor = false;
            btnRegistrarIngreso.Click += btnRegistrarIngreso_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnLimpiar.BackColor = Color.White;
            btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.FromArgb(31, 41, 55);
            btnLimpiar.Location = new Point(216, 509);
            btnLimpiar.Margin = new Padding(12, 0, 0, 0);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(192, 40);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // pnlLista
            // 
            pnlLista.BackColor = Color.White;
            pnlLista.Controls.Add(tlpLista);
            pnlLista.Dock = DockStyle.Fill;
            pnlLista.Location = new Point(520, 82);
            pnlLista.Margin = new Padding(0);
            pnlLista.Name = "pnlLista";
            pnlLista.Padding = new Padding(24);
            pnlLista.Size = new Size(948, 706);
            pnlLista.TabIndex = 1;
            // 
            // tlpLista
            // 
            tlpLista.ColumnCount = 2;
            tlpLista.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLista.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 202F));
            tlpLista.Controls.Add(pnlBuscar, 0, 0);
            tlpLista.Controls.Add(btnRegistrarSalida, 1, 0);
            tlpLista.Controls.Add(dgvVisitas, 0, 1);
            tlpLista.Dock = DockStyle.Fill;
            tlpLista.Location = new Point(24, 24);
            tlpLista.Name = "tlpLista";
            tlpLista.RowCount = 2;
            tlpLista.RowStyles.Add(new RowStyle());
            tlpLista.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLista.Size = new Size(900, 658);
            tlpLista.TabIndex = 0;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlBuscar.BackColor = Color.White;
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Controls.Add(lblLupa);
            pnlBuscar.Controls.Add(cmbOrdenar);
            pnlBuscar.Location = new Point(0, 0);
            pnlBuscar.Margin = new Padding(0, 0, 0, 14);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Padding = new Padding(8, 9, 10, 6);
            pnlBuscar.Size = new Size(698, 38);
            pnlBuscar.TabIndex = 0;
            pnlBuscar.Tag = "campo";
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = Color.White;
            txtBuscar.BorderStyle = BorderStyle.None;
            txtBuscar.Dock = DockStyle.Fill;
            txtBuscar.ForeColor = Color.FromArgb(31, 41, 55);
            txtBuscar.Location = new Point(38, 9);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por documento o nombre";
            txtBuscar.Size = new Size(510, 20);
            txtBuscar.TabIndex = 0;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblLupa
            // 
            lblLupa.Dock = DockStyle.Left;
            lblLupa.Font = new Font("Segoe MDL2 Assets", 9F);
            lblLupa.ForeColor = Color.FromArgb(107, 114, 128);
            lblLupa.Location = new Point(8, 9);
            lblLupa.Name = "lblLupa";
            lblLupa.Size = new Size(30, 23);
            lblLupa.TabIndex = 1;
            lblLupa.Text = "";
            lblLupa.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbOrdenar
            // 
            cmbOrdenar.Dock = DockStyle.Right;
            cmbOrdenar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrdenar.FlatStyle = FlatStyle.Flat;
            cmbOrdenar.FormattingEnabled = true;
            cmbOrdenar.Items.AddRange(new object[] { "Más recientes", "Doc. visitante", "Doc. residente" });
            cmbOrdenar.Location = new Point(548, 9);
            cmbOrdenar.Name = "cmbOrdenar";
            cmbOrdenar.Size = new Size(140, 28);
            cmbOrdenar.TabIndex = 2;
            cmbOrdenar.SelectedIndexChanged += cmbOrdenar_SelectedIndexChanged;
            // 
            // btnRegistrarSalida
            // 
            btnRegistrarSalida.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRegistrarSalida.BackColor = Color.White;
            btnRegistrarSalida.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnRegistrarSalida.FlatStyle = FlatStyle.Flat;
            btnRegistrarSalida.ForeColor = Color.FromArgb(31, 41, 55);
            btnRegistrarSalida.Location = new Point(714, 0);
            btnRegistrarSalida.Margin = new Padding(16, 0, 0, 14);
            btnRegistrarSalida.Name = "btnRegistrarSalida";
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
            dgvVisitas.ColumnHeadersHeight = 29;
            dgvVisitas.Columns.AddRange(new DataGridViewColumn[] { colId, colDocVisitante, colVisitante, colDocVisitado, colVisitado, colVivienda, colIngreso, colSalida, colTiempo });
            tlpLista.SetColumnSpan(dgvVisitas, 2);
            dgvVisitas.Dock = DockStyle.Fill;
            dgvVisitas.Location = new Point(0, 52);
            dgvVisitas.Margin = new Padding(0);
            dgvVisitas.MultiSelect = false;
            dgvVisitas.Name = "dgvVisitas";
            dgvVisitas.ReadOnly = true;
            dgvVisitas.RowHeadersVisible = false;
            dgvVisitas.RowHeadersWidth = 51;
            dgvVisitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVisitas.Size = new Size(900, 606);
            dgvVisitas.TabIndex = 2;
            dgvVisitas.CellClick += dgvVisitas_CellClick;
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
            dataGridViewCellStyle1.Format = "dd/MM/yyyy\nhh:mm tt";
            colIngreso.DefaultCellStyle = dataGridViewCellStyle1;
            colIngreso.FillWeight = 106F;
            colIngreso.HeaderText = "Fecha ingreso";
            colIngreso.MinimumWidth = 100;
            colIngreso.Name = "colIngreso";
            colIngreso.ReadOnly = true;
            // 
            // colSalida
            // 
            colSalida.DataPropertyName = "FechaSalida";
            dataGridViewCellStyle2.Format = "dd/MM/yyyy\nhh:mm tt";
            colSalida.DefaultCellStyle = dataGridViewCellStyle2;
            colSalida.FillWeight = 106F;
            colSalida.HeaderText = "Fecha salida";
            colSalida.MinimumWidth = 100;
            colSalida.Name = "colSalida";
            colSalida.ReadOnly = true;
            // 
            // colTiempo
            // 
            colTiempo.DataPropertyName = "TiempoVisita";
            dataGridViewCellStyle3.Format = "d'd 'hh'h 'mm'm'";
            colTiempo.DefaultCellStyle = dataGridViewCellStyle3;
            colTiempo.FillWeight = 106F;
            colTiempo.HeaderText = "Tiempo";
            colTiempo.MinimumWidth = 84;
            colTiempo.Name = "colTiempo";
            colTiempo.ReadOnly = true;
            // 
            // pnlPagina
            // 
            pnlPagina.AutoScroll = true;
            pnlPagina.AutoScrollMinSize = new Size(1260, 780);
            pnlPagina.Controls.Add(tlpPrincipal);
            pnlPagina.Dock = DockStyle.Fill;
            pnlPagina.Location = new Point(0, 0);
            pnlPagina.Name = "pnlPagina";
            pnlPagina.Size = new Size(1500, 820);
            pnlPagina.TabIndex = 0;
            // 
            // FrVisitas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1500, 820);
            Controls.Add(pnlPagina);
            Name = "FrVisitas";
            Text = "Visitas";
            Activated += FrVisitas_Activated;
            Load += FrVisitas_Load;
            tlpPrincipal.ResumeLayout(false);
            tlpPrincipal.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            tlpCampos.ResumeLayout(false);
            tlpCampos.PerformLayout();
            pnlTipoDocumento.ResumeLayout(false);
            pnlDocumento.ResumeLayout(false);
            pnlDocumento.PerformLayout();
            pnlTelefono.ResumeLayout(false);
            pnlTelefono.PerformLayout();
            pnlNombre.ResumeLayout(false);
            pnlNombre.PerformLayout();
            pnlApellido.ResumeLayout(false);
            pnlApellido.PerformLayout();
            pnlResidente.ResumeLayout(false);
            pnlVivienda.ResumeLayout(false);
            flpComoLlega.ResumeLayout(false);
            flpComoLlega.PerformLayout();
            pnlLista.ResumeLayout(false);
            tlpLista.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVisitas).EndInit();
            pnlPagina.ResumeLayout(false);
            ResumeLayout(false);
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
