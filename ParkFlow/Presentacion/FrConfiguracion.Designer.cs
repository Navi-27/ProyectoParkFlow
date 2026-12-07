﻿namespace ParkFlow.Presentacion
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
            lblAncho = new Label();
            pnlAncho = new Panel();
            txtAncho = new TextBox();
            lblLargo = new Label();
            pnlLargo = new Panel();
            txtLargo = new TextBox();
            lblPlazas = new Label();
            lblDetalle = new Label();
            lblEstimacion = new Label();
            btnGuardar = new Button();
            btnCancelar = new Button();
            pnlAncho.SuspendLayout();
            pnlLargo.SuspendLayout();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitulo.Location = new Point(22, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Configurar parqueadero";
            //
            // lblSubtitulo
            //
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitulo.Location = new Point(24, 54);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Escriba el ancho y el largo del terreno en metros.";
            //
            // lblAncho
            //
            lblAncho.AutoSize = true;
            lblAncho.ForeColor = Color.FromArgb(107, 114, 128);
            lblAncho.Location = new Point(24, 90);
            lblAncho.Name = "lblAncho";
            lblAncho.TabIndex = 2;
            lblAncho.Text = "Ancho del terreno (m)";
            //
            // pnlAncho
            //
            pnlAncho.Controls.Add(txtAncho);
            pnlAncho.Location = new Point(24, 112);
            pnlAncho.Name = "pnlAncho";
            pnlAncho.Size = new Size(372, 32);
            pnlAncho.TabIndex = 3;
            pnlAncho.Tag = "campo";
            //
            // txtAncho
            //
            txtAncho.BorderStyle = BorderStyle.None;
            txtAncho.Font = new Font("Segoe UI", 10F);
            txtAncho.Location = new Point(8, 6);
            txtAncho.Name = "txtAncho";
            txtAncho.Size = new Size(356, 23);
            txtAncho.TabIndex = 4;
            txtAncho.TextChanged += Medida_TextChanged;
            //
            // lblLargo
            //
            lblLargo.AutoSize = true;
            lblLargo.ForeColor = Color.FromArgb(107, 114, 128);
            lblLargo.Location = new Point(24, 156);
            lblLargo.Name = "lblLargo";
            lblLargo.TabIndex = 5;
            lblLargo.Text = "Largo del terreno (m)";
            //
            // pnlLargo
            //
            pnlLargo.Controls.Add(txtLargo);
            pnlLargo.Location = new Point(24, 178);
            pnlLargo.Name = "pnlLargo";
            pnlLargo.Size = new Size(372, 32);
            pnlLargo.TabIndex = 6;
            pnlLargo.Tag = "campo";
            //
            // txtLargo
            //
            txtLargo.BorderStyle = BorderStyle.None;
            txtLargo.Font = new Font("Segoe UI", 10F);
            txtLargo.Location = new Point(8, 6);
            txtLargo.Name = "txtLargo";
            txtLargo.Size = new Size(356, 23);
            txtLargo.TabIndex = 7;
            txtLargo.TextChanged += Medida_TextChanged;
            //
            // lblPlazas
            //
            lblPlazas.AutoSize = true;
            lblPlazas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPlazas.ForeColor = Color.FromArgb(30, 64, 130);
            lblPlazas.Location = new Point(24, 228);
            lblPlazas.Name = "lblPlazas";
            lblPlazas.TabIndex = 8;
            lblPlazas.Text = "";
            //
            // lblDetalle
            //
            lblDetalle.AutoSize = true;
            lblDetalle.ForeColor = Color.FromArgb(107, 114, 128);
            lblDetalle.Location = new Point(24, 260);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.TabIndex = 9;
            lblDetalle.Text = "";
            //
            // lblEstimacion
            //
            lblEstimacion.AutoSize = true;
            lblEstimacion.ForeColor = Color.FromArgb(107, 114, 128);
            lblEstimacion.Location = new Point(24, 284);
            lblEstimacion.Name = "lblEstimacion";
            lblEstimacion.TabIndex = 10;
            lblEstimacion.Text = "";
            //
            // btnGuardar
            //
            btnGuardar.BackColor = Color.FromArgb(30, 64, 130);
            btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(30, 64, 130);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(24, 324);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(180, 38);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            //
            // btnCancelar
            //
            btnCancelar.BackColor = Color.White;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.FromArgb(31, 41, 55);
            btnCancelar.Location = new Point(216, 324);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(180, 38);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            //
            // FrConfiguracion
            //
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(420, 384);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblAncho);
            Controls.Add(pnlAncho);
            Controls.Add(lblLargo);
            Controls.Add(pnlLargo);
            Controls.Add(lblPlazas);
            Controls.Add(lblDetalle);
            Controls.Add(lblEstimacion);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrConfiguracion";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configurar parqueadero";
            Load += FrConfiguracion_Load;
            pnlAncho.ResumeLayout(false);
            pnlAncho.PerformLayout();
            pnlLargo.ResumeLayout(false);
            pnlLargo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblAncho;
        private Panel pnlAncho;
        private TextBox txtAncho;
        private Label lblLargo;
        private Panel pnlLargo;
        private TextBox txtLargo;
        private Label lblPlazas;
        private Label lblDetalle;
        private Label lblEstimacion;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
