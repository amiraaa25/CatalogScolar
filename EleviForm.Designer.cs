namespace CatalogScolar
{
    partial class EleviForm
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
            grpDateElev = new GroupBox();
            cmbClasa = new ComboBox();
            txtTelefon = new TextBox();
            lblNume = new Label();
            lblTelefon = new Label();
            txtCNP = new TextBox();
            lblPrenume = new Label();
            txtPrenume = new TextBox();
            lblClasa = new Label();
            txtNume = new TextBox();
            lblCNP = new Label();
            grpListaElevi = new GroupBox();
            dvgElevi = new DataGridView();
            grpOperatiuni = new GroupBox();
            btnActualizeaza = new Button();
            btnAdaugaElev = new Button();
            btnModificaElev = new Button();
            btnStergeElev = new Button();
            grpCautare = new GroupBox();
            btnCauta = new Button();
            txtCauta = new TextBox();
            lblNP = new Label();
            btnInchide = new Button();
            grpDateElev.SuspendLayout();
            grpListaElevi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgElevi).BeginInit();
            grpOperatiuni.SuspendLayout();
            grpCautare.SuspendLayout();
            SuspendLayout();
            // 
            // grpDateElev
            // 
            grpDateElev.Controls.Add(cmbClasa);
            grpDateElev.Controls.Add(txtTelefon);
            grpDateElev.Controls.Add(lblNume);
            grpDateElev.Controls.Add(lblTelefon);
            grpDateElev.Controls.Add(txtCNP);
            grpDateElev.Controls.Add(lblPrenume);
            grpDateElev.Controls.Add(txtPrenume);
            grpDateElev.Controls.Add(lblClasa);
            grpDateElev.Controls.Add(txtNume);
            grpDateElev.Controls.Add(lblCNP);
            grpDateElev.Location = new Point(12, 38);
            grpDateElev.Name = "grpDateElev";
            grpDateElev.Size = new Size(354, 261);
            grpDateElev.TabIndex = 0;
            grpDateElev.TabStop = false;
            grpDateElev.Text = "Date elev";
            // 
            // cmbClasa
            // 
            cmbClasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClasa.FormattingEnabled = true;
            cmbClasa.Location = new Point(132, 135);
            cmbClasa.Name = "cmbClasa";
            cmbClasa.Size = new Size(151, 28);
            cmbClasa.TabIndex = 1;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(132, 174);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(151, 27);
            txtTelefon.TabIndex = 4;
            // 
            // lblNume
            // 
            lblNume.AutoSize = true;
            lblNume.Location = new Point(19, 42);
            lblNume.Name = "lblNume";
            lblNume.Size = new Size(49, 20);
            lblNume.TabIndex = 1;
            lblNume.Text = "Nume";
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(19, 177);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(107, 20);
            lblTelefon.TabIndex = 5;
            lblTelefon.Text = "Telefon Părinte";
            // 
            // txtCNP
            // 
            txtCNP.Location = new Point(132, 103);
            txtCNP.Name = "txtCNP";
            txtCNP.Size = new Size(151, 27);
            txtCNP.TabIndex = 3;
            // 
            // lblPrenume
            // 
            lblPrenume.AutoSize = true;
            lblPrenume.Location = new Point(19, 75);
            lblPrenume.Name = "lblPrenume";
            lblPrenume.Size = new Size(67, 20);
            lblPrenume.TabIndex = 2;
            lblPrenume.Text = "Prenume";
            // 
            // txtPrenume
            // 
            txtPrenume.Location = new Point(132, 68);
            txtPrenume.Name = "txtPrenume";
            txtPrenume.Size = new Size(151, 27);
            txtPrenume.TabIndex = 2;
            // 
            // lblClasa
            // 
            lblClasa.AutoSize = true;
            lblClasa.Location = new Point(19, 143);
            lblClasa.Name = "lblClasa";
            lblClasa.Size = new Size(44, 20);
            lblClasa.TabIndex = 4;
            lblClasa.Text = "Clasă";
            // 
            // txtNume
            // 
            txtNume.Location = new Point(132, 35);
            txtNume.Name = "txtNume";
            txtNume.Size = new Size(151, 27);
            txtNume.TabIndex = 1;
            // 
            // lblCNP
            // 
            lblCNP.AutoSize = true;
            lblCNP.Location = new Point(19, 110);
            lblCNP.Name = "lblCNP";
            lblCNP.Size = new Size(37, 20);
            lblCNP.TabIndex = 3;
            lblCNP.Text = "CNP";
            // 
            // grpListaElevi
            // 
            grpListaElevi.Controls.Add(dvgElevi);
            grpListaElevi.Location = new Point(391, 38);
            grpListaElevi.Name = "grpListaElevi";
            grpListaElevi.Size = new Size(588, 261);
            grpListaElevi.TabIndex = 1;
            grpListaElevi.TabStop = false;
            grpListaElevi.Text = "Listă elevi";
            // 
            // dvgElevi
            // 
            dvgElevi.AllowUserToAddRows = false;
            dvgElevi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgElevi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgElevi.Location = new Point(19, 37);
            dvgElevi.Name = "dvgElevi";
            dvgElevi.ReadOnly = true;
            dvgElevi.RowHeadersWidth = 51;
            dvgElevi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgElevi.Size = new Size(549, 193);
            dvgElevi.TabIndex = 0;
            dvgElevi.CellClick += dvgElevi_CellClick;
            // 
            // grpOperatiuni
            // 
            grpOperatiuni.Controls.Add(btnActualizeaza);
            grpOperatiuni.Controls.Add(btnAdaugaElev);
            grpOperatiuni.Controls.Add(btnModificaElev);
            grpOperatiuni.Controls.Add(btnStergeElev);
            grpOperatiuni.Location = new Point(12, 329);
            grpOperatiuni.Name = "grpOperatiuni";
            grpOperatiuni.Size = new Size(958, 125);
            grpOperatiuni.TabIndex = 2;
            grpOperatiuni.TabStop = false;
            grpOperatiuni.Text = "Operatiuni";
            // 
            // btnActualizeaza
            // 
            btnActualizeaza.Location = new Point(709, 53);
            btnActualizeaza.Name = "btnActualizeaza";
            btnActualizeaza.Size = new Size(208, 32);
            btnActualizeaza.TabIndex = 6;
            btnActualizeaza.Text = "Actualizează";
            btnActualizeaza.UseVisualStyleBackColor = true;
            btnActualizeaza.Click += btnActualizeaza_Click;
            // 
            // btnAdaugaElev
            // 
            btnAdaugaElev.Location = new Point(26, 53);
            btnAdaugaElev.Name = "btnAdaugaElev";
            btnAdaugaElev.Size = new Size(208, 32);
            btnAdaugaElev.TabIndex = 3;
            btnAdaugaElev.Text = "Adaugă elev";
            btnAdaugaElev.UseVisualStyleBackColor = true;
            btnAdaugaElev.Click += btnAdaugaElev_Click;
            // 
            // btnModificaElev
            // 
            btnModificaElev.Location = new Point(249, 53);
            btnModificaElev.Name = "btnModificaElev";
            btnModificaElev.Size = new Size(208, 32);
            btnModificaElev.TabIndex = 4;
            btnModificaElev.Text = "Modifică elev";
            btnModificaElev.UseVisualStyleBackColor = true;
            btnModificaElev.Click += btnModificaElev_Click;
            // 
            // btnStergeElev
            // 
            btnStergeElev.Location = new Point(478, 53);
            btnStergeElev.Name = "btnStergeElev";
            btnStergeElev.Size = new Size(208, 32);
            btnStergeElev.TabIndex = 5;
            btnStergeElev.Text = "Șterge elev";
            btnStergeElev.UseVisualStyleBackColor = true;
            btnStergeElev.Click += btnStergeElev_Click;
            // 
            // grpCautare
            // 
            grpCautare.Controls.Add(btnCauta);
            grpCautare.Controls.Add(txtCauta);
            grpCautare.Controls.Add(lblNP);
            grpCautare.Location = new Point(12, 487);
            grpCautare.Name = "grpCautare";
            grpCautare.Size = new Size(625, 120);
            grpCautare.TabIndex = 3;
            grpCautare.TabStop = false;
            grpCautare.Text = "Căutare elev";
            // 
            // btnCauta
            // 
            btnCauta.Location = new Point(398, 53);
            btnCauta.Name = "btnCauta";
            btnCauta.Size = new Size(208, 29);
            btnCauta.TabIndex = 4;
            btnCauta.Text = "Caută";
            btnCauta.UseVisualStyleBackColor = true;
            btnCauta.Click += btnCauta_Click;
            // 
            // txtCauta
            // 
            txtCauta.Location = new Point(142, 55);
            txtCauta.Name = "txtCauta";
            txtCauta.Size = new Size(231, 27);
            txtCauta.TabIndex = 1;
            // 
            // lblNP
            // 
            lblNP.AutoSize = true;
            lblNP.Location = new Point(12, 58);
            lblNP.Name = "lblNP";
            lblNP.Size = new Size(114, 20);
            lblNP.TabIndex = 0;
            lblNP.Text = "Nume/prenume";
            // 
            // btnInchide
            // 
            btnInchide.Location = new Point(699, 516);
            btnInchide.Name = "btnInchide";
            btnInchide.Size = new Size(181, 69);
            btnInchide.TabIndex = 4;
            btnInchide.Text = "Închide";
            btnInchide.UseVisualStyleBackColor = true;
            btnInchide.Click += btnInchide_Click;
            // 
            // EleviForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 647);
            Controls.Add(btnInchide);
            Controls.Add(grpCautare);
            Controls.Add(grpOperatiuni);
            Controls.Add(grpListaElevi);
            Controls.Add(grpDateElev);
            Name = "EleviForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestionare Elevi";
            Load += EleviForm_Load;
            Click += EleviForm_Load;
            MouseDoubleClick += EleviForm_MouseDoubleClick;
            grpDateElev.ResumeLayout(false);
            grpDateElev.PerformLayout();
            grpListaElevi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dvgElevi).EndInit();
            grpOperatiuni.ResumeLayout(false);
            grpCautare.ResumeLayout(false);
            grpCautare.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDateElev;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox txtTelefon;
        private Label lblNume;
        private Label lblTelefon;
        private TextBox txtCNP;
        private Label lblPrenume;
        private TextBox txtPrenume;
        private Label lblClasa;
        private TextBox txtNume;
        private Label lblCNP;
        private ComboBox cmbClasa;
        private GroupBox grpListaElevi;
        private DataGridView dvgElevi;
        private GroupBox grpOperatiuni;
        private Button btnAdaugaElev;
        private Button btnActualizeaza;
        private Button btnStergeElev;
        private Button btnModificaElev;
        private GroupBox grpCautare;
        private Button btnCauta;
        private TextBox txtCauta;
        private Label lblNP;
        private Button btnInchide;
    }
}