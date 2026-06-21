namespace CatalogScolar
{
    partial class AbsenteForm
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
            cmbElev = new ComboBox();
            cmbMaterie = new ComboBox();
            dtpDataAbsenta = new DateTimePicker();
            chkMotivata = new CheckBox();
            grpDateAbsenta = new GroupBox();
            grpIstoric = new GroupBox();
            dgvAbsente = new DataGridView();
            grpOperatiuni = new GroupBox();
            btnAdaugaAbsenta = new Button();
            btnMotiveaza = new Button();
            btnStergeAbsenta = new Button();
            btnActualizeaza = new Button();
            grpStatistici = new GroupBox();
            lblNemotivate = new Label();
            label6 = new Label();
            label5 = new Label();
            lblTotalAbsente = new Label();
            label4 = new Label();
            lblMotivate = new Label();
            btnInchide = new Button();
            grpDateAbsenta.SuspendLayout();
            grpIstoric.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAbsente).BeginInit();
            grpOperatiuni.SuspendLayout();
            grpStatistici.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 28);
            label1.Name = "label1";
            label1.Size = new Size(36, 20);
            label1.TabIndex = 0;
            label1.Text = "Elev";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 59);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Materie";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 93);
            label3.Name = "label3";
            label3.Size = new Size(41, 20);
            label3.TabIndex = 2;
            label3.Text = "Data";
            // 
            // cmbElev
            // 
            cmbElev.FormattingEnabled = true;
            cmbElev.Location = new Point(84, 26);
            cmbElev.Name = "cmbElev";
            cmbElev.Size = new Size(212, 28);
            cmbElev.TabIndex = 4;
            cmbElev.SelectedIndexChanged += cmbElev_SelectedIndexChanged;
            // 
            // cmbMaterie
            // 
            cmbMaterie.FormattingEnabled = true;
            cmbMaterie.Location = new Point(84, 60);
            cmbMaterie.Name = "cmbMaterie";
            cmbMaterie.Size = new Size(212, 28);
            cmbMaterie.TabIndex = 5;
            // 
            // dtpDataAbsenta
            // 
            dtpDataAbsenta.Format = DateTimePickerFormat.Short;
            dtpDataAbsenta.Location = new Point(84, 94);
            dtpDataAbsenta.Name = "dtpDataAbsenta";
            dtpDataAbsenta.Size = new Size(151, 27);
            dtpDataAbsenta.TabIndex = 6;
            // 
            // chkMotivata
            // 
            chkMotivata.AutoSize = true;
            chkMotivata.Location = new Point(6, 136);
            chkMotivata.Name = "chkMotivata";
            chkMotivata.Size = new Size(90, 24);
            chkMotivata.TabIndex = 7;
            chkMotivata.Text = "Motivata";
            chkMotivata.UseVisualStyleBackColor = true;
            // 
            // grpDateAbsenta
            // 
            grpDateAbsenta.Controls.Add(label1);
            grpDateAbsenta.Controls.Add(chkMotivata);
            grpDateAbsenta.Controls.Add(label2);
            grpDateAbsenta.Controls.Add(dtpDataAbsenta);
            grpDateAbsenta.Controls.Add(label3);
            grpDateAbsenta.Controls.Add(cmbMaterie);
            grpDateAbsenta.Controls.Add(cmbElev);
            grpDateAbsenta.Location = new Point(12, 12);
            grpDateAbsenta.Name = "grpDateAbsenta";
            grpDateAbsenta.Size = new Size(310, 179);
            grpDateAbsenta.TabIndex = 8;
            grpDateAbsenta.TabStop = false;
            grpDateAbsenta.Text = "Date absenta";
            // 
            // grpIstoric
            // 
            grpIstoric.Controls.Add(dgvAbsente);
            grpIstoric.Location = new Point(341, 12);
            grpIstoric.Name = "grpIstoric";
            grpIstoric.Size = new Size(456, 179);
            grpIstoric.TabIndex = 9;
            grpIstoric.TabStop = false;
            grpIstoric.Text = "Istoric absente elev";
            // 
            // dgvAbsente
            // 
            dgvAbsente.AllowUserToAddRows = false;
            dgvAbsente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAbsente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAbsente.Location = new Point(15, 39);
            dgvAbsente.Name = "dgvAbsente";
            dgvAbsente.ReadOnly = true;
            dgvAbsente.RowHeadersWidth = 51;
            dgvAbsente.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAbsente.Size = new Size(425, 121);
            dgvAbsente.TabIndex = 0;
            dgvAbsente.CellClick += dgvAbsente_CellClick;
            // 
            // grpOperatiuni
            // 
            grpOperatiuni.Controls.Add(btnAdaugaAbsenta);
            grpOperatiuni.Controls.Add(btnMotiveaza);
            grpOperatiuni.Controls.Add(btnStergeAbsenta);
            grpOperatiuni.Controls.Add(btnActualizeaza);
            grpOperatiuni.Location = new Point(18, 212);
            grpOperatiuni.Name = "grpOperatiuni";
            grpOperatiuni.Size = new Size(779, 125);
            grpOperatiuni.TabIndex = 10;
            grpOperatiuni.TabStop = false;
            grpOperatiuni.Text = "Operatiuni";
            // 
            // btnAdaugaAbsenta
            // 
            btnAdaugaAbsenta.Location = new Point(21, 49);
            btnAdaugaAbsenta.Name = "btnAdaugaAbsenta";
            btnAdaugaAbsenta.Size = new Size(176, 29);
            btnAdaugaAbsenta.TabIndex = 11;
            btnAdaugaAbsenta.Text = "Adauga absenta";
            btnAdaugaAbsenta.UseVisualStyleBackColor = true;
            btnAdaugaAbsenta.Click += btnAdaugaAbsenta_Click;
            // 
            // btnMotiveaza
            // 
            btnMotiveaza.Location = new Point(208, 49);
            btnMotiveaza.Name = "btnMotiveaza";
            btnMotiveaza.Size = new Size(176, 29);
            btnMotiveaza.TabIndex = 12;
            btnMotiveaza.Text = "Motiveaza";
            btnMotiveaza.UseVisualStyleBackColor = true;
            btnMotiveaza.Click += btnMotiveaza_Click;
            // 
            // btnStergeAbsenta
            // 
            btnStergeAbsenta.Location = new Point(390, 49);
            btnStergeAbsenta.Name = "btnStergeAbsenta";
            btnStergeAbsenta.Size = new Size(176, 29);
            btnStergeAbsenta.TabIndex = 13;
            btnStergeAbsenta.Text = "Sterge absenta";
            btnStergeAbsenta.UseVisualStyleBackColor = true;
            btnStergeAbsenta.Click += btnStergeAbsenta_Click;
            // 
            // btnActualizeaza
            // 
            btnActualizeaza.Location = new Point(572, 49);
            btnActualizeaza.Name = "btnActualizeaza";
            btnActualizeaza.Size = new Size(176, 29);
            btnActualizeaza.TabIndex = 14;
            btnActualizeaza.Text = "Actualizeaza";
            btnActualizeaza.UseVisualStyleBackColor = true;
            btnActualizeaza.Click += btnActualizeaza_Click;
            // 
            // grpStatistici
            // 
            grpStatistici.Controls.Add(lblNemotivate);
            grpStatistici.Controls.Add(label6);
            grpStatistici.Controls.Add(label5);
            grpStatistici.Controls.Add(lblTotalAbsente);
            grpStatistici.Controls.Add(label4);
            grpStatistici.Controls.Add(lblMotivate);
            grpStatistici.Location = new Point(18, 355);
            grpStatistici.Name = "grpStatistici";
            grpStatistici.Size = new Size(462, 135);
            grpStatistici.TabIndex = 15;
            grpStatistici.TabStop = false;
            grpStatistici.Text = "Statistici elev";
            // 
            // lblNemotivate
            // 
            lblNemotivate.AutoSize = true;
            lblNemotivate.Location = new Point(115, 70);
            lblNemotivate.Name = "lblNemotivate";
            lblNemotivate.Size = new Size(17, 20);
            lblNemotivate.TabIndex = 20;
            lblNemotivate.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 70);
            label6.Name = "label6";
            label6.Size = new Size(87, 20);
            label6.TabIndex = 18;
            label6.Text = "Nemotivate";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 102);
            label5.Name = "label5";
            label5.Size = new Size(42, 20);
            label5.TabIndex = 17;
            label5.Text = "Total";
            // 
            // lblTotalAbsente
            // 
            lblTotalAbsente.AutoSize = true;
            lblTotalAbsente.Location = new Point(115, 102);
            lblTotalAbsente.Name = "lblTotalAbsente";
            lblTotalAbsente.Size = new Size(17, 20);
            lblTotalAbsente.TabIndex = 19;
            lblTotalAbsente.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 42);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 16;
            label4.Text = "Motivate";
            // 
            // lblMotivate
            // 
            lblMotivate.AutoSize = true;
            lblMotivate.Location = new Point(115, 42);
            lblMotivate.Name = "lblMotivate";
            lblMotivate.Size = new Size(17, 20);
            lblMotivate.TabIndex = 18;
            lblMotivate.Text = "0";
            // 
            // btnInchide
            // 
            btnInchide.Location = new Point(562, 397);
            btnInchide.Name = "btnInchide";
            btnInchide.Size = new Size(184, 57);
            btnInchide.TabIndex = 16;
            btnInchide.Text = "Inchide";
            btnInchide.UseVisualStyleBackColor = true;
            btnInchide.Click += btnInchide_Click;
            // 
            // AbsenteForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(825, 533);
            Controls.Add(btnInchide);
            Controls.Add(grpStatistici);
            Controls.Add(grpOperatiuni);
            Controls.Add(grpIstoric);
            Controls.Add(grpDateAbsenta);
            Name = "AbsenteForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestionare Absențe";
            Load += AbsenteForm_Load;
            grpDateAbsenta.ResumeLayout(false);
            grpDateAbsenta.PerformLayout();
            grpIstoric.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAbsente).EndInit();
            grpOperatiuni.ResumeLayout(false);
            grpStatistici.ResumeLayout(false);
            grpStatistici.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cmbElev;
        private ComboBox cmbMaterie;
        private DateTimePicker dtpDataAbsenta;
        private CheckBox chkMotivata;
        private GroupBox grpDateAbsenta;
        private GroupBox grpIstoric;
        private DataGridView dgvAbsente;
        private GroupBox grpOperatiuni;
        private Button btnAdaugaAbsenta;
        private Button btnMotiveaza;
        private Button btnStergeAbsenta;
        private Button btnActualizeaza;
        private GroupBox grpStatistici;
        private Label label6;
        private Label label4;
        private Label label5;
        private Label lblNemotivate;
        private Label lblTotalAbsente;
        private Label lblMotivate;
        private Button btnInchide;
    }
}