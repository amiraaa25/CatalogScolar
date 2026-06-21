namespace CatalogScolar
{
    partial class LoginForm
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
            pictureBox1 = new PictureBox();
            lblUser = new Label();
            lblParola = new Label();
            txtNume = new TextBox();
            txtParola = new TextBox();
            progressLogin = new ProgressBar();
            btnLogin = new Button();
            btnIesire = new Button();
            timerLogin = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.Captură_de_ecran_2026_06_06_000645;
            pictureBox1.Location = new Point(334, 29);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(279, 190);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(171, 275);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(112, 20);
            lblUser.TabIndex = 2;
            lblUser.Text = "Nume utilizator";
            // 
            // lblParola
            // 
            lblParola.AutoSize = true;
            lblParola.Location = new Point(171, 352);
            lblParola.Name = "lblParola";
            lblParola.Size = new Size(50, 20);
            lblParola.TabIndex = 3;
            lblParola.Text = "Parolă";
            // 
            // txtNume
            // 
            txtNume.Location = new Point(171, 307);
            txtNume.Name = "txtNume";
            txtNume.Size = new Size(580, 27);
            txtNume.TabIndex = 4;
            txtNume.TextChanged += txtNume_TextChanged;
            // 
            // txtParola
            // 
            txtParola.Location = new Point(171, 388);
            txtParola.Name = "txtParola";
            txtParola.Size = new Size(580, 27);
            txtParola.TabIndex = 5;
            txtParola.UseSystemPasswordChar = true;
            // 
            // progressLogin
            // 
            progressLogin.Location = new Point(171, 453);
            progressLogin.Name = "progressLogin";
            progressLogin.Size = new Size(580, 23);
            progressLogin.TabIndex = 6;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(171, 507);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(277, 29);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "Autentificare";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnIesire
            // 
            btnIesire.Location = new Point(472, 507);
            btnIesire.Name = "btnIesire";
            btnIesire.Size = new Size(279, 29);
            btnIesire.TabIndex = 8;
            btnIesire.Text = "Ieșire";
            btnIesire.UseVisualStyleBackColor = true;
            btnIesire.Click += btnIesire_Click;
            // 
            // timerLogin
            // 
            timerLogin.Interval = 50;
            timerLogin.Tick += timerLogin_Tick;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(982, 603);
            Controls.Add(btnIesire);
            Controls.Add(btnLogin);
            Controls.Add(progressLogin);
            Controls.Add(txtParola);
            Controls.Add(txtNume);
            Controls.Add(lblParola);
            Controls.Add(lblUser);
            Controls.Add(pictureBox1);
            DoubleBuffered = true;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblUser;
        private Label lblParola;
        private TextBox txtNume;
        private TextBox txtParola;
        private ProgressBar progressLogin;
        private Button btnLogin;
        private Button btnIesire;
        private System.Windows.Forms.Timer timerLogin;
    }
}
