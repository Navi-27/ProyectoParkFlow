namespace ParkFlow.Presentacion
{
    partial class FrMapa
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
            lblResumen = new Label();
            btnActualizar = new Button();
            btnConfigurar = new Button();
            pbMapa = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbMapa).BeginInit();
            SuspendLayout();
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblResumen.Location = new Point(10, 11);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(0, 21);
            lblResumen.TabIndex = 0;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActualizar.Location = new Point(866, 9);
            btnActualizar.Margin = new Padding(3, 2, 3, 2);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(130, 26);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnConfigurar
            // 
            btnConfigurar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfigurar.BackColor = Color.FromArgb(30, 64, 130);
            btnConfigurar.FlatAppearance.BorderColor = Color.FromArgb(30, 64, 130);
            btnConfigurar.FlatStyle = FlatStyle.Flat;
            btnConfigurar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfigurar.ForeColor = Color.White;
            btnConfigurar.Location = new Point(730, 9);
            btnConfigurar.Margin = new Padding(3, 2, 3, 2);
            btnConfigurar.Name = "btnConfigurar";
            btnConfigurar.Size = new Size(130, 26);
            btnConfigurar.TabIndex = 4;
            btnConfigurar.Text = "Configurar";
            btnConfigurar.UseVisualStyleBackColor = false;
            btnConfigurar.Click += btnConfigurar_Click;
            // 
            // pbMapa
            // 
            pbMapa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbMapa.BackColor = Color.White;
            pbMapa.BorderStyle = BorderStyle.FixedSingle;
            pbMapa.Cursor = Cursors.Hand;
            pbMapa.Location = new Point(10, 42);
            pbMapa.Margin = new Padding(3, 2, 3, 2);
            pbMapa.Name = "pbMapa";
            pbMapa.Size = new Size(986, 371);
            pbMapa.TabIndex = 2;
            pbMapa.TabStop = false;
            pbMapa.Paint += pbMapa_Paint;
            pbMapa.MouseClick += pbMapa_MouseClick;
            pbMapa.Resize += pbMapa_Resize;
            // 
            // FrMapa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 456);
            Controls.Add(lblResumen);
            Controls.Add(btnActualizar);
            Controls.Add(btnConfigurar);
            Controls.Add(pbMapa);
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(893, 495);
            Name = "FrMapa";
            Text = "Mapa de plazas";
            Activated += FrMapa_Activated;
            Load += FrMapa_Load;
            ((System.ComponentModel.ISupportInitialize)pbMapa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResumen;
        private Button btnActualizar;
        private Button btnConfigurar;
        private PictureBox pbMapa;
    }
}
