namespace CatalogScolar
{
    partial class ProfesoriForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNume = new TextBox();
            txtPrenume = new TextBox();
            txtSpecializare = new TextBox();
            btnAdaugaProfesor = new Button();
            btnModificaProfesor = new Button();
            btnStergeProfesor = new Button();
            btnCauta = new Button();
            btnInchide = new Button();
            dgvProfesori = new DataGridView();
            txtCauta = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvProfesori).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 31);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Nume";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 67);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 1;
            label2.Text = "Prenume";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 99);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 2;
            label3.Text = "Specializare";
            // 
            // txtNume
            // 
            txtNume.Location = new Point(144, 28);
            txtNume.Name = "txtNume";
            txtNume.Size = new Size(154, 27);
            txtNume.TabIndex = 3;
            // 
            // txtPrenume
            // 
            txtPrenume.Location = new Point(144, 61);
            txtPrenume.Name = "txtPrenume";
            txtPrenume.Size = new Size(154, 27);
            txtPrenume.TabIndex = 4;
            // 
            // txtSpecializare
            // 
            txtSpecializare.Location = new Point(144, 99);
            txtSpecializare.Name = "txtSpecializare";
            txtSpecializare.Size = new Size(154, 27);
            txtSpecializare.TabIndex = 5;
            // 
            // btnAdaugaProfesor
            // 
            btnAdaugaProfesor.Location = new Point(46, 177);
            btnAdaugaProfesor.Name = "btnAdaugaProfesor";
            btnAdaugaProfesor.Size = new Size(111, 29);
            btnAdaugaProfesor.TabIndex = 6;
            btnAdaugaProfesor.Text = "Adauga";
            btnAdaugaProfesor.UseVisualStyleBackColor = true;
            btnAdaugaProfesor.Click += btnAdaugaProfesor_Click;
            // 
            // btnModificaProfesor
            // 
            btnModificaProfesor.Location = new Point(187, 177);
            btnModificaProfesor.Name = "btnModificaProfesor";
            btnModificaProfesor.Size = new Size(111, 29);
            btnModificaProfesor.TabIndex = 7;
            btnModificaProfesor.Text = "Modifica";
            btnModificaProfesor.UseVisualStyleBackColor = true;
            btnModificaProfesor.Click += btnModificaProfesor_Click;
            // 
            // btnStergeProfesor
            // 
            btnStergeProfesor.Location = new Point(46, 229);
            btnStergeProfesor.Name = "btnStergeProfesor";
            btnStergeProfesor.Size = new Size(111, 29);
            btnStergeProfesor.TabIndex = 8;
            btnStergeProfesor.Text = "Sterge";
            btnStergeProfesor.UseVisualStyleBackColor = true;
            btnStergeProfesor.Click += btnStergeProfesor_Click;
            // 
            // btnCauta
            // 
            btnCauta.Location = new Point(46, 279);
            btnCauta.Name = "btnCauta";
            btnCauta.Size = new Size(111, 29);
            btnCauta.TabIndex = 9;
            btnCauta.Text = "Cauta";
            btnCauta.UseVisualStyleBackColor = true;
            btnCauta.Click += btnCauta_Click;
            // 
            // btnInchide
            // 
            btnInchide.Location = new Point(187, 229);
            btnInchide.Name = "btnInchide";
            btnInchide.Size = new Size(111, 29);
            btnInchide.TabIndex = 10;
            btnInchide.Text = "Inchide";
            btnInchide.UseVisualStyleBackColor = true;
            btnInchide.Click += btnInchide_Click;
            // 
            // dgvProfesori
            // 
            dgvProfesori.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProfesori.Location = new Point(362, 28);
            dgvProfesori.Name = "dgvProfesori";
            dgvProfesori.RowHeadersWidth = 51;
            dgvProfesori.Size = new Size(399, 334);
            dgvProfesori.TabIndex = 11;
            dgvProfesori.CellClick += dgvProfesori_CellClick;
            // 
            // txtCauta
            // 
            txtCauta.Location = new Point(187, 281);
            txtCauta.Name = "txtCauta";
            txtCauta.Size = new Size(154, 27);
            txtCauta.TabIndex = 12;
            // 
            // ProfesoriForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 405);
            Controls.Add(txtCauta);
            Controls.Add(dgvProfesori);
            Controls.Add(btnInchide);
            Controls.Add(btnCauta);
            Controls.Add(btnStergeProfesor);
            Controls.Add(btnModificaProfesor);
            Controls.Add(btnAdaugaProfesor);
            Controls.Add(txtSpecializare);
            Controls.Add(txtPrenume);
            Controls.Add(txtNume);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ProfesoriForm";
            Text = "ProfesoriForm";
            Load += ProfesoriForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProfesori).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNume;
        private TextBox txtPrenume;
        private TextBox txtSpecializare;
        private Button btnAdaugaProfesor;
        private Button btnModificaProfesor;
        private Button btnStergeProfesor;
        private Button btnCauta;
        private Button btnInchide;
        private DataGridView dgvProfesori;
        private TextBox txtCauta;
    }
}