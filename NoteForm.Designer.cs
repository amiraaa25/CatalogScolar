namespace CatalogScolar
{
    partial class NoteForm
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
            grpDateNota = new GroupBox();
            dtpDataNota = new DateTimePicker();
            nudNota = new NumericUpDown();
            cmbMaterie = new ComboBox();
            label4 = new Label();
            cmbElev = new ComboBox();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            grpListaNote = new GroupBox();
            dgvNote = new DataGridView();
            grpOperatiuni = new GroupBox();
            btnActualizeaza = new Button();
            btnStergeNota = new Button();
            btnModificaNota = new Button();
            btnAdaugaNota = new Button();
            grpStatistici = new GroupBox();
            lblMedia = new Label();
            lblNumarNote = new Label();
            label6 = new Label();
            label5 = new Label();
            btnInchide = new Button();
            grpDateNota.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudNota).BeginInit();
            grpListaNote.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNote).BeginInit();
            grpOperatiuni.SuspendLayout();
            grpStatistici.SuspendLayout();
            SuspendLayout();
            // 
            // grpDateNota
            // 
            grpDateNota.Controls.Add(dtpDataNota);
            grpDateNota.Controls.Add(nudNota);
            grpDateNota.Controls.Add(cmbMaterie);
            grpDateNota.Controls.Add(label4);
            grpDateNota.Controls.Add(cmbElev);
            grpDateNota.Controls.Add(label1);
            grpDateNota.Controls.Add(label3);
            grpDateNota.Controls.Add(label2);
            grpDateNota.Location = new Point(12, 12);
            grpDateNota.Name = "grpDateNota";
            grpDateNota.Size = new Size(320, 246);
            grpDateNota.TabIndex = 0;
            grpDateNota.TabStop = false;
            grpDateNota.Text = "Date notă";
            // 
            // dtpDataNota
            // 
            dtpDataNota.Format = DateTimePickerFormat.Short;
            dtpDataNota.Location = new Point(99, 134);
            dtpDataNota.Name = "dtpDataNota";
            dtpDataNota.Size = new Size(151, 27);
            dtpDataNota.TabIndex = 1;
            // 
            // nudNota
            // 
            nudNota.Location = new Point(100, 101);
            nudNota.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudNota.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudNota.Name = "nudNota";
            nudNota.Size = new Size(93, 27);
            nudNota.TabIndex = 1;
            nudNota.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbMaterie
            // 
            cmbMaterie.FormattingEnabled = true;
            cmbMaterie.Location = new Point(100, 67);
            cmbMaterie.Name = "cmbMaterie";
            cmbMaterie.Size = new Size(201, 28);
            cmbMaterie.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 130);
            label4.Name = "label4";
            label4.Size = new Size(41, 20);
            label4.TabIndex = 3;
            label4.Text = "Data";
            // 
            // cmbElev
            // 
            cmbElev.FormattingEnabled = true;
            cmbElev.Location = new Point(100, 33);
            cmbElev.Name = "cmbElev";
            cmbElev.Size = new Size(201, 28);
            cmbElev.TabIndex = 1;
            cmbElev.SelectedIndexChanged += cmbElev_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 36);
            label1.Name = "label1";
            label1.Size = new Size(36, 20);
            label1.TabIndex = 0;
            label1.Text = "Elev";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 97);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 2;
            label3.Text = "Nota";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 67);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Materie";
            // 
            // grpListaNote
            // 
            grpListaNote.Controls.Add(dgvNote);
            grpListaNote.Location = new Point(370, 12);
            grpListaNote.Name = "grpListaNote";
            grpListaNote.Size = new Size(554, 246);
            grpListaNote.TabIndex = 1;
            grpListaNote.TabStop = false;
            grpListaNote.Text = "Lista note";
            // 
            // dgvNote
            // 
            dgvNote.AllowUserToAddRows = false;
            dgvNote.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNote.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNote.Location = new Point(17, 33);
            dgvNote.Name = "dgvNote";
            dgvNote.ReadOnly = true;
            dgvNote.RowHeadersWidth = 51;
            dgvNote.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNote.Size = new Size(520, 195);
            dgvNote.TabIndex = 0;
            dgvNote.CellClick += dgvNote_CellClick;
            dgvNote.CellContentClick += dgvNote_CellContentClick;
            // 
            // grpOperatiuni
            // 
            grpOperatiuni.Controls.Add(btnActualizeaza);
            grpOperatiuni.Controls.Add(btnStergeNota);
            grpOperatiuni.Controls.Add(btnModificaNota);
            grpOperatiuni.Controls.Add(btnAdaugaNota);
            grpOperatiuni.Location = new Point(22, 264);
            grpOperatiuni.Name = "grpOperatiuni";
            grpOperatiuni.Size = new Size(902, 103);
            grpOperatiuni.TabIndex = 2;
            grpOperatiuni.TabStop = false;
            grpOperatiuni.Text = "Operatiuni";
            // 
            // btnActualizeaza
            // 
            btnActualizeaza.Location = new Point(670, 42);
            btnActualizeaza.Name = "btnActualizeaza";
            btnActualizeaza.Size = new Size(197, 29);
            btnActualizeaza.TabIndex = 3;
            btnActualizeaza.Text = "Actualizează";
            btnActualizeaza.UseVisualStyleBackColor = true;
            btnActualizeaza.Click += btnActualizeaza_Click;
            // 
            // btnStergeNota
            // 
            btnStergeNota.Location = new Point(449, 42);
            btnStergeNota.Name = "btnStergeNota";
            btnStergeNota.Size = new Size(197, 29);
            btnStergeNota.TabIndex = 2;
            btnStergeNota.Text = "Șterge nota";
            btnStergeNota.UseVisualStyleBackColor = true;
            btnStergeNota.Click += btnStergeNota_Click;
            // 
            // btnModificaNota
            // 
            btnModificaNota.Location = new Point(231, 42);
            btnModificaNota.Name = "btnModificaNota";
            btnModificaNota.Size = new Size(197, 29);
            btnModificaNota.TabIndex = 1;
            btnModificaNota.Text = "Modifică nota";
            btnModificaNota.UseVisualStyleBackColor = true;
            btnModificaNota.Click += btnModificaNota_Click;
            // 
            // btnAdaugaNota
            // 
            btnAdaugaNota.Location = new Point(14, 42);
            btnAdaugaNota.Name = "btnAdaugaNota";
            btnAdaugaNota.Size = new Size(197, 29);
            btnAdaugaNota.TabIndex = 0;
            btnAdaugaNota.Text = "Adauga notă";
            btnAdaugaNota.UseVisualStyleBackColor = true;
            btnAdaugaNota.Click += btnAdaugaNota_Click;
            // 
            // grpStatistici
            // 
            grpStatistici.Controls.Add(lblMedia);
            grpStatistici.Controls.Add(lblNumarNote);
            grpStatistici.Controls.Add(label6);
            grpStatistici.Controls.Add(label5);
            grpStatistici.Location = new Point(22, 373);
            grpStatistici.Name = "grpStatistici";
            grpStatistici.Size = new Size(611, 92);
            grpStatistici.TabIndex = 3;
            grpStatistici.TabStop = false;
            grpStatistici.Text = "Statistici elev";
            // 
            // lblMedia
            // 
            lblMedia.AutoSize = true;
            lblMedia.Location = new Point(231, 37);
            lblMedia.Name = "lblMedia";
            lblMedia.Size = new Size(17, 20);
            lblMedia.TabIndex = 7;
            lblMedia.Text = "0";
            // 
            // lblNumarNote
            // 
            lblNumarNote.AutoSize = true;
            lblNumarNote.Location = new Point(118, 37);
            lblNumarNote.Name = "lblNumarNote";
            lblNumarNote.Size = new Size(17, 20);
            lblNumarNote.TabIndex = 6;
            lblNumarNote.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(160, 37);
            label6.Name = "label6";
            label6.Size = new Size(51, 20);
            label6.TabIndex = 5;
            label6.Text = "Media";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 37);
            label5.Name = "label5";
            label5.Size = new Size(88, 20);
            label5.TabIndex = 4;
            label5.Text = "Număr note";
            // 
            // btnInchide
            // 
            btnInchide.Location = new Point(683, 395);
            btnInchide.Name = "btnInchide";
            btnInchide.Size = new Size(161, 50);
            btnInchide.TabIndex = 6;
            btnInchide.Text = "Închide";
            btnInchide.UseVisualStyleBackColor = true;
            btnInchide.Click += btnInchide_Click;
            // 
            // NoteForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 503);
            Controls.Add(btnInchide);
            Controls.Add(grpStatistici);
            Controls.Add(grpOperatiuni);
            Controls.Add(grpListaNote);
            Controls.Add(grpDateNota);
            Name = "NoteForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestionare Note";
            Load += NoteForm_Load;
            grpDateNota.ResumeLayout(false);
            grpDateNota.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudNota).EndInit();
            grpListaNote.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNote).EndInit();
            grpOperatiuni.ResumeLayout(false);
            grpStatistici.ResumeLayout(false);
            grpStatistici.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDateNota;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DateTimePicker dtpDataNota;
        private NumericUpDown nudNota;
        private ComboBox cmbMaterie;
        private ComboBox cmbElev;
        private GroupBox grpListaNote;
        private DataGridView dgvNote;
        private GroupBox grpOperatiuni;
        private Button btnActualizeaza;
        private Button btnStergeNota;
        private Button btnModificaNota;
        private Button btnAdaugaNota;
        private GroupBox grpStatistici;
        private Label label6;
        private Label label5;
        private Button btnInchide;
        private Label lblMedia;
        private Label lblNumarNote;
    }
}