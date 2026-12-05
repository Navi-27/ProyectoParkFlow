namespace ParkFlow.Presentacion
{
    partial class FrResidente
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tlpPrincipal = new TableLayoutPanel();
            lblTitulo = new Label();
            pnlFormulario = new Panel();
            tlpCampos = new TableLayoutPanel();
            label1 = new Label();
            pnlTipoDocumento = new Panel();
            cmbTipoDocumento = new ComboBox();
            label2 = new Label();
            pnlDocumento = new Panel();
            txtDocumento = new TextBox();
            label5 = new Label();
            pnlTelefono = new Panel();
            txtTelefono = new TextBox();
            label3 = new Label();
            pnlNombre = new Panel();
            txtNombre = new TextBox();
            label4 = new Label();
            pnlApellido = new Panel();
            txtApellido = new TextBox();
            label6 = new Label();
            pnlCorreo = new Panel();
            txtCorreo = new TextBox();
            chkMovilidad = new CheckBox();
            tlpBotones = new TableLayoutPanel();
            btnAgregar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            pnlLista = new Panel();
            tlpLista = new TableLayoutPanel();
            pnlBuscar = new Panel();
            txtBuscar = new TextBox();
            lblLupa = new Label();
            lblOrdenar = new Label();
            pnlOrdenar = new Panel();
            cmbOrdenar = new ComboBox();
            dgvResidentes = new DataGridView();
            colDocumento = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colApellido = new DataGridViewTextBoxColumn();
            colTelefono = new DataGridViewTextBoxColumn();
            colCorreo = new DataGridViewTextBoxColumn();
            colMovilidad = new DataGridViewTextBoxColumn();
            colVehiculos = new DataGridViewButtonColumn();
            tlpPrincipal.SuspendLayout();
            pnlFormulario.SuspendLayout();
            tlpCampos.SuspendLayout();
            pnlTipoDocumento.SuspendLayout();
            pnlDocumento.SuspendLayout();
            pnlTelefono.SuspendLayout();
            pnlNombre.SuspendLayout();
            pnlApellido.SuspendLayout();
            pnlCorreo.SuspendLayout();
            tlpBotones.SuspendLayout();
            pnlLista.SuspendLayout();
            tlpLista.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlOrdenar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResidentes).BeginInit();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.ColumnCount = 2;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61F));
            tlpPrincipal.Controls.Add(lblTitulo, 0, 0);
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
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            tlpPrincipal.SetColumnSpan(lblTitulo, 2);
            lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitulo.Location = new Point(32, 22);
            lblTitulo.Margin = new Padding(0, 0, 0, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(164, 40);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Residentes";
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
            pnlFormulario.Padding = new Padding(32, 28, 32, 32);
            pnlFormulario.Size = new Size(536, 506);
            pnlFormulario.TabIndex = 1;
            // 
            // tlpCampos
            // 
            tlpCampos.AutoSize = true;
            tlpCampos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCampos.ColumnCount = 2;
            tlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCampos.Controls.Add(label1, 0, 0);
            tlpCampos.Controls.Add(pnlTipoDocumento, 0, 1);
            tlpCampos.Controls.Add(label2, 0, 2);
            tlpCampos.Controls.Add(pnlDocumento, 0, 3);
            tlpCampos.Controls.Add(label5, 1, 2);
            tlpCampos.Controls.Add(pnlTelefono, 1, 3);
            tlpCampos.Controls.Add(label3, 0, 4);
            tlpCampos.Controls.Add(pnlNombre, 0, 5);
            tlpCampos.Controls.Add(label4, 1, 4);
            tlpCampos.Controls.Add(pnlApellido, 1, 5);
            tlpCampos.Controls.Add(label6, 0, 6);
            tlpCampos.Controls.Add(pnlCorreo, 0, 7);
            tlpCampos.Controls.Add(chkMovilidad, 0, 8);
            tlpCampos.Controls.Add(tlpBotones, 0, 9);
            tlpCampos.Dock = DockStyle.Top;
            tlpCampos.Location = new Point(32, 28);
            tlpCampos.Name = "tlpCampos";
            tlpCampos.RowCount = 10;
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
            tlpCampos.Size = new Size(472, 446);
            tlpCampos.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            tlpCampos.SetColumnSpan(label1, 2);
            label1.ForeColor = Color.FromArgb(107, 114, 128);
            label1.Location = new Point(0, 0);
            label1.Margin = new Padding(0, 0, 0, 3);
            label1.Name = "label1";
            label1.Size = new Size(140, 20);
            label1.TabIndex = 20;
            label1.Text = "Tipo de documento";
            // 
            // pnlTipoDocumento
            // 
            pnlTipoDocumento.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlTipoDocumento.BackColor = Color.White;
            tlpCampos.SetColumnSpan(pnlTipoDocumento, 2);
            pnlTipoDocumento.Controls.Add(cmbTipoDocumento);
            pnlTipoDocumento.Location = new Point(0, 23);
            pnlTipoDocumento.Margin = new Padding(0, 0, 0, 18);
            pnlTipoDocumento.Name = "pnlTipoDocumento";
            pnlTipoDocumento.Padding = new Padding(6, 4, 4, 3);
            pnlTipoDocumento.Size = new Size(472, 36);
            pnlTipoDocumento.TabIndex = 0;
            pnlTipoDocumento.Click += campo_Click;
            pnlTipoDocumento.Paint += campo_Paint;
            pnlTipoDocumento.Enter += campo_Redibujar;
            pnlTipoDocumento.Leave += campo_Redibujar;
            pnlTipoDocumento.Resize += campo_Redibujar;
            // 
            // cmbTipoDocumento
            // 
            cmbTipoDocumento.BackColor = Color.White;
            cmbTipoDocumento.Dock = DockStyle.Fill;
            cmbTipoDocumento.DrawMode = DrawMode.OwnerDrawFixed;
            cmbTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoDocumento.FlatStyle = FlatStyle.Flat;
            cmbTipoDocumento.ForeColor = Color.FromArgb(31, 41, 55);
            cmbTipoDocumento.FormattingEnabled = true;
            cmbTipoDocumento.ItemHeight = 22;
            cmbTipoDocumento.Items.AddRange(new object[] { "CC - Cédula de Ciudadanía", "CE - Cédula de Extranjería", "TI - Tarjeta de Identidad", "PA - Pasaporte", "DNI - Documento Nacional de Identidad" });
            cmbTipoDocumento.Location = new Point(6, 4);
            cmbTipoDocumento.Name = "cmbTipoDocumento";
            cmbTipoDocumento.Size = new Size(462, 28);
            cmbTipoDocumento.TabIndex = 0;
            cmbTipoDocumento.DrawItem += combo_DrawItem;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(107, 114, 128);
            label2.Location = new Point(0, 77);
            label2.Margin = new Padding(0, 0, 0, 3);
            label2.Name = "label2";
            label2.Size = new Size(87, 20);
            label2.TabIndex = 21;
            label2.Text = "Documento";
            // 
            // pnlDocumento
            // 
            pnlDocumento.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlDocumento.BackColor = Color.White;
            pnlDocumento.Controls.Add(txtDocumento);
            pnlDocumento.Location = new Point(0, 100);
            pnlDocumento.Margin = new Padding(0, 0, 12, 18);
            pnlDocumento.Name = "pnlDocumento";
            pnlDocumento.Padding = new Padding(10, 8, 10, 6);
            pnlDocumento.Size = new Size(224, 36);
            pnlDocumento.TabIndex = 1;
            pnlDocumento.Click += campo_Click;
            pnlDocumento.Paint += campo_Paint;
            pnlDocumento.Enter += campo_Redibujar;
            pnlDocumento.Leave += campo_Redibujar;
            pnlDocumento.Resize += campo_Redibujar;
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
            txtDocumento.Size = new Size(204, 20);
            txtDocumento.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(107, 114, 128);
            label5.Location = new Point(244, 77);
            label5.Margin = new Padding(8, 0, 0, 3);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 22;
            label5.Text = "Teléfono";
            // 
            // pnlTelefono
            // 
            pnlTelefono.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlTelefono.BackColor = Color.White;
            pnlTelefono.Controls.Add(txtTelefono);
            pnlTelefono.Location = new Point(248, 100);
            pnlTelefono.Margin = new Padding(12, 0, 0, 18);
            pnlTelefono.Name = "pnlTelefono";
            pnlTelefono.Padding = new Padding(10, 8, 10, 6);
            pnlTelefono.Size = new Size(224, 36);
            pnlTelefono.TabIndex = 2;
            pnlTelefono.Click += campo_Click;
            pnlTelefono.Paint += campo_Paint;
            pnlTelefono.Enter += campo_Redibujar;
            pnlTelefono.Leave += campo_Redibujar;
            pnlTelefono.Resize += campo_Redibujar;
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
            txtTelefono.Size = new Size(204, 20);
            txtTelefono.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(107, 114, 128);
            label3.Location = new Point(0, 154);
            label3.Margin = new Padding(0, 0, 0, 3);
            label3.Name = "label3";
            label3.Size = new Size(64, 20);
            label3.TabIndex = 23;
            label3.Text = "Nombre";
            // 
            // pnlNombre
            // 
            pnlNombre.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlNombre.BackColor = Color.White;
            pnlNombre.Controls.Add(txtNombre);
            pnlNombre.Location = new Point(0, 177);
            pnlNombre.Margin = new Padding(0, 0, 12, 18);
            pnlNombre.Name = "pnlNombre";
            pnlNombre.Padding = new Padding(10, 8, 10, 6);
            pnlNombre.Size = new Size(224, 36);
            pnlNombre.TabIndex = 3;
            pnlNombre.Click += campo_Click;
            pnlNombre.Paint += campo_Paint;
            pnlNombre.Enter += campo_Redibujar;
            pnlNombre.Leave += campo_Redibujar;
            pnlNombre.Resize += campo_Redibujar;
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
            txtNombre.Size = new Size(204, 20);
            txtNombre.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(107, 114, 128);
            label4.Location = new Point(244, 154);
            label4.Margin = new Padding(8, 0, 0, 3);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 24;
            label4.Text = "Apellidos";
            // 
            // pnlApellido
            // 
            pnlApellido.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlApellido.BackColor = Color.White;
            pnlApellido.Controls.Add(txtApellido);
            pnlApellido.Location = new Point(248, 177);
            pnlApellido.Margin = new Padding(12, 0, 0, 18);
            pnlApellido.Name = "pnlApellido";
            pnlApellido.Padding = new Padding(10, 8, 10, 6);
            pnlApellido.Size = new Size(224, 36);
            pnlApellido.TabIndex = 4;
            pnlApellido.Click += campo_Click;
            pnlApellido.Paint += campo_Paint;
            pnlApellido.Enter += campo_Redibujar;
            pnlApellido.Leave += campo_Redibujar;
            pnlApellido.Resize += campo_Redibujar;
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
            txtApellido.Size = new Size(204, 20);
            txtApellido.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            tlpCampos.SetColumnSpan(label6, 2);
            label6.ForeColor = Color.FromArgb(107, 114, 128);
            label6.Location = new Point(0, 231);
            label6.Margin = new Padding(0, 0, 0, 3);
            label6.Name = "label6";
            label6.Size = new Size(54, 20);
            label6.TabIndex = 25;
            label6.Text = "Correo";
            // 
            // pnlCorreo
            // 
            pnlCorreo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlCorreo.BackColor = Color.White;
            tlpCampos.SetColumnSpan(pnlCorreo, 2);
            pnlCorreo.Controls.Add(txtCorreo);
            pnlCorreo.Location = new Point(0, 254);
            pnlCorreo.Margin = new Padding(0, 0, 0, 18);
            pnlCorreo.Name = "pnlCorreo";
            pnlCorreo.Padding = new Padding(10, 8, 10, 6);
            pnlCorreo.Size = new Size(472, 36);
            pnlCorreo.TabIndex = 5;
            pnlCorreo.Click += campo_Click;
            pnlCorreo.Paint += campo_Paint;
            pnlCorreo.Enter += campo_Redibujar;
            pnlCorreo.Leave += campo_Redibujar;
            pnlCorreo.Resize += campo_Redibujar;
            // 
            // txtCorreo
            // 
            txtCorreo.BackColor = Color.White;
            txtCorreo.BorderStyle = BorderStyle.None;
            txtCorreo.Dock = DockStyle.Fill;
            txtCorreo.ForeColor = Color.FromArgb(31, 41, 55);
            txtCorreo.Location = new Point(10, 8);
            txtCorreo.MaxLength = 150;
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(452, 20);
            txtCorreo.TabIndex = 0;
            // 
            // chkMovilidad
            // 
            chkMovilidad.AutoSize = true;
            tlpCampos.SetColumnSpan(chkMovilidad, 2);
            chkMovilidad.ForeColor = Color.FromArgb(31, 41, 55);
            chkMovilidad.Location = new Point(2, 312);
            chkMovilidad.Margin = new Padding(2, 4, 0, 18);
            chkMovilidad.Name = "chkMovilidad";
            chkMovilidad.Size = new Size(160, 24);
            chkMovilidad.TabIndex = 6;
            chkMovilidad.Text = "Movilidad reducida";
            chkMovilidad.UseVisualStyleBackColor = true;
            // 
            // tlpBotones
            // 
            tlpBotones.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpBotones.AutoSize = true;
            tlpBotones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpBotones.ColumnCount = 2;
            tlpCampos.SetColumnSpan(tlpBotones, 2);
            tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBotones.Controls.Add(btnAgregar, 0, 0);
            tlpBotones.Controls.Add(btnActualizar, 1, 0);
            tlpBotones.Controls.Add(btnEliminar, 0, 1);
            tlpBotones.Controls.Add(btnLimpiar, 1, 1);
            tlpBotones.Location = new Point(0, 354);
            tlpBotones.Margin = new Padding(0);
            tlpBotones.Name = "tlpBotones";
            tlpBotones.RowCount = 2;
            tlpBotones.RowStyles.Add(new RowStyle());
            tlpBotones.RowStyles.Add(new RowStyle());
            tlpBotones.Size = new Size(472, 92);
            tlpBotones.TabIndex = 7;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnAgregar.BackColor = Color.White;
            btnAgregar.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.ForeColor = Color.FromArgb(31, 41, 55);
            btnAgregar.Location = new Point(0, 0);
            btnAgregar.Margin = new Padding(0, 0, 12, 12);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(224, 40);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            btnAgregar.Paint += boton_Paint;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnActualizar.BackColor = Color.White;
            btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.ForeColor = Color.FromArgb(31, 41, 55);
            btnActualizar.Location = new Point(248, 0);
            btnActualizar.Margin = new Padding(12, 0, 0, 12);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(224, 40);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            btnActualizar.Paint += boton_Paint;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnEliminar.BackColor = Color.White;
            btnEliminar.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.FromArgb(200, 50, 50);
            btnEliminar.Location = new Point(0, 52);
            btnEliminar.Margin = new Padding(0, 0, 12, 0);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(224, 40);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            btnEliminar.Paint += boton_Paint;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnLimpiar.BackColor = Color.White;
            btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.FromArgb(31, 41, 55);
            btnLimpiar.Location = new Point(248, 52);
            btnLimpiar.Margin = new Padding(12, 0, 0, 0);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(224, 40);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            btnLimpiar.Paint += boton_Paint;
            // 
            // pnlLista
            // 
            pnlLista.BackColor = Color.White;
            pnlLista.Controls.Add(tlpLista);
            pnlLista.Dock = DockStyle.Fill;
            pnlLista.Location = new Point(592, 82);
            pnlLista.Margin = new Padding(0);
            pnlLista.Name = "pnlLista";
            pnlLista.Padding = new Padding(24);
            pnlLista.Size = new Size(876, 706);
            pnlLista.TabIndex = 2;
            // 
            // tlpLista
            // 
            tlpLista.ColumnCount = 3;
            tlpLista.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLista.ColumnStyles.Add(new ColumnStyle());
            tlpLista.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tlpLista.Controls.Add(pnlBuscar, 0, 0);
            tlpLista.Controls.Add(lblOrdenar, 1, 0);
            tlpLista.Controls.Add(pnlOrdenar, 2, 0);
            tlpLista.Controls.Add(dgvResidentes, 0, 1);
            tlpLista.Dock = DockStyle.Fill;
            tlpLista.Location = new Point(24, 24);
            tlpLista.Name = "tlpLista";
            tlpLista.RowCount = 2;
            tlpLista.RowStyles.Add(new RowStyle());
            tlpLista.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLista.Size = new Size(828, 658);
            tlpLista.TabIndex = 0;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlBuscar.BackColor = Color.White;
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Controls.Add(lblLupa);
            pnlBuscar.Location = new Point(0, 0);
            pnlBuscar.Margin = new Padding(0, 0, 0, 18);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Padding = new Padding(8, 9, 10, 6);
            pnlBuscar.Size = new Size(566, 38);
            pnlBuscar.TabIndex = 0;
            pnlBuscar.Click += campo_Click;
            pnlBuscar.Paint += campo_Paint;
            pnlBuscar.Enter += campo_Redibujar;
            pnlBuscar.Leave += campo_Redibujar;
            pnlBuscar.Resize += campo_Redibujar;
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = Color.White;
            txtBuscar.BorderStyle = BorderStyle.None;
            txtBuscar.Dock = DockStyle.Fill;
            txtBuscar.ForeColor = Color.FromArgb(31, 41, 55);
            txtBuscar.Location = new Point(38, 9);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar residente por documento o nombre";
            txtBuscar.Size = new Size(518, 20);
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
            lblLupa.Click += campo_Click;
            // 
            // lblOrdenar
            // 
            lblOrdenar.Anchor = AnchorStyles.Left;
            lblOrdenar.AutoSize = true;
            lblOrdenar.ForeColor = Color.FromArgb(107, 114, 128);
            lblOrdenar.Location = new Point(582, 9);
            lblOrdenar.Margin = new Padding(16, 0, 6, 18);
            lblOrdenar.Name = "lblOrdenar";
            lblOrdenar.Size = new Size(90, 20);
            lblOrdenar.TabIndex = 1;
            lblOrdenar.Text = "Ordenar por";
            // 
            // pnlOrdenar
            // 
            pnlOrdenar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlOrdenar.BackColor = Color.White;
            pnlOrdenar.Controls.Add(cmbOrdenar);
            pnlOrdenar.Location = new Point(678, 0);
            pnlOrdenar.Margin = new Padding(0, 0, 0, 18);
            pnlOrdenar.Name = "pnlOrdenar";
            pnlOrdenar.Padding = new Padding(6, 5, 4, 3);
            pnlOrdenar.Size = new Size(150, 38);
            pnlOrdenar.TabIndex = 2;
            pnlOrdenar.Click += campo_Click;
            pnlOrdenar.Paint += campo_Paint;
            pnlOrdenar.Enter += campo_Redibujar;
            pnlOrdenar.Leave += campo_Redibujar;
            pnlOrdenar.Resize += campo_Redibujar;
            // 
            // cmbOrdenar
            // 
            cmbOrdenar.BackColor = Color.White;
            cmbOrdenar.Dock = DockStyle.Fill;
            cmbOrdenar.DrawMode = DrawMode.OwnerDrawFixed;
            cmbOrdenar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrdenar.FlatStyle = FlatStyle.Flat;
            cmbOrdenar.ForeColor = Color.FromArgb(31, 41, 55);
            cmbOrdenar.FormattingEnabled = true;
            cmbOrdenar.ItemHeight = 22;
            cmbOrdenar.Items.AddRange(new object[] { "Apellido", "Nombre", "Documento" });
            cmbOrdenar.Location = new Point(6, 5);
            cmbOrdenar.Name = "cmbOrdenar";
            cmbOrdenar.Size = new Size(140, 28);
            cmbOrdenar.TabIndex = 0;
            cmbOrdenar.DrawItem += combo_DrawItem;
            cmbOrdenar.SelectedIndexChanged += cmbOrdenar_SelectedIndexChanged;
            // 
            // dgvResidentes
            // 
            dgvResidentes.AllowUserToAddRows = false;
            dgvResidentes.AllowUserToDeleteRows = false;
            dgvResidentes.AllowUserToResizeRows = false;
            dgvResidentes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResidentes.BackgroundColor = Color.White;
            dgvResidentes.BorderStyle = BorderStyle.None;
            dgvResidentes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvResidentes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle1.Padding = new Padding(6, 0, 4, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.White;
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvResidentes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvResidentes.ColumnHeadersHeight = 42;
            dgvResidentes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResidentes.Columns.AddRange(new DataGridViewColumn[] { colDocumento, colNombre, colApellido, colTelefono, colCorreo, colMovilidad, colVehiculos });
            tlpLista.SetColumnSpan(dgvResidentes, 3);
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 4, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(232, 238, 248);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvResidentes.DefaultCellStyle = dataGridViewCellStyle3;
            dgvResidentes.Dock = DockStyle.Fill;
            dgvResidentes.EnableHeadersVisualStyles = false;
            dgvResidentes.GridColor = Color.FromArgb(225, 228, 233);
            dgvResidentes.Location = new Point(0, 56);
            dgvResidentes.Margin = new Padding(0);
            dgvResidentes.MultiSelect = false;
            dgvResidentes.Name = "dgvResidentes";
            dgvResidentes.ReadOnly = true;
            dgvResidentes.RowHeadersVisible = false;
            dgvResidentes.RowHeadersWidth = 51;
            dgvResidentes.RowTemplate.Height = 46;
            dgvResidentes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResidentes.Size = new Size(828, 602);
            dgvResidentes.TabIndex = 3;
            dgvResidentes.CellClick += dgvResidentes_CellClick;
            dgvResidentes.CellContentClick += dgvResidentes_CellContentClick;
            dgvResidentes.CellFormatting += dgvResidentes_CellFormatting;
            dgvResidentes.CellPainting += dgvResidentes_CellPainting;
            // 
            // colDocumento
            // 
            colDocumento.DataPropertyName = "Id";
            colDocumento.HeaderText = "Documento";
            colDocumento.MinimumWidth = 6;
            colDocumento.Name = "colDocumento";
            colDocumento.ReadOnly = true;
            // 
            // colNombre
            // 
            colNombre.DataPropertyName = "Nombre";
            colNombre.FillWeight = 90F;
            colNombre.HeaderText = "Nombre";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            // 
            // colApellido
            // 
            colApellido.DataPropertyName = "Apellido";
            colApellido.HeaderText = "Apellido";
            colApellido.MinimumWidth = 6;
            colApellido.Name = "colApellido";
            colApellido.ReadOnly = true;
            // 
            // colTelefono
            // 
            colTelefono.DataPropertyName = "Telefono";
            colTelefono.FillWeight = 108F;
            colTelefono.HeaderText = "Teléfono";
            colTelefono.MinimumWidth = 112;
            colTelefono.Name = "colTelefono";
            colTelefono.ReadOnly = true;
            // 
            // colCorreo
            // 
            colCorreo.DataPropertyName = "Correo";
            colCorreo.FillWeight = 150F;
            colCorreo.HeaderText = "Correo";
            colCorreo.MinimumWidth = 6;
            colCorreo.Name = "colCorreo";
            colCorreo.ReadOnly = true;
            // 
            // colMovilidad
            // 
            colMovilidad.DataPropertyName = "MovilidadReducida";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMovilidad.DefaultCellStyle = dataGridViewCellStyle2;
            colMovilidad.FillWeight = 126F;
            colMovilidad.HeaderText = "Mov. reducida";
            colMovilidad.MinimumWidth = 6;
            colMovilidad.Name = "colMovilidad";
            colMovilidad.ReadOnly = true;
            // 
            // colVehiculos
            // 
            colVehiculos.FillWeight = 94F;
            colVehiculos.FlatStyle = FlatStyle.Flat;
            colVehiculos.HeaderText = "Vehículos";
            colVehiculos.MinimumWidth = 6;
            colVehiculos.Name = "colVehiculos";
            colVehiculos.ReadOnly = true;
            // 
            // FrResidente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(1240, 640);
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1500, 820);
            Controls.Add(tlpPrincipal);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrResidente";
            Text = "Residentes";
            WindowState = FormWindowState.Maximized;
            Load += FrResidente_Load;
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
            pnlCorreo.ResumeLayout(false);
            pnlCorreo.PerformLayout();
            tlpBotones.ResumeLayout(false);
            pnlLista.ResumeLayout(false);
            tlpLista.ResumeLayout(false);
            tlpLista.PerformLayout();
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlOrdenar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResidentes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpPrincipal;
        private Label lblTitulo;
        private Panel pnlFormulario;
        private TableLayoutPanel tlpCampos;
        private Label label1;
        private Panel pnlTipoDocumento;
        private ComboBox cmbTipoDocumento;
        private Label label2;
        private Panel pnlDocumento;
        private TextBox txtDocumento;
        private Label label5;
        private Panel pnlTelefono;
        private TextBox txtTelefono;
        private Label label3;
        private Panel pnlNombre;
        private TextBox txtNombre;
        private Label label4;
        private Panel pnlApellido;
        private TextBox txtApellido;
        private Label label6;
        private Panel pnlCorreo;
        private TextBox txtCorreo;
        private CheckBox chkMovilidad;
        private TableLayoutPanel tlpBotones;
        private Button btnAgregar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Panel pnlLista;
        private TableLayoutPanel tlpLista;
        private Panel pnlBuscar;
        private TextBox txtBuscar;
        private Label lblLupa;
        private Label lblOrdenar;
        private Panel pnlOrdenar;
        private ComboBox cmbOrdenar;
        private DataGridView dgvResidentes;
        private DataGridViewTextBoxColumn colDocumento;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colApellido;
        private DataGridViewTextBoxColumn colTelefono;
        private DataGridViewTextBoxColumn colCorreo;
        private DataGridViewTextBoxColumn colMovilidad;
        private DataGridViewButtonColumn colVehiculos;
    }
}
