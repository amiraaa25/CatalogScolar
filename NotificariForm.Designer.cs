namespace CatalogScolar
{
    partial class NotificariForm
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
            dgvNotificari = new DataGridView();
            btnGenereaza = new Button();
            btnInchide = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvNotificari).BeginInit();
            SuspendLayout();
            // 
            // dgvNotificari
            // 
            dgvNotificari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNotificari.Location = new Point(25, 23);
            dgvNotificari.Name = "dgvNotificari";
            dgvNotificari.RowHeadersWidth = 51;
            dgvNotificari.Size = new Size(255, 179);
            dgvNotificari.TabIndex = 0;
            // 
            // btnGenereaza
            // 
            btnGenereaza.Location = new Point(25, 222);
            btnGenereaza.Name = "btnGenereaza";
            btnGenereaza.Size = new Size(190, 29);
            btnGenereaza.TabIndex = 1;
            btnGenereaza.Text = "Genereaza notificari";
            btnGenereaza.UseVisualStyleBackColor = true;
            btnGenereaza.Click += btnGenereaza_Click;
            // 
            // btnInchide
            // 
            btnInchide.Location = new Point(25, 270);
            btnInchide.Name = "btnInchide";
            btnInchide.Size = new Size(166, 29);
            btnInchide.TabIndex = 2;
            btnInchide.Text = "Inchide";
            btnInchide.UseVisualStyleBackColor = true;
            btnInchide.Click += btnInchide_Click;
            // 
            // NotificariForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 326);
            Controls.Add(btnInchide);
            Controls.Add(btnGenereaza);
            Controls.Add(dgvNotificari);
            Name = "NotificariForm";
            Text = "NotificariForm";
            ((System.ComponentModel.ISupportInitialize)dgvNotificari).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvNotificari;
        private Button btnGenereaza;
        private Button btnInchide;
    }
}