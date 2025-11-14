namespace SimuladorTransporteSV
{
    partial class From1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pbMapa = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            cmbOrigen = new ComboBox();
            cmbDestino = new ComboBox();
            btnExplorar = new Button();
            btnBuscarRuta = new Button();
            lblTiempoTotal = new Label();
            lstResultados = new ListBox();
            ((System.ComponentModel.ISupportInitialize)pbMapa).BeginInit();
            SuspendLayout();
            // 
            // pbMapa
            // 
            pbMapa.Image = Properties.Resources.mapa_de_san_salvador;
            pbMapa.Location = new Point(12, 12);
            pbMapa.Name = "pbMapa";
            pbMapa.Size = new Size(954, 610);
            pbMapa.SizeMode = PictureBoxSizeMode.StretchImage;
            pbMapa.TabIndex = 0;
            pbMapa.TabStop = false;
            pbMapa.Paint += pbMapa_Paint;
            pbMapa.MouseClick += pbMapa_MouseClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1012, 52);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 1;
            label1.Text = "Origen: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1011, 108);
            label2.Name = "label2";
            label2.Size = new Size(63, 20);
            label2.TabIndex = 2;
            label2.Text = "Destino:";
            // 
            // cmbOrigen
            // 
            cmbOrigen.FormattingEnabled = true;
            cmbOrigen.Location = new Point(1086, 55);
            cmbOrigen.Name = "cmbOrigen";
            cmbOrigen.Size = new Size(280, 28);
            cmbOrigen.TabIndex = 3;
            cmbOrigen.SelectedIndexChanged += cmbOrigen_SelectedIndexChanged;
            // 
            // cmbDestino
            // 
            cmbDestino.FormattingEnabled = true;
            cmbDestino.Location = new Point(1086, 108);
            cmbDestino.Name = "cmbDestino";
            cmbDestino.Size = new Size(280, 28);
            cmbDestino.TabIndex = 4;
            // 
            // btnExplorar
            // 
            btnExplorar.Location = new Point(1023, 197);
            btnExplorar.Name = "btnExplorar";
            btnExplorar.Size = new Size(152, 61);
            btnExplorar.TabIndex = 5;
            btnExplorar.Text = "Explorar";
            btnExplorar.UseVisualStyleBackColor = true;
            btnExplorar.Click += btnExplorar_Click;
            // 
            // btnBuscarRuta
            // 
            btnBuscarRuta.Location = new Point(1219, 197);
            btnBuscarRuta.Name = "btnBuscarRuta";
            btnBuscarRuta.Size = new Size(147, 61);
            btnBuscarRuta.TabIndex = 6;
            btnBuscarRuta.Text = "Buscar";
            btnBuscarRuta.UseVisualStyleBackColor = true;
            btnBuscarRuta.Click += btnBuscarRuta_Click;
            // 
            // lblTiempoTotal
            // 
            lblTiempoTotal.AutoSize = true;
            lblTiempoTotal.Location = new Point(1023, 337);
            lblTiempoTotal.Name = "lblTiempoTotal";
            lblTiempoTotal.Size = new Size(12, 20);
            lblTiempoTotal.TabIndex = 7;
            lblTiempoTotal.Text = ":";
            // 
            // lstResultados
            // 
            lstResultados.FormattingEnabled = true;
            lstResultados.Location = new Point(1023, 276);
            lstResultados.Name = "lstResultados";
            lstResultados.Size = new Size(302, 44);
            lstResultados.TabIndex = 8;
            // 
            // From1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 128);
            ClientSize = new Size(1450, 645);
            Controls.Add(lstResultados);
            Controls.Add(lblTiempoTotal);
            Controls.Add(btnBuscarRuta);
            Controls.Add(btnExplorar);
            Controls.Add(cmbDestino);
            Controls.Add(cmbOrigen);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pbMapa);
            Name = "From1";
            Text = "OreoMaps";
            ((System.ComponentModel.ISupportInitialize)pbMapa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbMapa;
        private Label label1;
        private Label label2;
        private ComboBox cmbOrigen;
        private ComboBox cmbDestino;
        private Button btnExplorar;
        private Button btnBuscarRuta;
        private Label lblTiempoTotal;
        private ListBox lstResultados;
    }
}
