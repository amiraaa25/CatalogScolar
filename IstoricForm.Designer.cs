namespace CatalogScolar
{
    partial class IstoricForm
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
            lblTotal = new Label();
            cmbFiltru = new ComboBox();
            btnRefresh = new Button();
            btnStergeIstoric = new Button();
            btnInchide = new Button();
            dgvIstoric = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvIstoric).BeginInit();
            SuspendLayout();
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(22, 190);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(132, 20);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total inregistrari: 0";
            // 
            // cmbFiltru
            // 
            cmbFiltru.FormattingEnabled = true;
            cmbFiltru.Items.AddRange(new object[] { "LOGIN", "ADAUGARE", "MODIFICARE", "STERGERE", "ABSENTA", "NOTA", "ELEV" });
            cmbFiltru.Location = new Point(22, 32);
            cmbFiltru.Name = "cmbFiltru";
            cmbFiltru.Size = new Size(151, 28);
            cmbFiltru.TabIndex = 1;
            cmbFiltru.SelectedIndexChanged += cmbFiltru_SelectedIndexChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(22, 79);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(151, 32);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnStergeIstoric
            // 
            btnStergeIstoric.Location = new Point(22, 132);
            btnStergeIstoric.Name = "btnStergeIstoric";
            btnStergeIstoric.Size = new Size(151, 32);
            btnStergeIstoric.TabIndex = 4;
            btnStergeIstoric.Text = "Sterge istoric";
            btnStergeIstoric.UseVisualStyleBackColor = true;
            btnStergeIstoric.Click += btnStergeIstoric_Click;
            // 
            // btnInchide
            // 
            btnInchide.Location = new Point(22, 233);
            btnInchide.Name = "btnInchide";
            btnInchide.Size = new Size(151, 32);
            btnInchide.TabIndex = 5;
            btnInchide.Text = "Inchide";
            btnInchide.UseVisualStyleBackColor = true;
            btnInchide.Click += btnInchide_Click;
            // 
            // dgvIstoric
            // 
            dgvIstoric.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIstoric.Location = new Point(216, 32);
            dgvIstoric.Name = "dgvIstoric";
            dgvIstoric.RowHeadersWidth = 51;
            dgvIstoric.Size = new Size(336, 233);
            dgvIstoric.TabIndex = 6;
            // 
            // IstoricForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(617, 331);
            Controls.Add(dgvIstoric);
            Controls.Add(btnInchide);
            Controls.Add(btnStergeIstoric);
            Controls.Add(btnRefresh);
            Controls.Add(cmbFiltru);
            Controls.Add(lblTotal);
            Name = "IstoricForm";
            Text = "IstoricForm";
            Load += IstoricForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvIstoric).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotal;
        private ComboBox cmbFiltru;
        private Button btnRefresh;
        private Button btnStergeIstoric;
        private Button btnInchide;
        private DataGridView dgvIstoric;
    }
}