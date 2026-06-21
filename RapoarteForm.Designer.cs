namespace CatalogScolar
{
    partial class RapoarteForm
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
            dgvRapoarte = new DataGridView();
            btnRapoarteMedii = new Button();
            btnRapoarteAbsente = new Button();
            btnInchide = new Button();
            lblTotalElevi = new Label();
            lblTotalProfesori = new Label();
            lblTotalNote = new Label();
            lblTotalAbsente = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRapoarte).BeginInit();
            SuspendLayout();
            // 
            // dgvRapoarte
            // 
            dgvRapoarte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRapoarte.Location = new Point(24, 24);
            dgvRapoarte.Name = "dgvRapoarte";
            dgvRapoarte.RowHeadersWidth = 51;
            dgvRapoarte.Size = new Size(462, 266);
            dgvRapoarte.TabIndex = 0;
            // 
            // btnRapoarteMedii
            // 
            btnRapoarteMedii.Location = new Point(249, 354);
            btnRapoarteMedii.Name = "btnRapoarteMedii";
            btnRapoarteMedii.Size = new Size(172, 29);
            btnRapoarteMedii.TabIndex = 1;
            btnRapoarteMedii.Text = "Rapoarte Medii";
            btnRapoarteMedii.UseVisualStyleBackColor = true;
            btnRapoarteMedii.Click += btnRapoarteMedii_Click;
            // 
            // btnRapoarteAbsente
            // 
            btnRapoarteAbsente.Location = new Point(24, 354);
            btnRapoarteAbsente.Name = "btnRapoarteAbsente";
            btnRapoarteAbsente.Size = new Size(172, 29);
            btnRapoarteAbsente.TabIndex = 2;
            btnRapoarteAbsente.Text = "Rapoarte Absente";
            btnRapoarteAbsente.UseVisualStyleBackColor = true;
            btnRapoarteAbsente.Click += btnRapoarteAbsente_Click;
            // 
            // btnInchide
            // 
            btnInchide.Location = new Point(492, 354);
            btnInchide.Name = "btnInchide";
            btnInchide.Size = new Size(172, 29);
            btnInchide.TabIndex = 3;
            btnInchide.Text = "Inchide";
            btnInchide.UseVisualStyleBackColor = true;
            btnInchide.Click += btnInchide_Click;
            // 
            // lblTotalElevi
            // 
            lblTotalElevi.AutoSize = true;
            lblTotalElevi.Location = new Point(584, 110);
            lblTotalElevi.Name = "lblTotalElevi";
            lblTotalElevi.Size = new Size(92, 20);
            lblTotalElevi.TabIndex = 4;
            lblTotalElevi.Text = "Total elevi: 0";
            // 
            // lblTotalProfesori
            // 
            lblTotalProfesori.AutoSize = true;
            lblTotalProfesori.Location = new Point(556, 142);
            lblTotalProfesori.Name = "lblTotalProfesori";
            lblTotalProfesori.Size = new Size(121, 20);
            lblTotalProfesori.TabIndex = 5;
            lblTotalProfesori.Text = "Total profesori: 0";
            // 
            // lblTotalNote
            // 
            lblTotalNote.AutoSize = true;
            lblTotalNote.Location = new Point(585, 176);
            lblTotalNote.Name = "lblTotalNote";
            lblTotalNote.Size = new Size(91, 20);
            lblTotalNote.TabIndex = 6;
            lblTotalNote.Text = "Total note: 0";
            // 
            // lblTotalAbsente
            // 
            lblTotalAbsente.AutoSize = true;
            lblTotalAbsente.Location = new Point(566, 211);
            lblTotalAbsente.Name = "lblTotalAbsente";
            lblTotalAbsente.Size = new Size(113, 20);
            lblTotalAbsente.TabIndex = 7;
            lblTotalAbsente.Text = "Total absente: 0";
            // 
            // RapoarteForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(691, 450);
            Controls.Add(lblTotalAbsente);
            Controls.Add(lblTotalNote);
            Controls.Add(lblTotalProfesori);
            Controls.Add(lblTotalElevi);
            Controls.Add(btnInchide);
            Controls.Add(btnRapoarteAbsente);
            Controls.Add(btnRapoarteMedii);
            Controls.Add(dgvRapoarte);
            Name = "RapoarteForm";
            Text = "RapoarteForm";
            Load += RapoarteForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRapoarte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvRapoarte;
        private Button btnRapoarteMedii;
        private Button btnRapoarteAbsente;
        private Button btnInchide;
        private Label lblTotalElevi;
        private Label lblTotalProfesori;
        private Label lblTotalNote;
        private Label lblTotalAbsente;
    }
}