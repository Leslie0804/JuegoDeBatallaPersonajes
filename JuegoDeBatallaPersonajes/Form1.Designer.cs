namespace JuegoDeBatallaPersonajes
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblJugador = new Label();
            lblVidaJugador = new Label();
            lblVidEnemigo = new Label();
            cmbPersonaje = new ComboBox();
            btnCrear = new Button();
            btnAtacar = new Button();
            btEspecial = new Button();
            pbVidaJugador = new ProgressBar();
            pbVidaEnemigo = new ProgressBar();
            txtLog = new TextBox();
            picPersonaje = new PictureBox();
            picEnemigo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picPersonaje).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemigo).BeginInit();
            SuspendLayout();
            // 
            // lblJugador
            // 
            lblJugador.AutoSize = true;
            lblJugador.Font = new Font("Castellar", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJugador.Location = new Point(68, 487);
            lblJugador.Name = "lblJugador";
            lblJugador.Size = new Size(189, 16);
            lblJugador.TabIndex = 0;
            lblJugador.Text = "Seleccione su jugador";
            lblJugador.Click += label1_Click;
            // 
            // lblVidaJugador
            // 
            lblVidaJugador.AutoSize = true;
            lblVidaJugador.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVidaJugador.ForeColor = SystemColors.WindowText;
            lblVidaJugador.Location = new Point(68, 84);
            lblVidaJugador.Name = "lblVidaJugador";
            lblVidaJugador.Size = new Size(115, 24);
            lblVidaJugador.TabIndex = 1;
            lblVidaJugador.Text = "JUGADOR 1";
            // 
            // lblVidEnemigo
            // 
            lblVidEnemigo.AutoSize = true;
            lblVidEnemigo.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVidEnemigo.Location = new Point(836, 84);
            lblVidEnemigo.Name = "lblVidEnemigo";
            lblVidEnemigo.Size = new Size(96, 24);
            lblVidEnemigo.TabIndex = 2;
            lblVidEnemigo.Text = "ENEMIGO";
            lblVidEnemigo.Click += lblVidEnemigo_Click;
            // 
            // cmbPersonaje
            // 
            cmbPersonaje.FormattingEnabled = true;
            cmbPersonaje.Items.AddRange(new object[] { "Guerrero", "Mago", "Arquero" });
            cmbPersonaje.Location = new Point(68, 506);
            cmbPersonaje.Name = "cmbPersonaje";
            cmbPersonaje.Size = new Size(194, 28);
            cmbPersonaje.TabIndex = 4;
            cmbPersonaje.SelectedIndexChanged += cmbPersonaje_SelectedIndexChanged;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(296, 506);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(150, 28);
            btnCrear.TabIndex = 5;
            btnCrear.Text = "Crear Personaje";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnAtacar
            // 
            btnAtacar.BackColor = SystemColors.ButtonHighlight;
            btnAtacar.Font = new Font("Stencil", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAtacar.ForeColor = SystemColors.ControlText;
            btnAtacar.Location = new Point(573, 523);
            btnAtacar.Name = "btnAtacar";
            btnAtacar.Size = new Size(159, 86);
            btnAtacar.TabIndex = 6;
            btnAtacar.Text = "Atacar";
            btnAtacar.UseVisualStyleBackColor = false;
            btnAtacar.Click += btnAtacar_Click;
            // 
            // btEspecial
            // 
            btEspecial.BackColor = SystemColors.ControlLightLight;
            btEspecial.Font = new Font("Stencil", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btEspecial.Location = new Point(773, 524);
            btEspecial.Name = "btEspecial";
            btEspecial.Size = new Size(159, 86);
            btEspecial.TabIndex = 7;
            btEspecial.Text = "Ataque Especial";
            btEspecial.UseVisualStyleBackColor = false;
            btEspecial.Click += btEspecial_Click;
            // 
            // pbVidaJugador
            // 
            pbVidaJugador.Location = new Point(68, 52);
            pbVidaJugador.Maximum = 120;
            pbVidaJugador.Name = "pbVidaJugador";
            pbVidaJugador.Size = new Size(378, 29);
            pbVidaJugador.TabIndex = 8;
            pbVidaJugador.Click += pbVidaJugador_Click;
            // 
            // pbVidaEnemigo
            // 
            pbVidaEnemigo.Location = new Point(554, 52);
            pbVidaEnemigo.Maximum = 120;
            pbVidaEnemigo.Name = "pbVidaEnemigo";
            pbVidaEnemigo.Size = new Size(378, 29);
            pbVidaEnemigo.TabIndex = 9;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(68, 540);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(378, 70);
            txtLog.TabIndex = 10;
            txtLog.TextChanged += textBox1_TextChanged;
            // 
            // picPersonaje
            // 
            picPersonaje.BorderStyle = BorderStyle.FixedSingle;
            picPersonaje.Location = new Point(132, 164);
            picPersonaje.Name = "picPersonaje";
            picPersonaje.Size = new Size(244, 205);
            picPersonaje.SizeMode = PictureBoxSizeMode.Zoom;
            picPersonaje.TabIndex = 11;
            picPersonaje.TabStop = false;
            // 
            // picEnemigo
            // 
            picEnemigo.Image = (Image)resources.GetObject("picEnemigo.Image");
            picEnemigo.Location = new Point(653, 164);
            picEnemigo.Name = "picEnemigo";
            picEnemigo.Size = new Size(217, 235);
            picEnemigo.SizeMode = PictureBoxSizeMode.Zoom;
            picEnemigo.TabIndex = 12;
            picEnemigo.TabStop = false;
            picEnemigo.Click += pictureBox2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 639);
            Controls.Add(picEnemigo);
            Controls.Add(picPersonaje);
            Controls.Add(txtLog);
            Controls.Add(pbVidaEnemigo);
            Controls.Add(pbVidaJugador);
            Controls.Add(btEspecial);
            Controls.Add(btnAtacar);
            Controls.Add(btnCrear);
            Controls.Add(cmbPersonaje);
            Controls.Add(lblVidEnemigo);
            Controls.Add(lblVidaJugador);
            Controls.Add(lblJugador);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picPersonaje).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemigo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJugador;
        private Label lblVidaJugador;
        private Label lblVidEnemigo;
        private ComboBox cmbPersonaje;
        private Button btnCrear;
        private Button btnAtacar;
        private Button btEspecial;
        private ProgressBar pbVidaJugador;
        private ProgressBar pbVidaEnemigo;
        private TextBox txtLog;
        private PictureBox picPersonaje;
        private PictureBox picEnemigo;
    }
}
