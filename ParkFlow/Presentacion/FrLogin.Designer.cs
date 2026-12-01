namespace ParkFlow.Presentacion
{
    partial class FrLogin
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
            pnlTarjeta = new Panel();
            tlpCampos = new TableLayoutPanel();
            lblMarca = new Label();
            lblTitulo = new Label();
            lblUsuario = new Label();
            pnlUsuario = new Panel();
            txtUsuario = new TextBox();
            lblClave = new Label();
            pnlClave = new Panel();
            txtClave = new TextBox();
            btnIngresar = new Button();
            btnSalir = new Button();
            pnlTarjeta.SuspendLayout();
            tlpCampos.SuspendLayout();
            pnlUsuario.SuspendLayout();
            pnlClave.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.Controls.Add(tlpCampos);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.BackColor = Color.White;
            pnlTarjeta.Location = new Point(28, 28);
            pnlTarjeta.Padding = new Padding(36, 28, 36, 32);
            pnlTarjeta.Size = new Size(404, 404);
            pnlTarjeta.TabIndex = 0;
            // 
            // tlpCampos
            // 
            tlpCampos.Controls.Add(lblMarca, 0, 0);
            tlpCampos.Controls.Add(lblTitulo, 0, 1);
            tlpCampos.Controls.Add(lblUsuario, 0, 2);
            tlpCampos.Controls.Add(pnlUsuario, 0, 3);
            tlpCampos.Controls.Add(lblClave, 0, 4);
            tlpCampos.Controls.Add(pnlClave, 0, 5);
            tlpCampos.Controls.Add(btnIngresar, 0, 6);
            tlpCampos.Controls.Add(btnSalir, 0, 7);
            tlpCampos.Name = "tlpCampos";
            tlpCampos.ColumnCount = 1;
            tlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCampos.RowCount = 8;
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
            tlpCampos.Size = new Size(332, 364);
            // 
            // lblMarca
            // 
            lblMarca.Name = "lblMarca";
            lblMarca.Anchor = AnchorStyles.None;
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblMarca.ForeColor = Color.FromArgb(30, 64, 130);
            lblMarca.Margin = new Padding(0);
            lblMarca.TabIndex = 90;
            lblMarca.Text = "ParkFlow";
            // 
            // lblTitulo
            // 
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Anchor = AnchorStyles.None;
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 11F);
            lblTitulo.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitulo.Margin = new Padding(0, 0, 0, 22);
            lblTitulo.TabIndex = 91;
            lblTitulo.Text = "Login";
            // 
            // lblUsuario
            // 
            lblUsuario.Name = "lblUsuario";
            lblUsuario.AutoSize = true;
            lblUsuario.ForeColor = Color.FromArgb(107, 114, 128);
            lblUsuario.Margin = new Padding(0, 0, 0, 3);
            lblUsuario.TabIndex = 92;
            lblUsuario.Text = "Usuario";
            // 
            // pnlUsuario
            // 
            pnlUsuario.Controls.Add(txtUsuario);
            pnlUsuario.Name = "pnlUsuario";
            pnlUsuario.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlUsuario.BackColor = Color.White;
            pnlUsuario.Margin = new Padding(0, 0, 0, 16);
            pnlUsuario.Padding = new Padding(10, 8, 10, 6);
            pnlUsuario.Size = new Size(300, 36);
            pnlUsuario.TabIndex = 0;
            pnlUsuario.Tag = "campo";
            // 
            // txtUsuario
            // 
            txtUsuario.Name = "txtUsuario";
            txtUsuario.BackColor = Color.White;
            txtUsuario.Dock = DockStyle.Fill;
            txtUsuario.ForeColor = Color.FromArgb(31, 41, 55);
            txtUsuario.TabIndex = 0;
            txtUsuario.BorderStyle = BorderStyle.None;
            // 
            // lblClave
            // 
            lblClave.Name = "lblClave";
            lblClave.AutoSize = true;
            lblClave.ForeColor = Color.FromArgb(107, 114, 128);
            lblClave.Margin = new Padding(0, 0, 0, 3);
            lblClave.TabIndex = 92;
            lblClave.Text = "Clave";
            // 
            // pnlClave
            // 
            pnlClave.Controls.Add(txtClave);
            pnlClave.Name = "pnlClave";
            pnlClave.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlClave.BackColor = Color.White;
            pnlClave.Margin = new Padding(0, 0, 0, 24);
            pnlClave.Padding = new Padding(10, 8, 10, 6);
            pnlClave.Size = new Size(300, 36);
            pnlClave.TabIndex = 1;
            pnlClave.Tag = "campo";
            // 
            // txtClave
            // 
            txtClave.Name = "txtClave";
            txtClave.BackColor = Color.White;
            txtClave.Dock = DockStyle.Fill;
            txtClave.ForeColor = Color.FromArgb(31, 41, 55);
            txtClave.TabIndex = 0;
            txtClave.BorderStyle = BorderStyle.None;
            txtClave.UseSystemPasswordChar = true;
            // 
            // btnIngresar
            // 
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnIngresar.BackColor = Color.FromArgb(30, 64, 130);
            btnIngresar.FlatAppearance.BorderColor = Color.FromArgb(30, 64, 130);
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Margin = new Padding(0, 0, 0, 12);
            btnIngresar.Size = new Size(332, 40);
            btnIngresar.TabIndex = 2;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Name = "btnSalir";
            btnSalir.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnSalir.BackColor = Color.White;
            btnSalir.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.ForeColor = Color.FromArgb(31, 41, 55);
            btnSalir.Margin = new Padding(0, 0, 0, 0);
            btnSalir.Size = new Size(332, 40);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            Controls.Add(pnlTarjeta);
            AcceptButton = btnIngresar;
            CancelButton = btnSalir;
            ClientSize = new Size(460, 460);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ParkFlow";
            Name = "FrLogin";
            pnlTarjeta.ResumeLayout(false);
            pnlTarjeta.PerformLayout();
            tlpCampos.ResumeLayout(false);
            tlpCampos.PerformLayout();
            pnlUsuario.ResumeLayout(false);
            pnlUsuario.PerformLayout();
            pnlClave.ResumeLayout(false);
            pnlClave.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTarjeta;
        private TableLayoutPanel tlpCampos;
        private Label lblMarca;
        private Label lblTitulo;
        private Label lblUsuario;
        private Panel pnlUsuario;
        private TextBox txtUsuario;
        private Label lblClave;
        private Panel pnlClave;
        private TextBox txtClave;
        private Button btnIngresar;
        private Button btnSalir;
    }
}
