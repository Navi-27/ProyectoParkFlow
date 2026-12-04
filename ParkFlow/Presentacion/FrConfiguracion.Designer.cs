namespace ParkFlow.Presentacion
{
    partial class FrConfiguracion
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
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            pnlDatos = new Panel();
            lblSeccionTerreno = new Label();
            lblAnchoTerreno = new Label();
            nudAnchoTerreno = new NumericUpDown();
            lblLargoTerreno = new Label();
            nudLargoTerreno = new NumericUpDown();
            lblSeccionPlaza = new Label();
            lblAnchoPlaza = new Label();
            nudAnchoPlaza = new NumericUpDown();
            lblLargoPlaza = new Label();
            nudLargoPlaza = new NumericUpDown();
            lblPasillo = new Label();
            nudPasillo = new NumericUpDown();
            lblSeccionTipos = new Label();
            lblVisitantes = new Label();
            nudVisitantes = new NumericUpDown();
            lblMovilidad = new Label();
            nudMovilidad = new NumericUpDown();
            lblClave = new Label();
            pnlClave = new Panel();
            txtClave = new TextBox();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            pnlVista = new Panel();
            pbVista = new PictureBox();
            pnlResultados = new Panel();
            lblTituloPlazas = new Label();
            lblValorPlazas = new Label();
            lblDetallePlazas = new Label();
            lblTituloArea = new Label();
            lblValorArea = new Label();
            lblDetalleArea = new Label();
            lblTituloAprovechamiento = new Label();
            lblValorAprovechamiento = new Label();
            lblDetalleAprovechamiento = new Label();
            lblTituloEstimacion = new Label();
            lblValorEstimacion = new Label();
            lblDetalleEstimacion = new Label();
            lblOrientacion = new Label();
            pnlDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnchoTerreno).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLargoTerreno).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAnchoPlaza).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLargoPlaza).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPasillo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVisitantes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMovilidad).BeginInit();
            pnlClave.SuspendLayout();
            pnlVista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbVista).BeginInit();
            pnlResultados.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitulo.Location = new Point(22, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Configuración del parqueadero";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitulo.Location = new Point(24, 56);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Ingrese las medidas del terreno.";
            // 
            // pnlDatos
            // 
            pnlDatos.Controls.Add(lblSeccionTerreno);
            pnlDatos.Controls.Add(lblAnchoTerreno);
            pnlDatos.Controls.Add(nudAnchoTerreno);
            pnlDatos.Controls.Add(lblLargoTerreno);
            pnlDatos.Controls.Add(nudLargoTerreno);
            pnlDatos.Controls.Add(lblSeccionPlaza);
            pnlDatos.Controls.Add(lblAnchoPlaza);
            pnlDatos.Controls.Add(nudAnchoPlaza);
            pnlDatos.Controls.Add(lblLargoPlaza);
            pnlDatos.Controls.Add(nudLargoPlaza);
            pnlDatos.Controls.Add(lblPasillo);
            pnlDatos.Controls.Add(nudPasillo);
            pnlDatos.Controls.Add(lblSeccionTipos);
            pnlDatos.Controls.Add(lblVisitantes);
            pnlDatos.Controls.Add(nudVisitantes);
            pnlDatos.Controls.Add(lblMovilidad);
            pnlDatos.Controls.Add(nudMovilidad);
            pnlDatos.Controls.Add(lblClave);
            pnlDatos.Controls.Add(pnlClave);
            pnlDatos.Controls.Add(btnConfirmar);
            pnlDatos.Controls.Add(btnCancelar);
            pnlDatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlDatos.BackColor = Color.White;
            pnlDatos.Location = new Point(22, 88);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(340, 596);
            pnlDatos.TabIndex = 3;
            // 
            // lblSeccionTerreno
            // 
            lblSeccionTerreno.AutoSize = true;
            lblSeccionTerreno.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSeccionTerreno.ForeColor = Color.FromArgb(30, 64, 130);
            lblSeccionTerreno.Location = new Point(18, 12);
            lblSeccionTerreno.Name = "lblSeccionTerreno";
            lblSeccionTerreno.TabIndex = 4;
            lblSeccionTerreno.Text = "Terreno";
            // 
            // lblAnchoTerreno
            // 
            lblAnchoTerreno.AutoSize = true;
            lblAnchoTerreno.ForeColor = Color.FromArgb(107, 114, 128);
            lblAnchoTerreno.Location = new Point(20, 40);
            lblAnchoTerreno.Name = "lblAnchoTerreno";
            lblAnchoTerreno.TabIndex = 5;
            lblAnchoTerreno.Text = "Ancho del terreno (m)";
            // 
            // nudAnchoTerreno
            // 
            nudAnchoTerreno.DecimalPlaces = 1;
            nudAnchoTerreno.Font = new Font("Segoe UI", 10F);
            nudAnchoTerreno.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            nudAnchoTerreno.Location = new Point(20, 60);
            nudAnchoTerreno.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            nudAnchoTerreno.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudAnchoTerreno.Name = "nudAnchoTerreno";
            nudAnchoTerreno.Size = new Size(300, 30);
            nudAnchoTerreno.TabIndex = 6;
            nudAnchoTerreno.TextAlign = HorizontalAlignment.Right;
            nudAnchoTerreno.Value = new decimal(new int[] { 5, 0, 0, 0 });
            nudAnchoTerreno.ValueChanged += Medida_ValueChanged;
            // 
            // lblLargoTerreno
            // 
            lblLargoTerreno.AutoSize = true;
            lblLargoTerreno.ForeColor = Color.FromArgb(107, 114, 128);
            lblLargoTerreno.Location = new Point(20, 96);
            lblLargoTerreno.Name = "lblLargoTerreno";
            lblLargoTerreno.TabIndex = 7;
            lblLargoTerreno.Text = "Largo del terreno (m)";
            // 
            // nudLargoTerreno
            // 
            nudLargoTerreno.DecimalPlaces = 1;
            nudLargoTerreno.Font = new Font("Segoe UI", 10F);
            nudLargoTerreno.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            nudLargoTerreno.Location = new Point(20, 116);
            nudLargoTerreno.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            nudLargoTerreno.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudLargoTerreno.Name = "nudLargoTerreno";
            nudLargoTerreno.Size = new Size(300, 30);
            nudLargoTerreno.TabIndex = 8;
            nudLargoTerreno.TextAlign = HorizontalAlignment.Right;
            nudLargoTerreno.Value = new decimal(new int[] { 5, 0, 0, 0 });
            nudLargoTerreno.ValueChanged += Medida_ValueChanged;
            // 
            // lblSeccionPlaza
            // 
            lblSeccionPlaza.AutoSize = true;
            lblSeccionPlaza.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSeccionPlaza.ForeColor = Color.FromArgb(30, 64, 130);
            lblSeccionPlaza.Location = new Point(18, 156);
            lblSeccionPlaza.Name = "lblSeccionPlaza";
            lblSeccionPlaza.TabIndex = 9;
            lblSeccionPlaza.Text = "Plaza y pasillo";
            // 
            // lblAnchoPlaza
            // 
            lblAnchoPlaza.AutoSize = true;
            lblAnchoPlaza.ForeColor = Color.FromArgb(107, 114, 128);
            lblAnchoPlaza.Location = new Point(20, 184);
            lblAnchoPlaza.Name = "lblAnchoPlaza";
            lblAnchoPlaza.TabIndex = 10;
            lblAnchoPlaza.Text = "Ancho de cada plaza (m)";
            // 
            // nudAnchoPlaza
            // 
            nudAnchoPlaza.DecimalPlaces = 2;
            nudAnchoPlaza.Font = new Font("Segoe UI", 10F);
            nudAnchoPlaza.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudAnchoPlaza.Location = new Point(20, 204);
            nudAnchoPlaza.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            nudAnchoPlaza.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            nudAnchoPlaza.Name = "nudAnchoPlaza";
            nudAnchoPlaza.Size = new Size(300, 30);
            nudAnchoPlaza.TabIndex = 11;
            nudAnchoPlaza.TextAlign = HorizontalAlignment.Right;
            nudAnchoPlaza.Value = new decimal(new int[] { 2, 0, 0, 0 });
            nudAnchoPlaza.ValueChanged += Medida_ValueChanged;
            // 
            // lblLargoPlaza
            // 
            lblLargoPlaza.AutoSize = true;
            lblLargoPlaza.ForeColor = Color.FromArgb(107, 114, 128);
            lblLargoPlaza.Location = new Point(20, 240);
            lblLargoPlaza.Name = "lblLargoPlaza";
            lblLargoPlaza.TabIndex = 12;
            lblLargoPlaza.Text = "Largo de cada plaza (m)";
            // 
            // nudLargoPlaza
            // 
            nudLargoPlaza.DecimalPlaces = 2;
            nudLargoPlaza.Font = new Font("Segoe UI", 10F);
            nudLargoPlaza.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudLargoPlaza.Location = new Point(20, 260);
            nudLargoPlaza.Maximum = new decimal(new int[] { 7, 0, 0, 0 });
            nudLargoPlaza.Minimum = new decimal(new int[] { 4, 0, 0, 0 });
            nudLargoPlaza.Name = "nudLargoPlaza";
            nudLargoPlaza.Size = new Size(300, 30);
            nudLargoPlaza.TabIndex = 13;
            nudLargoPlaza.TextAlign = HorizontalAlignment.Right;
            nudLargoPlaza.Value = new decimal(new int[] { 4, 0, 0, 0 });
            nudLargoPlaza.ValueChanged += Medida_ValueChanged;
            // 
            // lblPasillo
            // 
            lblPasillo.AutoSize = true;
            lblPasillo.ForeColor = Color.FromArgb(107, 114, 128);
            lblPasillo.Location = new Point(20, 296);
            lblPasillo.Name = "lblPasillo";
            lblPasillo.TabIndex = 14;
            lblPasillo.Text = "Ancho del pasillo (m)";
            // 
            // nudPasillo
            // 
            nudPasillo.DecimalPlaces = 1;
            nudPasillo.Font = new Font("Segoe UI", 10F);
            nudPasillo.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudPasillo.Location = new Point(20, 316);
            nudPasillo.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudPasillo.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            nudPasillo.Name = "nudPasillo";
            nudPasillo.Size = new Size(300, 30);
            nudPasillo.TabIndex = 15;
            nudPasillo.TextAlign = HorizontalAlignment.Right;
            nudPasillo.Value = new decimal(new int[] { 3, 0, 0, 0 });
            nudPasillo.ValueChanged += Medida_ValueChanged;
            // 
            // lblSeccionTipos
            // 
            lblSeccionTipos.AutoSize = true;
            lblSeccionTipos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSeccionTipos.ForeColor = Color.FromArgb(30, 64, 130);
            lblSeccionTipos.Location = new Point(18, 356);
            lblSeccionTipos.Name = "lblSeccionTipos";
            lblSeccionTipos.TabIndex = 16;
            lblSeccionTipos.Text = "Tipos de plaza";
            // 
            // lblVisitantes
            // 
            lblVisitantes.AutoSize = true;
            lblVisitantes.ForeColor = Color.FromArgb(107, 114, 128);
            lblVisitantes.Location = new Point(20, 384);
            lblVisitantes.Name = "lblVisitantes";
            lblVisitantes.TabIndex = 17;
            lblVisitantes.Text = "Plazas para visitantes (%)";
            // 
            // nudVisitantes
            // 
            nudVisitantes.DecimalPlaces = 0;
            nudVisitantes.Font = new Font("Segoe UI", 10F);
            nudVisitantes.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudVisitantes.Location = new Point(20, 404);
            nudVisitantes.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudVisitantes.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudVisitantes.Name = "nudVisitantes";
            nudVisitantes.Size = new Size(300, 30);
            nudVisitantes.TabIndex = 18;
            nudVisitantes.TextAlign = HorizontalAlignment.Right;
            nudVisitantes.Value = new decimal(new int[] { 0, 0, 0, 0 });
            nudVisitantes.ValueChanged += Medida_ValueChanged;
            // 
            // lblMovilidad
            // 
            lblMovilidad.AutoSize = true;
            lblMovilidad.ForeColor = Color.FromArgb(107, 114, 128);
            lblMovilidad.Location = new Point(20, 440);
            lblMovilidad.Name = "lblMovilidad";
            lblMovilidad.TabIndex = 19;
            lblMovilidad.Text = "1 de movilidad reducida por cada (plazas)";
            // 
            // nudMovilidad
            // 
            nudMovilidad.DecimalPlaces = 0;
            nudMovilidad.Font = new Font("Segoe UI", 10F);
            nudMovilidad.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            nudMovilidad.Location = new Point(20, 460);
            nudMovilidad.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudMovilidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMovilidad.Name = "nudMovilidad";
            nudMovilidad.Size = new Size(300, 30);
            nudMovilidad.TabIndex = 20;
            nudMovilidad.TextAlign = HorizontalAlignment.Right;
            nudMovilidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudMovilidad.ValueChanged += Medida_ValueChanged;
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.ForeColor = Color.FromArgb(107, 114, 128);
            lblClave.Location = new Point(20, 498);
            lblClave.Name = "lblClave";
            lblClave.TabIndex = 21;
            lblClave.Text = "Contraseña del administrador";
            // 
            // pnlClave
            // 
            pnlClave.Controls.Add(txtClave);
            pnlClave.Location = new Point(20, 518);
            pnlClave.Name = "pnlClave";
            pnlClave.Size = new Size(300, 32);
            pnlClave.TabIndex = 22;
            pnlClave.Tag = "campo";
            // 
            // txtClave
            // 
            txtClave.BorderStyle = BorderStyle.None;
            txtClave.Font = new Font("Segoe UI", 10F);
            txtClave.Location = new Point(8, 6);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(284, 23);
            txtClave.TabIndex = 23;
            txtClave.UseSystemPasswordChar = true;
            // 
            // btnConfirmar
            // 
            btnConfirmar.BackColor = Color.FromArgb(30, 64, 130);
            btnConfirmar.FlatAppearance.BorderColor = Color.FromArgb(30, 64, 130);
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Location = new Point(20, 558);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(146, 38);
            btnConfirmar.TabIndex = 24;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.White;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.FromArgb(31, 41, 55);
            btnCancelar.Location = new Point(174, 558);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(146, 38);
            btnCancelar.TabIndex = 25;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // pnlVista
            // 
            pnlVista.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlVista.BackColor = Color.White;
            pnlVista.Controls.Add(pbVista);
            pnlVista.Location = new Point(376, 88);
            pnlVista.Name = "pnlVista";
            pnlVista.Padding = new Padding(8);
            pnlVista.Size = new Size(840, 470);
            pnlVista.TabIndex = 26;
            // 
            // pbVista
            // 
            pbVista.BackColor = Color.White;
            pbVista.Dock = DockStyle.Fill;
            pbVista.Location = new Point(8, 8);
            pbVista.Name = "pbVista";
            pbVista.Size = new Size(824, 454);
            pbVista.TabIndex = 27;
            pbVista.TabStop = false;
            pbVista.Paint += pbVista_Paint;
            pbVista.Resize += pbVista_Resize;
            // 
            // pnlResultados
            // 
            pnlResultados.Controls.Add(lblTituloPlazas);
            pnlResultados.Controls.Add(lblValorPlazas);
            pnlResultados.Controls.Add(lblDetallePlazas);
            pnlResultados.Controls.Add(lblTituloArea);
            pnlResultados.Controls.Add(lblValorArea);
            pnlResultados.Controls.Add(lblDetalleArea);
            pnlResultados.Controls.Add(lblTituloAprovechamiento);
            pnlResultados.Controls.Add(lblValorAprovechamiento);
            pnlResultados.Controls.Add(lblDetalleAprovechamiento);
            pnlResultados.Controls.Add(lblTituloEstimacion);
            pnlResultados.Controls.Add(lblValorEstimacion);
            pnlResultados.Controls.Add(lblDetalleEstimacion);
            pnlResultados.Controls.Add(lblOrientacion);
            pnlResultados.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlResultados.BackColor = Color.White;
            pnlResultados.Location = new Point(376, 566);
            pnlResultados.Name = "pnlResultados";
            pnlResultados.Size = new Size(840, 118);
            pnlResultados.TabIndex = 28;
            // 
            // lblTituloPlazas
            // 
            lblTituloPlazas.AutoSize = true;
            lblTituloPlazas.ForeColor = Color.FromArgb(107, 114, 128);
            lblTituloPlazas.Location = new Point(16, 10);
            lblTituloPlazas.Name = "lblTituloPlazas";
            lblTituloPlazas.TabIndex = 29;
            lblTituloPlazas.Text = "Plazas que caben";
            // 
            // lblValorPlazas
            // 
            lblValorPlazas.AutoSize = true;
            lblValorPlazas.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValorPlazas.ForeColor = Color.FromArgb(30, 64, 130);
            lblValorPlazas.Location = new Point(16, 30);
            lblValorPlazas.Name = "lblValorPlazas";
            lblValorPlazas.TabIndex = 30;
            lblValorPlazas.Text = "0";
            // 
            // lblDetallePlazas
            // 
            lblDetallePlazas.AutoSize = true;
            lblDetallePlazas.Font = new Font("Segoe UI", 8.5F);
            lblDetallePlazas.ForeColor = Color.FromArgb(107, 114, 128);
            lblDetallePlazas.Location = new Point(16, 70);
            lblDetallePlazas.Name = "lblDetallePlazas";
            lblDetallePlazas.TabIndex = 31;
            lblDetallePlazas.Text = "";
            // 
            // lblTituloArea
            // 
            lblTituloArea.AutoSize = true;
            lblTituloArea.ForeColor = Color.FromArgb(107, 114, 128);
            lblTituloArea.Location = new Point(224, 10);
            lblTituloArea.Name = "lblTituloArea";
            lblTituloArea.TabIndex = 32;
            lblTituloArea.Text = "Área del terreno";
            // 
            // lblValorArea
            // 
            lblValorArea.AutoSize = true;
            lblValorArea.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValorArea.ForeColor = Color.FromArgb(30, 64, 130);
            lblValorArea.Location = new Point(224, 30);
            lblValorArea.Name = "lblValorArea";
            lblValorArea.TabIndex = 33;
            lblValorArea.Text = "0";
            // 
            // lblDetalleArea
            // 
            lblDetalleArea.AutoSize = true;
            lblDetalleArea.Font = new Font("Segoe UI", 8.5F);
            lblDetalleArea.ForeColor = Color.FromArgb(107, 114, 128);
            lblDetalleArea.Location = new Point(224, 70);
            lblDetalleArea.Name = "lblDetalleArea";
            lblDetalleArea.TabIndex = 34;
            lblDetalleArea.Text = "";
            // 
            // lblTituloAprovechamiento
            // 
            lblTituloAprovechamiento.AutoSize = true;
            lblTituloAprovechamiento.ForeColor = Color.FromArgb(107, 114, 128);
            lblTituloAprovechamiento.Location = new Point(432, 10);
            lblTituloAprovechamiento.Name = "lblTituloAprovechamiento";
            lblTituloAprovechamiento.TabIndex = 35;
            lblTituloAprovechamiento.Text = "Área aprovechada";
            // 
            // lblValorAprovechamiento
            // 
            lblValorAprovechamiento.AutoSize = true;
            lblValorAprovechamiento.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValorAprovechamiento.ForeColor = Color.FromArgb(30, 64, 130);
            lblValorAprovechamiento.Location = new Point(432, 30);
            lblValorAprovechamiento.Name = "lblValorAprovechamiento";
            lblValorAprovechamiento.TabIndex = 36;
            lblValorAprovechamiento.Text = "0";
            // 
            // lblDetalleAprovechamiento
            // 
            lblDetalleAprovechamiento.AutoSize = true;
            lblDetalleAprovechamiento.Font = new Font("Segoe UI", 8.5F);
            lblDetalleAprovechamiento.ForeColor = Color.FromArgb(107, 114, 128);
            lblDetalleAprovechamiento.Location = new Point(432, 70);
            lblDetalleAprovechamiento.Name = "lblDetalleAprovechamiento";
            lblDetalleAprovechamiento.TabIndex = 37;
            lblDetalleAprovechamiento.Text = "";
            // 
            // lblTituloEstimacion
            // 
            lblTituloEstimacion.AutoSize = true;
            lblTituloEstimacion.ForeColor = Color.FromArgb(107, 114, 128);
            lblTituloEstimacion.Location = new Point(640, 10);
            lblTituloEstimacion.Name = "lblTituloEstimacion";
            lblTituloEstimacion.TabIndex = 38;
            lblTituloEstimacion.Text = "Estimación por área";
            // 
            // lblValorEstimacion
            // 
            lblValorEstimacion.AutoSize = true;
            lblValorEstimacion.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblValorEstimacion.ForeColor = Color.FromArgb(30, 64, 130);
            lblValorEstimacion.Location = new Point(640, 30);
            lblValorEstimacion.Name = "lblValorEstimacion";
            lblValorEstimacion.TabIndex = 39;
            lblValorEstimacion.Text = "0";
            // 
            // lblDetalleEstimacion
            // 
            lblDetalleEstimacion.AutoSize = true;
            lblDetalleEstimacion.Font = new Font("Segoe UI", 8.5F);
            lblDetalleEstimacion.ForeColor = Color.FromArgb(107, 114, 128);
            lblDetalleEstimacion.Location = new Point(640, 70);
            lblDetalleEstimacion.Name = "lblDetalleEstimacion";
            lblDetalleEstimacion.TabIndex = 40;
            lblDetalleEstimacion.Text = "";
            // 
            // lblOrientacion
            // 
            lblOrientacion.AutoSize = true;
            lblOrientacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrientacion.ForeColor = Color.FromArgb(31, 41, 55);
            lblOrientacion.Location = new Point(16, 92);
            lblOrientacion.Name = "lblOrientacion";
            lblOrientacion.TabIndex = 41;
            lblOrientacion.Text = "";
            // 
            // FrConfiguracion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            CancelButton = btnCancelar;
            ClientSize = new Size(1238, 700);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(pnlDatos);
            Controls.Add(pnlVista);
            Controls.Add(pnlResultados);
            MinimizeBox = false;
            MinimumSize = new Size(1100, 747);
            Name = "FrConfiguracion";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configuración del parqueadero";
            Load += FrConfiguracion_Load;
            pnlDatos.ResumeLayout(false);
            pnlDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnchoTerreno).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLargoTerreno).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAnchoPlaza).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLargoPlaza).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPasillo).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVisitantes).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMovilidad).EndInit();
            pnlClave.ResumeLayout(false);
            pnlClave.PerformLayout();
            pnlVista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbVista).EndInit();
            pnlResultados.ResumeLayout(false);
            pnlResultados.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel pnlDatos;
        private Label lblSeccionTerreno;
        private Label lblAnchoTerreno;
        private NumericUpDown nudAnchoTerreno;
        private Label lblLargoTerreno;
        private NumericUpDown nudLargoTerreno;
        private Label lblSeccionPlaza;
        private Label lblAnchoPlaza;
        private NumericUpDown nudAnchoPlaza;
        private Label lblLargoPlaza;
        private NumericUpDown nudLargoPlaza;
        private Label lblPasillo;
        private NumericUpDown nudPasillo;
        private Label lblSeccionTipos;
        private Label lblVisitantes;
        private NumericUpDown nudVisitantes;
        private Label lblMovilidad;
        private NumericUpDown nudMovilidad;
        private Label lblClave;
        private Panel pnlClave;
        private TextBox txtClave;
        private Button btnConfirmar;
        private Button btnCancelar;
        private Panel pnlVista;
        private PictureBox pbVista;
        private Panel pnlResultados;
        private Label lblTituloPlazas;
        private Label lblValorPlazas;
        private Label lblDetallePlazas;
        private Label lblTituloArea;
        private Label lblValorArea;
        private Label lblDetalleArea;
        private Label lblTituloAprovechamiento;
        private Label lblValorAprovechamiento;
        private Label lblDetalleAprovechamiento;
        private Label lblTituloEstimacion;
        private Label lblValorEstimacion;
        private Label lblDetalleEstimacion;
        private Label lblOrientacion;
    }
}
