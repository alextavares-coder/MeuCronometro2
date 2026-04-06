namespace MeuCronometro2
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
            components = new System.ComponentModel.Container();
            lblTempo = new Label();
            btnIniciar = new Button();
            btnPausar = new Button();
            btnZerar = new Button();
            btnVolta = new Button();
            lstVoltas = new ListBox();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblTempo
            // 
            lblTempo.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblTempo.Location = new Point(30, 27);
            lblTempo.Name = "lblTempo";
            lblTempo.Size = new Size(727, 192);
            lblTempo.TabIndex = 0;
            lblTempo.Text = "00:00:00.000";
            lblTempo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.LightGreen;
            btnIniciar.Location = new Point(86, 222);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(207, 34);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnPausar
            // 
            btnPausar.BackColor = Color.FromArgb(255, 128, 0);
            btnPausar.Location = new Point(293, 222);
            btnPausar.Name = "btnPausar";
            btnPausar.Size = new Size(207, 34);
            btnPausar.TabIndex = 2;
            btnPausar.Text = "Pausar";
            btnPausar.UseVisualStyleBackColor = false;
            btnPausar.Click += btnPausar_Click;
            // 
            // btnZerar
            // 
            btnZerar.BackColor = Color.LightCoral;
            btnZerar.Location = new Point(500, 222);
            btnZerar.Name = "btnZerar";
            btnZerar.Size = new Size(207, 34);
            btnZerar.TabIndex = 3;
            btnZerar.Text = "Zerar";
            btnZerar.UseVisualStyleBackColor = false;
            btnZerar.Click += btnZerar_Click;
            // 
            // btnVolta
            // 
            btnVolta.Location = new Point(293, 549);
            btnVolta.Name = "btnVolta";
            btnVolta.Size = new Size(207, 34);
            btnVolta.TabIndex = 4;
            btnVolta.Text = "Marcar Volta";
            btnVolta.UseVisualStyleBackColor = true;
            btnVolta.Click += btnVolta_Click;
            // 
            // lstVoltas
            // 
            lstVoltas.FormattingEnabled = true;
            lstVoltas.Location = new Point(30, 305);
            lstVoltas.Name = "lstVoltas";
            lstVoltas.Size = new Size(727, 204);
            lstVoltas.TabIndex = 5;
            // 
            // timer1
            // 
            timer1.Interval = 10;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 640);
            Controls.Add(lstVoltas);
            Controls.Add(btnVolta);
            Controls.Add(btnZerar);
            Controls.Add(btnPausar);
            Controls.Add(btnIniciar);
            Controls.Add(lblTempo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTempo;
        private Button btnIniciar;
        private Button btnPausar;
        private Button btnZerar;
        private Button btnVolta;
        private ListBox lstVoltas;
        private System.Windows.Forms.Timer timer1;
    }
}
