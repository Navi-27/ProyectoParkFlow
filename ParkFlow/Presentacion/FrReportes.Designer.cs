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
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            pnlPagina.SuspendLayout();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.ColumnCount = 2;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 304F));
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPrincipal.Controls.Add(lblTituloPagina, 0, 0);
            tlpPrincipal.Controls.Add(pnlIzquierda, 0, 1);
            tlpPrincipal.Controls.Add(pnlContenido, 1, 1);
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
            lblTituloPagina.Size = new Size(140, 40);
            lblTituloPagina.TabIndex = 90;
            lblTituloPagina.Text = "Reportes";
            // 
            // pnlIzquierda
            // 
            pnlIzquierda.BackColor = Color.White;
            pnlIzquierda.Controls.Add(tlpOpciones);
            pnlIzquierda.Dock = DockStyle.Fill;
            pnlIzquierda.Location = new Point(32, 82);
            pnlIzquierda.Margin = new Padding(0, 0, 24, 0);
            pnlIzquierda.Name = "pnlIzquierda";
            pnlIzquierda.Padding = new Padding(20);
            pnlIzquierda.Size = new Size(280, 706);
            pnlIzquierda.TabIndex = 0;
            // 
            // tlpOpciones
            // 
            tlpOpciones.ColumnCount = 1;
            tlpOpciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpOpciones.Controls.Add(lblReportes, 0, 0);
            tlpOpciones.Controls.Add(lstReportes, 0, 1);
            tlpOpciones.Dock = DockStyle.Fill;
            tlpOpciones.Location = new Point(20, 20);
            tlpOpciones.Name = "tlpOpciones";
            tlpOpciones.RowCount = 4;
            tlpOpciones.RowStyles.Add(new RowStyle());
            tlpOpciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
            tlpOpciones.RowStyles.Add(new RowStyle());
            tlpOpciones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpOpciones.Size = new Size(240, 666);
            tlpOpciones.TabIndex = 0;
            // 
            // lblReportes
            // 
            lblReportes.AutoSize = true;
            lblReportes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblReportes.ForeColor = Color.FromArgb(31, 41, 55);
            lblReportes.Location = new Point(0, 0);
            lblReportes.Margin = new Padding(0, 0, 0, 14);
            lblReportes.Name = "lblReportes";
            lblReportes.Size = new Size(156, 25);
            lblReportes.TabIndex = 91;
            lblReportes.Text = "Elige un reporte";
            // 
            // lstReportes
            // 
            lstReportes.BackColor = Color.White;
            lstReportes.BorderStyle = BorderStyle.None;
            lstReportes.Dock = DockStyle.Fill;
            lstReportes.ForeColor = Color.FromArgb(31, 41, 55);
            lstReportes.FormattingEnabled = true;
            lstReportes.IntegralHeight = false;
            lstReportes.Items.AddRange(new object[] { "Ocupación de plazas", "Vehículos", "Movimientos de portería", "Visitas", "Residentes" });
            lstReportes.Location = new Point(0, 39);
            lstReportes.Margin = new Padding(0, 0, 0, 14);
            lstReportes.Name = "lstReportes";
            lstReportes.Size = new Size(240, 226);
            lstReportes.TabIndex = 0;
            lstReportes.Click += lstReportes_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(pnlProgress);
            pnlContenido.Controls.Add(pnlDerecha);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(336, 82);
            pnlContenido.Margin = new Padding(0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1132, 706);
            pnlContenido.TabIndex = 1;
            // 
            // pnlProgress
            // 
            pnlProgress.BackColor = Color.FromArgb(240, 242, 245);
            pnlProgress.Controls.Add(progressBar1);
            pnlProgress.Controls.Add(lblTextGenerar);
            pnlProgress.Dock = DockStyle.Fill;
            pnlProgress.Location = new Point(0, 0);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.Size = new Size(1132, 706);
            pnlProgress.TabIndex = 3;
            pnlProgress.Visible = false;
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.None;
            progressBar1.Location = new Point(436, 353);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(260, 10);
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.TabIndex = 3;
            // 
            // lblTextGenerar
            // 
            lblTextGenerar.Anchor = AnchorStyles.None;
            lblTextGenerar.BackColor = Color.White;
            lblTextGenerar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTextGenerar.ForeColor = Color.FromArgb(30, 64, 130);
            lblTextGenerar.Location = new Point(436, 313);
            lblTextGenerar.Name = "lblTextGenerar";
            lblTextGenerar.Size = new Size(260, 40);
            lblTextGenerar.TabIndex = 4;
            lblTextGenerar.Text = "Generando Reporte.....";
            lblTextGenerar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDerecha
            // 
            pnlDerecha.BackColor = Color.FromArgb(240, 242, 245);
            pnlDerecha.Controls.Add(tlpDerecha);
            pnlDerecha.Dock = DockStyle.Fill;
            pnlDerecha.Location = new Point(0, 0);
            pnlDerecha.Name = "pnlDerecha";
            pnlDerecha.Size = new Size(1132, 706);
            pnlDerecha.TabIndex = 1;
            // 
            // tlpDerecha
            // 
            tlpDerecha.ColumnCount = 1;
            tlpDerecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDerecha.Controls.Add(tlpTarjetas, 0, 0);
            tlpDerecha.Controls.Add(pnlTabla, 0, 1);
            tlpDerecha.Dock = DockStyle.Fill;
            tlpDerecha.Location = new Point(0, 0);
            tlpDerecha.Name = "tlpDerecha";
            tlpDerecha.RowCount = 2;
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDerecha.Size = new Size(1132, 706);
            tlpDerecha.TabIndex = 0;
            // 
            // tlpTarjetas
            // 
            tlpTarjetas.ColumnCount = 4;
            tlpTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTarjetas.Controls.Add(pnlTarjeta1, 0, 0);
            tlpTarjetas.Controls.Add(pnlTarjeta2, 1, 0);
            tlpTarjetas.Controls.Add(pnlTarjeta3, 2, 0);
            tlpTarjetas.Controls.Add(pnlTarjeta4, 3, 0);
            tlpTarjetas.Dock = DockStyle.Fill;
            tlpTarjetas.Location = new Point(0, 0);
            tlpTarjetas.Margin = new Padding(0, 0, 0, 20);
            tlpTarjetas.Name = "tlpTarjetas";
            tlpTarjetas.RowCount = 1;
            tlpTarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTarjetas.Size = new Size(1132, 88);
            tlpTarjetas.TabIndex = 0;
            // 
            // pnlTarjeta1
            // 
            pnlTarjeta1.BackColor = Color.White;
            pnlTarjeta1.Controls.Add(lblValor1);
            pnlTarjeta1.Controls.Add(lblTitulo1);
            pnlTarjeta1.Dock = DockStyle.Fill;
            pnlTarjeta1.Location = new Point(0, 0);
            pnlTarjeta1.Margin = new Padding(0, 0, 12, 0);
            pnlTarjeta1.Name = "pnlTarjeta1";
            pnlTarjeta1.Size = new Size(271, 88);
            pnlTarjeta1.TabIndex = 0;
            // 
            // lblValor1
            // 
            lblValor1.AutoSize = true;
            lblValor1.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValor1.ForeColor = Color.FromArgb(30, 64, 130);
            lblValor1.Location = new Point(16, 38);
            lblValor1.Name = "lblValor1";
            lblValor1.Size = new Size(34, 40);
            lblValor1.TabIndex = 1;
            lblValor1.Text = "0";
            // 
            // lblTitulo1
            // 
            lblTitulo1.AutoSize = true;
            lblTitulo1.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitulo1.Location = new Point(20, 14);
            lblTitulo1.Name = "lblTitulo1";
            lblTitulo1.Size = new Size(47, 20);
            lblTitulo1.TabIndex = 0;
            lblTitulo1.Text = "Título";
            // 
            // pnlTarjeta2
            // 
            pnlTarjeta2.BackColor = Color.White;
            pnlTarjeta2.Controls.Add(lblValor2);
            pnlTarjeta2.Controls.Add(lblTitulo2);
            pnlTarjeta2.Dock = DockStyle.Fill;
            pnlTarjeta2.Location = new Point(287, 0);
            pnlTarjeta2.Margin = new Padding(4, 0, 8, 0);
            pnlTarjeta2.Name = "pnlTarjeta2";
            pnlTarjeta2.Size = new Size(271, 88);
            pnlTarjeta2.TabIndex = 1;
            // 
            // lblValor2
            // 
            lblValor2.AutoSize = true;
            lblValor2.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValor2.ForeColor = Color.FromArgb(30, 64, 130);
            lblValor2.Location = new Point(16, 38);
            lblValor2.Name = "lblValor2";
            lblValor2.Size = new Size(34, 40);
            lblValor2.TabIndex = 1;
            lblValor2.Text = "0";
            // 
            // lblTitulo2
            // 
            lblTitulo2.AutoSize = true;
            lblTitulo2.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitulo2.Location = new Point(20, 14);
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.Size = new Size(47, 20);
            lblTitulo2.TabIndex = 0;
            lblTitulo2.Text = "Título";
            // 
            // pnlTarjeta3
            // 
            pnlTarjeta3.BackColor = Color.White;
            pnlTarjeta3.Controls.Add(lblValor3);
            pnlTarjeta3.Controls.Add(lblTitulo3);
            pnlTarjeta3.Dock = DockStyle.Fill;
            pnlTarjeta3.Location = new Point(574, 0);
            pnlTarjeta3.Margin = new Padding(8, 0, 4, 0);
            pnlTarjeta3.Name = "pnlTarjeta3";
            pnlTarjeta3.Size = new Size(271, 88);
            pnlTarjeta3.TabIndex = 2;
            // 
            // lblValor3
            // 
            lblValor3.AutoSize = true;
            lblValor3.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValor3.ForeColor = Color.FromArgb(30, 64, 130);
            lblValor3.Location = new Point(16, 38);
            lblValor3.Name = "lblValor3";
            lblValor3.Size = new Size(34, 40);
            lblValor3.TabIndex = 1;
            lblValor3.Text = "0";
            // 
            // lblTitulo3
            // 
            lblTitulo3.AutoSize = true;
            lblTitulo3.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitulo3.Location = new Point(20, 14);
            lblTitulo3.Name = "lblTitulo3";
            lblTitulo3.Size = new Size(47, 20);
            lblTitulo3.TabIndex = 0;
            lblTitulo3.Text = "Título";
            // 
            // pnlTarjeta4
            // 
            pnlTarjeta4.BackColor = Color.White;
            pnlTarjeta4.Controls.Add(lblValor4);
            pnlTarjeta4.Controls.Add(lblTitulo4);
            pnlTarjeta4.Dock = DockStyle.Fill;
            pnlTarjeta4.Location = new Point(861, 0);
            pnlTarjeta4.Margin = new Padding(12, 0, 0, 0);
            pnlTarjeta4.Name = "pnlTarjeta4";
            pnlTarjeta4.Size = new Size(271, 88);
            pnlTarjeta4.TabIndex = 3;
            // 
            // lblValor4
            // 
            lblValor4.AutoSize = true;
            lblValor4.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValor4.ForeColor = Color.FromArgb(30, 64, 130);
            lblValor4.Location = new Point(16, 38);
            lblValor4.Name = "lblValor4";
            lblValor4.Size = new Size(34, 40);
            lblValor4.TabIndex = 1;
            lblValor4.Text = "0";
            // 
            // lblTitulo4
            // 
            lblTitulo4.AutoSize = true;
            lblTitulo4.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitulo4.Location = new Point(20, 14);
            lblTitulo4.Name = "lblTitulo4";
            lblTitulo4.Size = new Size(47, 20);
            lblTitulo4.TabIndex = 0;
            lblTitulo4.Text = "Título";
            // 
            // pnlTabla
            // 
            pnlTabla.BackColor = Color.White;
            pnlTabla.Controls.Add(dgvReporte);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Location = new Point(0, 108);
            pnlTabla.Margin = new Padding(0);
            pnlTabla.Name = "pnlTabla";
            pnlTabla.Padding = new Padding(24);
            pnlTabla.Size = new Size(1132, 598);
            pnlTabla.TabIndex = 1;
            // 
            // dgvReporte
            // 
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.ColumnHeadersHeight = 29;
            dgvReporte.Dock = DockStyle.Fill;
            dgvReporte.Location = new Point(24, 24);
            dgvReporte.Margin = new Padding(0);
            dgvReporte.MultiSelect = false;
            dgvReporte.Name = "dgvReporte";
            dgvReporte.ReadOnly = true;
            dgvReporte.RowHeadersVisible = false;
            dgvReporte.RowHeadersWidth = 51;
            dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporte.Size = new Size(1084, 550);
            dgvReporte.TabIndex = 0;
            // 
            // pnlPagina
            // 
            pnlPagina.AutoScroll = true;
            pnlPagina.AutoScrollMinSize = new Size(1240, 620);
            pnlPagina.Controls.Add(tlpPrincipal);
            pnlPagina.Dock = DockStyle.Fill;
            pnlPagina.Location = new Point(0, 0);
            pnlPagina.Name = "pnlPagina";
            pnlPagina.Size = new Size(1500, 820);
            pnlPagina.TabIndex = 0;
            // 
            // FrReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1500, 820);
            Controls.Add(pnlPagina);
            Name = "FrReportes";
            Text = "Reportes";
            Load += FrReportes_Load;
            tlpPrincipal.ResumeLayout(false);
            tlpPrincipal.PerformLayout();
            pnlIzquierda.ResumeLayout(false);
            tlpOpciones.ResumeLayout(false);
            tlpOpciones.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlProgress.ResumeLayout(false);
            pnlDerecha.ResumeLayout(false);
            tlpDerecha.ResumeLayout(false);
            tlpTarjetas.ResumeLayout(false);
            pnlTarjeta1.ResumeLayout(false);
            pnlTarjeta1.PerformLayout();
            pnlTarjeta2.ResumeLayout(false);
            pnlTarjeta2.PerformLayout();
            pnlTarjeta3.ResumeLayout(false);
            pnlTarjeta3.PerformLayout();
            pnlTarjeta4.ResumeLayout(false);
            pnlTarjeta4.PerformLayout();
            pnlTabla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            pnlPagina.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpPrincipal;
        private Label lblTituloPagina;
        private Panel pnlIzquierda;
        private TableLayoutPanel tlpOpciones;
        private Label lblReportes;
        private ListBox lstReportes;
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
