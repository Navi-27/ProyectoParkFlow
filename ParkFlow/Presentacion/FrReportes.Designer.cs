namespace ParkFlow.Presentacion
{
    partial class FrReportes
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
            pnlIzquierda = new Panel();
            tlpOpciones = new TableLayoutPanel();
            lblReportes = new Label();
            lstReportes = new ListBox();
            btnGenerar = new Button();
            pnlContenido = new Panel();
            pnlProgress = new Panel();
            progressBar1 = new ProgressBar();
            lblTextGenerar = new Label();
            pnlDerecha = new Panel();
            tlpDerecha = new TableLayoutPanel();
            tlpTarjetas = new TableLayoutPanel();
            pnlTarjeta1 = new Panel();
            lblValor1 = new Label();
            lblTitulo1 = new Label();
            pnlTarjeta2 = new Panel();
            lblValor2 = new Label();
            lblTitulo2 = new Label();
            pnlTarjeta3 = new Panel();
            lblValor3 = new Label();
            lblTitulo3 = new Label();
            pnlTarjeta4 = new Panel();
            lblValor4 = new Label();
            lblTitulo4 = new Label();
            pnlTabla = new Panel();
            dgvReporte = new DataGridView();
            pnlPagina = new Panel();
            tlpPrincipal.SuspendLayout();
            pnlIzquierda.SuspendLayout();
            tlpOpciones.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlProgress.SuspendLayout();
            pnlDerecha.SuspendLayout();
            tlpDerecha.SuspendLayout();
            tlpTarjetas.SuspendLayout();
            pnlTarjeta1.SuspendLayout();
            pnlTarjeta2.SuspendLayout();
            pnlTarjeta3.SuspendLayout();
            pnlTarjeta4.SuspendLayout();
            pnlTabla.SuspendLayout();
            pnlPagina.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.Controls.Add(lblTituloPagina, 0, 0);
            tlpPrincipal.Controls.Add(pnlIzquierda, 0, 1);
            tlpPrincipal.Controls.Add(pnlContenido, 1, 1);
            tlpPrincipal.Name = "tlpPrincipal";
            tlpPrincipal.ColumnCount = 2;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 304F));
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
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
            lblTituloPagina.Text = "Reportes";
            tlpPrincipal.SetColumnSpan(lblTituloPagina, 2);
            // 
            // pnlIzquierda
            // 
            pnlIzquierda.Controls.Add(tlpOpciones);
            pnlIzquierda.Name = "pnlIzquierda";
            pnlIzquierda.BackColor = Color.White;
            pnlIzquierda.Dock = DockStyle.Fill;
            pnlIzquierda.Margin = new Padding(0, 0, 24, 0);
            pnlIzquierda.Padding = new Padding(20);
            pnlIzquierda.Size = new Size(280, 700);
            pnlIzquierda.TabIndex = 0;
            // 
            // tlpOpciones
            // 
            tlpOpciones.Controls.Add(lblReportes, 0, 0);
            tlpOpciones.Controls.Add(lstReportes, 0, 1);
            tlpOpciones.Controls.Add(btnGenerar, 0, 2);
            tlpOpciones.Name = "tlpOpciones";
            tlpOpciones.ColumnCount = 1;
            tlpOpciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpOpciones.RowCount = 4;
            tlpOpciones.RowStyles.Add(new RowStyle());
            tlpOpciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
            tlpOpciones.RowStyles.Add(new RowStyle());
            tlpOpciones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpOpciones.Dock = DockStyle.Fill;
            tlpOpciones.Size = new Size(240, 660);
            tlpOpciones.TabIndex = 0;
            // 
            // lblReportes
            // 
            lblReportes.Name = "lblReportes";
            lblReportes.AutoSize = true;
            lblReportes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblReportes.ForeColor = Color.FromArgb(31, 41, 55);
            lblReportes.Margin = new Padding(0, 0, 0, 14);
            lblReportes.TabIndex = 91;
            lblReportes.Text = "Elige un reporte";
            // 
            // lstReportes
            // 
            lstReportes.Name = "lstReportes";
            lstReportes.BackColor = Color.White;
            lstReportes.BorderStyle = BorderStyle.None;
            lstReportes.Dock = DockStyle.Fill;
            lstReportes.ForeColor = Color.FromArgb(31, 41, 55);
            lstReportes.FormattingEnabled = true;
            lstReportes.IntegralHeight = false;
            lstReportes.Items.AddRange(new object[] { "Ocupación de plazas", "Vehículos", "Movimientos de portería", "Visitas", "Residentes" });
            lstReportes.Margin = new Padding(0, 0, 0, 14);
            lstReportes.Size = new Size(240, 226);
            lstReportes.TabIndex = 0;
            // 
            // btnGenerar
            // 
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnGenerar.BackColor = Color.FromArgb(30, 64, 130);
            btnGenerar.FlatAppearance.BorderColor = Color.FromArgb(30, 64, 130);
            btnGenerar.FlatStyle = FlatStyle.Flat;
            btnGenerar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Margin = new Padding(0, 0, 0, 0);
            btnGenerar.Size = new Size(240, 40);
            btnGenerar.TabIndex = 1;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(pnlProgress);
            pnlContenido.Controls.Add(pnlDerecha);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Margin = new Padding(0);
            pnlContenido.Size = new Size(1132, 700);
            pnlContenido.TabIndex = 1;
            // 
            // pnlProgress
            // 
            pnlProgress.Controls.Add(progressBar1);
            pnlProgress.Controls.Add(lblTextGenerar);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.BackColor = Color.FromArgb(240, 242, 245);
            pnlProgress.Dock = DockStyle.Fill;
            pnlProgress.Location = new Point(0, 0);
            pnlProgress.Size = new Size(1132, 700);
            pnlProgress.TabIndex = 3;
            pnlProgress.Visible = false;
            // 
            // progressBar1
            // 
            progressBar1.Name = "progressBar1";
            progressBar1.Anchor = AnchorStyles.None;
            progressBar1.Location = new Point(436, 350);
            progressBar1.Size = new Size(260, 10);
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.TabIndex = 3;
            // 
            // lblTextGenerar
            // 
            lblTextGenerar.Name = "lblTextGenerar";
            lblTextGenerar.Anchor = AnchorStyles.None;
            lblTextGenerar.BackColor = Color.White;
            lblTextGenerar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTextGenerar.ForeColor = Color.FromArgb(30, 64, 130);
            lblTextGenerar.Location = new Point(436, 310);
            lblTextGenerar.Size = new Size(260, 40);
            lblTextGenerar.TabIndex = 4;
            lblTextGenerar.Text = "Generando Reporte.....";
            lblTextGenerar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDerecha
            // 
            pnlDerecha.Controls.Add(tlpDerecha);
            pnlDerecha.Name = "pnlDerecha";
            pnlDerecha.BackColor = Color.FromArgb(240, 242, 245);
            pnlDerecha.Dock = DockStyle.Fill;
            pnlDerecha.Location = new Point(0, 0);
            pnlDerecha.Size = new Size(1132, 700);
            pnlDerecha.TabIndex = 1;
            // 
            // tlpDerecha
            // 
            tlpDerecha.Controls.Add(tlpTarjetas, 0, 0);
            tlpDerecha.Controls.Add(pnlTabla, 0, 1);
            tlpDerecha.Name = "tlpDerecha";
            tlpDerecha.ColumnCount = 1;
            tlpDerecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDerecha.RowCount = 2;
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDerecha.Dock = DockStyle.Fill;
            tlpDerecha.Size = new Size(1132, 700);
            tlpDerecha.TabIndex = 0;
            // 
            // tlpTarjetas
            // 
            tlpTarjetas.Controls.Add(pnlTarjeta1, 0, 0);
            tlpTarjetas.Controls.Add(pnlTarjeta2, 1, 0);
            tlpTarjetas.Controls.Add(pnlTarjeta3, 2, 0);
            tlpTarjetas.Controls.Add(pnlTarjeta4, 3, 0);
            tlpTarjetas.Name = "tlpTarjetas";
            tlpTarjetas.ColumnCount = 4;
            tlpTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTarjetas.RowCount = 1;
            tlpTarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTarjetas.Dock = DockStyle.Fill;
            tlpTarjetas.Margin = new Padding(0, 0, 0, 20);
            tlpTarjetas.Size = new Size(1132, 88);
            tlpTarjetas.TabIndex = 0;
            // 
            // pnlTarjeta1
            // 
            pnlTarjeta1.Controls.Add(lblValor1);
            pnlTarjeta1.Controls.Add(lblTitulo1);
            pnlTarjeta1.Name = "pnlTarjeta1";
            pnlTarjeta1.BackColor = Color.White;
            pnlTarjeta1.Dock = DockStyle.Fill;
            pnlTarjeta1.Margin = new Padding(0, 0, 12, 0);
            pnlTarjeta1.Size = new Size(300, 88);
            pnlTarjeta1.TabIndex = 0;
            // 
            // lblValor1
            // 
            lblValor1.Name = "lblValor1";
            lblValor1.AutoSize = true;
            lblValor1.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValor1.ForeColor = Color.FromArgb(30, 64, 130);
            lblValor1.Location = new Point(16, 38);
            lblValor1.TabIndex = 1;
            lblValor1.Text = "0";
            // 
            // lblTitulo1
            // 
            lblTitulo1.Name = "lblTitulo1";
            lblTitulo1.AutoSize = true;
            lblTitulo1.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitulo1.Location = new Point(20, 14);
            lblTitulo1.TabIndex = 0;
            lblTitulo1.Text = "Título";
            // 
            // pnlTarjeta2
            // 
            pnlTarjeta2.Controls.Add(lblValor2);
            pnlTarjeta2.Controls.Add(lblTitulo2);
            pnlTarjeta2.Name = "pnlTarjeta2";
            pnlTarjeta2.BackColor = Color.White;
            pnlTarjeta2.Dock = DockStyle.Fill;
            pnlTarjeta2.Margin = new Padding(4, 0, 8, 0);
            pnlTarjeta2.Size = new Size(300, 88);
            pnlTarjeta2.TabIndex = 1;
            // 
            // lblValor2
            // 
            lblValor2.Name = "lblValor2";
            lblValor2.AutoSize = true;
            lblValor2.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValor2.ForeColor = Color.FromArgb(30, 64, 130);
            lblValor2.Location = new Point(16, 38);
            lblValor2.TabIndex = 1;
            lblValor2.Text = "0";
            // 
            // lblTitulo2
            // 
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.AutoSize = true;
            lblTitulo2.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitulo2.Location = new Point(20, 14);
            lblTitulo2.TabIndex = 0;
            lblTitulo2.Text = "Título";
            // 
            // pnlTarjeta3
            // 
            pnlTarjeta3.Controls.Add(lblValor3);
            pnlTarjeta3.Controls.Add(lblTitulo3);
            pnlTarjeta3.Name = "pnlTarjeta3";
            pnlTarjeta3.BackColor = Color.White;
            pnlTarjeta3.Dock = DockStyle.Fill;
            pnlTarjeta3.Margin = new Padding(8, 0, 4, 0);
            pnlTarjeta3.Size = new Size(300, 88);
            pnlTarjeta3.TabIndex = 2;
            // 
            // lblValor3
            // 
            lblValor3.Name = "lblValor3";
            lblValor3.AutoSize = true;
            lblValor3.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValor3.ForeColor = Color.FromArgb(30, 64, 130);
            lblValor3.Location = new Point(16, 38);
            lblValor3.TabIndex = 1;
            lblValor3.Text = "0";
            // 
            // lblTitulo3
            // 
            lblTitulo3.Name = "lblTitulo3";
            lblTitulo3.AutoSize = true;
            lblTitulo3.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitulo3.Location = new Point(20, 14);
            lblTitulo3.TabIndex = 0;
            lblTitulo3.Text = "Título";
            // 
            // pnlTarjeta4
            // 
            pnlTarjeta4.Controls.Add(lblValor4);
            pnlTarjeta4.Controls.Add(lblTitulo4);
            pnlTarjeta4.Name = "pnlTarjeta4";
            pnlTarjeta4.BackColor = Color.White;
            pnlTarjeta4.Dock = DockStyle.Fill;
            pnlTarjeta4.Margin = new Padding(12, 0, 0, 0);
            pnlTarjeta4.Size = new Size(300, 88);
            pnlTarjeta4.TabIndex = 3;
            // 
            // lblValor4
            // 
            lblValor4.Name = "lblValor4";
            lblValor4.AutoSize = true;
            lblValor4.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValor4.ForeColor = Color.FromArgb(30, 64, 130);
            lblValor4.Location = new Point(16, 38);
            lblValor4.TabIndex = 1;
            lblValor4.Text = "0";
            // 
            // lblTitulo4
            // 
            lblTitulo4.Name = "lblTitulo4";
            lblTitulo4.AutoSize = true;
            lblTitulo4.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitulo4.Location = new Point(20, 14);
            lblTitulo4.TabIndex = 0;
            lblTitulo4.Text = "Título";
            // 
            // pnlTabla
            // 
            pnlTabla.Controls.Add(dgvReporte);
            pnlTabla.Name = "pnlTabla";
            pnlTabla.BackColor = Color.White;
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Margin = new Padding(0);
            pnlTabla.Padding = new Padding(24);
            pnlTabla.Size = new Size(1132, 592);
            pnlTabla.TabIndex = 1;
            // 
            // dgvReporte
            // 
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.MultiSelect = false;
            dgvReporte.Name = "dgvReporte";
            dgvReporte.ReadOnly = true;
            dgvReporte.RowHeadersVisible = false;
            dgvReporte.RowHeadersWidth = 51;
            dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporte.Dock = DockStyle.Fill;
            dgvReporte.Margin = new Padding(0);
            dgvReporte.TabIndex = 0;
            // 
            // pnlPagina
            // 
            pnlPagina.Controls.Add(tlpPrincipal);
            pnlPagina.Name = "pnlPagina";
            pnlPagina.AutoScroll = true;
            pnlPagina.AutoScrollMinSize = new Size(1240, 620);
            pnlPagina.Dock = DockStyle.Fill;
            pnlPagina.Size = new Size(1500, 820);
            pnlPagina.TabIndex = 0;
            // 
            // FrReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            Controls.Add(pnlPagina);
            ClientSize = new Size(1500, 820);
            Text = "Reportes";
            Load += FrReportes_Load;
            Name = "FrReportes";
            tlpPrincipal.ResumeLayout(false);
            tlpPrincipal.PerformLayout();
            pnlIzquierda.ResumeLayout(false);
            pnlIzquierda.PerformLayout();
            tlpOpciones.ResumeLayout(false);
            tlpOpciones.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            pnlProgress.ResumeLayout(false);
            pnlProgress.PerformLayout();
            pnlDerecha.ResumeLayout(false);
            pnlDerecha.PerformLayout();
            tlpDerecha.ResumeLayout(false);
            tlpDerecha.PerformLayout();
            tlpTarjetas.ResumeLayout(false);
            tlpTarjetas.PerformLayout();
            pnlTarjeta1.ResumeLayout(false);
            pnlTarjeta1.PerformLayout();
            pnlTarjeta2.ResumeLayout(false);
            pnlTarjeta2.PerformLayout();
            pnlTarjeta3.ResumeLayout(false);
            pnlTarjeta3.PerformLayout();
            pnlTarjeta4.ResumeLayout(false);
            pnlTarjeta4.PerformLayout();
            pnlTabla.ResumeLayout(false);
            pnlTabla.PerformLayout();
            pnlPagina.ResumeLayout(false);
            pnlPagina.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tlpPrincipal;
        private Label lblTituloPagina;
        private Panel pnlIzquierda;
        private TableLayoutPanel tlpOpciones;
        private Label lblReportes;
        private ListBox lstReportes;
        private Button btnGenerar;
        private Panel pnlContenido;
        private Panel pnlProgress;
        private ProgressBar progressBar1;
        private Label lblTextGenerar;
        private Panel pnlDerecha;
        private TableLayoutPanel tlpDerecha;
        private TableLayoutPanel tlpTarjetas;
        private Panel pnlTarjeta1;
        private Label lblValor1;
        private Label lblTitulo1;
        private Panel pnlTarjeta2;
        private Label lblValor2;
        private Label lblTitulo2;
        private Panel pnlTarjeta3;
        private Label lblValor3;
        private Label lblTitulo3;
        private Panel pnlTarjeta4;
        private Label lblValor4;
        private Label lblTitulo4;
        private Panel pnlTabla;
        private DataGridView dgvReporte;
        private Panel pnlPagina;
    }
}
