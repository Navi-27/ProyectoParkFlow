namespace ParkFlow.Presentacion
{
    partial class FrVehiculos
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
            tlpPrincipal = new TableLayoutPanel();
            lblTituloPagina = new Label();
            pnlFormulario = new Panel();
            tlpCampos = new TableLayoutPanel();
            lblPlaca = new Label();
            pnlPlaca = new Panel();
            txtPlaca = new TextBox();
            lblTipo = new Label();
            pnlTipo = new Panel();
            cmbTipo = new ComboBox();
            lblMarca = new Label();
            pnlMarca = new Panel();
            txtMarca = new TextBox();
            lblModelo = new Label();
            pnlModelo = new Panel();
            txtModelo = new TextBox();
            btnGuardar = new Button();
            btnNuevo = new Button();
            btnEliminar = new Button();
            pnlLista = new Panel();
            dgvVehiculos = new DataGridView();
            colPlaca = new DataGridViewTextBoxColumn();
            colTipo = new DataGridViewTextBoxColumn();
            colMarca = new DataGridViewTextBoxColumn();
            colModelo = new DataGridViewTextBoxColumn();
            btnCerrar = new Button();
            tlpPrincipal.SuspendLayout();
            pnlFormulario.SuspendLayout();
            tlpCampos.SuspendLayout();
            pnlPlaca.SuspendLayout();
            pnlTipo.SuspendLayout();
            pnlMarca.SuspendLayout();
            pnlModelo.SuspendLayout();
            pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.Controls.Add(lblTituloPagina, 0, 0);
            tlpPrincipal.Controls.Add(pnlFormulario, 0, 1);
            tlpPrincipal.Controls.Add(pnlLista, 1, 1);
            tlpPrincipal.Controls.Add(btnCerrar, 1, 2);
            tlpPrincipal.Name = "tlpPrincipal";
            tlpPrincipal.ColumnCount = 2;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 344F));
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPrincipal.RowCount = 3;
            tlpPrincipal.RowStyles.Add(new RowStyle());
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPrincipal.RowStyles.Add(new RowStyle());
            tlpPrincipal.Dock = DockStyle.Fill;
            tlpPrincipal.Padding = new Padding(24, 18, 24, 20);
            tlpPrincipal.Size = new Size(960, 620);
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
            lblTituloPagina.Text = "Vehículos";
            tlpPrincipal.SetColumnSpan(lblTituloPagina, 2);
            // 
            // pnlFormulario
            // 
            pnlFormulario.Controls.Add(tlpCampos);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.Dock = DockStyle.Fill;
            pnlFormulario.Margin = new Padding(0, 0, 20, 0);
            pnlFormulario.Padding = new Padding(24, 22, 24, 22);
            pnlFormulario.Size = new Size(324, 460);
            pnlFormulario.TabIndex = 0;
            // 
            // tlpCampos
            // 
            tlpCampos.Controls.Add(lblPlaca, 0, 0);
            tlpCampos.Controls.Add(pnlPlaca, 0, 1);
            tlpCampos.Controls.Add(lblTipo, 0, 2);
            tlpCampos.Controls.Add(pnlTipo, 0, 3);
            tlpCampos.Controls.Add(lblMarca, 0, 4);
            tlpCampos.Controls.Add(pnlMarca, 0, 5);
            tlpCampos.Controls.Add(lblModelo, 0, 6);
            tlpCampos.Controls.Add(pnlModelo, 0, 7);
            tlpCampos.Controls.Add(btnGuardar, 0, 8);
            tlpCampos.Controls.Add(btnNuevo, 0, 9);
            tlpCampos.Controls.Add(btnEliminar, 1, 9);
            tlpCampos.Name = "tlpCampos";
            tlpCampos.ColumnCount = 2;
            tlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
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
            tlpCampos.AutoSize = true;
            tlpCampos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCampos.Dock = DockStyle.Top;
            tlpCampos.TabIndex = 0;
            tlpCampos.Size = new Size(276, 410);
            // 
            // lblPlaca
            // 
            lblPlaca.Name = "lblPlaca";
            lblPlaca.AutoSize = true;
            lblPlaca.ForeColor = Color.FromArgb(107, 114, 128);
            lblPlaca.Margin = new Padding(0, 0, 0, 3);
            lblPlaca.TabIndex = 92;
            lblPlaca.Text = "Placa";
            tlpCampos.SetColumnSpan(lblPlaca, 2);
            // 
            // pnlPlaca
            // 
            pnlPlaca.Controls.Add(txtPlaca);
            pnlPlaca.Name = "pnlPlaca";
            pnlPlaca.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlPlaca.BackColor = Color.White;
            pnlPlaca.Margin = new Padding(0, 0, 0, 14);
            pnlPlaca.Padding = new Padding(10, 8, 10, 6);
            pnlPlaca.Size = new Size(300, 36);
            pnlPlaca.TabIndex = 0;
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
            txtPlaca.MaxLength = 10;
            tlpCampos.SetColumnSpan(pnlPlaca, 2);
            // 
            // lblTipo
            // 
            lblTipo.Name = "lblTipo";
            lblTipo.AutoSize = true;
            lblTipo.ForeColor = Color.FromArgb(107, 114, 128);
            lblTipo.Margin = new Padding(0, 0, 0, 3);
            lblTipo.TabIndex = 92;
            lblTipo.Text = "Tipo";
            tlpCampos.SetColumnSpan(lblTipo, 2);
            // 
            // pnlTipo
            // 
            pnlTipo.Controls.Add(cmbTipo);
            pnlTipo.Name = "pnlTipo";
            pnlTipo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlTipo.BackColor = Color.White;
            pnlTipo.Margin = new Padding(0, 0, 0, 14);
            pnlTipo.Padding = new Padding(6, 4, 4, 3);
            pnlTipo.Size = new Size(300, 36);
            pnlTipo.TabIndex = 1;
            pnlTipo.Tag = "campo";
            // 
            // cmbTipo
            // 
            cmbTipo.Name = "cmbTipo";
            cmbTipo.BackColor = Color.White;
            cmbTipo.Dock = DockStyle.Fill;
            cmbTipo.ForeColor = Color.FromArgb(31, 41, 55);
            cmbTipo.TabIndex = 0;
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FlatStyle = FlatStyle.Flat;
            cmbTipo.FormattingEnabled = true;
            tlpCampos.SetColumnSpan(pnlTipo, 2);
            // 
            // lblMarca
            // 
            lblMarca.Name = "lblMarca";
            lblMarca.AutoSize = true;
            lblMarca.ForeColor = Color.FromArgb(107, 114, 128);
            lblMarca.Margin = new Padding(0, 0, 0, 3);
            lblMarca.TabIndex = 92;
            lblMarca.Text = "Marca";
            tlpCampos.SetColumnSpan(lblMarca, 2);
            // 
            // pnlMarca
            // 
            pnlMarca.Controls.Add(txtMarca);
            pnlMarca.Name = "pnlMarca";
            pnlMarca.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlMarca.BackColor = Color.White;
            pnlMarca.Margin = new Padding(0, 0, 0, 14);
            pnlMarca.Padding = new Padding(10, 8, 10, 6);
            pnlMarca.Size = new Size(300, 36);
            pnlMarca.TabIndex = 2;
            pnlMarca.Tag = "campo";
            // 
            // txtMarca
            // 
            txtMarca.Name = "txtMarca";
            txtMarca.BackColor = Color.White;
            txtMarca.Dock = DockStyle.Fill;
            txtMarca.ForeColor = Color.FromArgb(31, 41, 55);
            txtMarca.TabIndex = 0;
            txtMarca.BorderStyle = BorderStyle.None;
            tlpCampos.SetColumnSpan(pnlMarca, 2);
            // 
            // lblModelo
            // 
            lblModelo.Name = "lblModelo";
            lblModelo.AutoSize = true;
            lblModelo.ForeColor = Color.FromArgb(107, 114, 128);
            lblModelo.Margin = new Padding(0, 0, 0, 3);
            lblModelo.TabIndex = 92;
            lblModelo.Text = "Modelo";
            tlpCampos.SetColumnSpan(lblModelo, 2);
            // 
            // pnlModelo
            // 
            pnlModelo.Controls.Add(txtModelo);
            pnlModelo.Name = "pnlModelo";
            pnlModelo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlModelo.BackColor = Color.White;
            pnlModelo.Margin = new Padding(0, 0, 0, 22);
            pnlModelo.Padding = new Padding(10, 8, 10, 6);
            pnlModelo.Size = new Size(300, 36);
            pnlModelo.TabIndex = 3;
            pnlModelo.Tag = "campo";
            // 
            // txtModelo
            // 
            txtModelo.Name = "txtModelo";
            txtModelo.BackColor = Color.White;
            txtModelo.Dock = DockStyle.Fill;
            txtModelo.ForeColor = Color.FromArgb(31, 41, 55);
            txtModelo.TabIndex = 0;
            txtModelo.BorderStyle = BorderStyle.None;
            tlpCampos.SetColumnSpan(pnlModelo, 2);
            // 
            // btnGuardar
            // 
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnGuardar.BackColor = Color.FromArgb(30, 64, 130);
            btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(30, 64, 130);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Margin = new Padding(0, 0, 0, 12);
            btnGuardar.Size = new Size(276, 40);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            tlpCampos.SetColumnSpan(btnGuardar, 2);
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnNuevo.BackColor = Color.White;
            btnNuevo.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.ForeColor = Color.FromArgb(31, 41, 55);
            btnNuevo.Margin = new Padding(0, 0, 6, 0);
            btnNuevo.Size = new Size(132, 40);
            btnNuevo.TabIndex = 5;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnEliminar.BackColor = Color.White;
            btnEliminar.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.FromArgb(200, 50, 50);
            btnEliminar.Margin = new Padding(6, 0, 0, 0);
            btnEliminar.Size = new Size(132, 40);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // pnlLista
            // 
            pnlLista.Controls.Add(dgvVehiculos);
            pnlLista.Name = "pnlLista";
            pnlLista.BackColor = Color.White;
            pnlLista.Dock = DockStyle.Fill;
            pnlLista.Margin = new Padding(0);
            pnlLista.Padding = new Padding(20, 14, 20, 20);
            pnlLista.Size = new Size(568, 460);
            pnlLista.TabIndex = 1;
            // 
            // dgvVehiculos
            // 
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.Columns.AddRange(new DataGridViewColumn[] { colPlaca, colTipo, colMarca, colModelo });
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.RowHeadersVisible = false;
            dgvVehiculos.RowHeadersWidth = 51;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.CellClick += dgvVehiculos_CellClick;
            dgvVehiculos.Dock = DockStyle.Fill;
            dgvVehiculos.Margin = new Padding(0);
            dgvVehiculos.TabIndex = 0;
            // 
            // colPlaca
            // 
            colPlaca.DataPropertyName = "Id";
            colPlaca.HeaderText = "Placa";
            colPlaca.MinimumWidth = 6;
            colPlaca.Name = "colPlaca";
            colPlaca.ReadOnly = true;
            // 
            // colTipo
            // 
            colTipo.DataPropertyName = "Tipo";
            colTipo.HeaderText = "Tipo";
            colTipo.MinimumWidth = 6;
            colTipo.Name = "colTipo";
            colTipo.ReadOnly = true;
            // 
            // colMarca
            // 
            colMarca.DataPropertyName = "Marca";
            colMarca.HeaderText = "Marca";
            colMarca.MinimumWidth = 6;
            colMarca.Name = "colMarca";
            colMarca.ReadOnly = true;
            // 
            // colModelo
            // 
            colModelo.DataPropertyName = "Modelo";
            colModelo.HeaderText = "Modelo";
            colModelo.MinimumWidth = 6;
            colModelo.Name = "colModelo";
            colModelo.ReadOnly = true;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.Location = new Point(700, 364);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(100, 34);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnCerrar.BackColor = Color.White;
            btnCerrar.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(31, 41, 55);
            btnCerrar.Margin = new Padding(0, 16, 0, 0);
            btnCerrar.Size = new Size(130, 40);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.Click += btnCerrar_Click;
            btnCerrar.Anchor = AnchorStyles.Right;
            // 
            // FrVehiculos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            Controls.Add(tlpPrincipal);
            CancelButton = btnCerrar;
            ClientSize = new Size(960, 620);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Vehículos";
            Load += FrVehiculos_Load;
            Name = "FrVehiculos";
            tlpPrincipal.ResumeLayout(false);
            tlpPrincipal.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            tlpCampos.ResumeLayout(false);
            tlpCampos.PerformLayout();
            pnlPlaca.ResumeLayout(false);
            pnlPlaca.PerformLayout();
            pnlTipo.ResumeLayout(false);
            pnlTipo.PerformLayout();
            pnlMarca.ResumeLayout(false);
            pnlMarca.PerformLayout();
            pnlModelo.ResumeLayout(false);
            pnlModelo.PerformLayout();
            pnlLista.ResumeLayout(false);
            pnlLista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tlpPrincipal;
        private Label lblTituloPagina;
        private Panel pnlFormulario;
        private TableLayoutPanel tlpCampos;
        private Label lblPlaca;
        private Panel pnlPlaca;
        private TextBox txtPlaca;
        private Label lblTipo;
        private Panel pnlTipo;
        private ComboBox cmbTipo;
        private Label lblMarca;
        private Panel pnlMarca;
        private TextBox txtMarca;
        private Label lblModelo;
        private Panel pnlModelo;
        private TextBox txtModelo;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnEliminar;
        private Panel pnlLista;
        private DataGridView dgvVehiculos;
        private DataGridViewTextBoxColumn colPlaca;
        private DataGridViewTextBoxColumn colTipo;
        private DataGridViewTextBoxColumn colMarca;
        private DataGridViewTextBoxColumn colModelo;
        private Button btnCerrar;
    }
}
