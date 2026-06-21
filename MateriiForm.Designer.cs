namespace CatalogScolar
{
    partial class MateriiForm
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
            grpListaMaterii = new GroupBox();
            dgvMaterii = new DataGridView();
            grpCautare = new GroupBox();
            btnCauta = new Button();
            label1 = new Label();
            btnInchide = new Button();
            txtCauta = new TextBox();
            grpListaMaterii.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMaterii).BeginInit();
            grpCautare.SuspendLayout();
            SuspendLayout();
            // 
            // grpListaMaterii
            // 
            grpListaMaterii.Controls.Add(dgvMaterii);
            grpListaMaterii.Location = new Point(36, 27);
            grpListaMaterii.Name = "grpListaMaterii";
            grpListaMaterii.Size = new Size(511, 155);
            grpListaMaterii.TabIndex = 0;
            grpListaMaterii.TabStop = false;
            grpListaMaterii.Text = "Lista materii";
            // 
            // dgvMaterii
            // 
            dgvMaterii.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMaterii.Dock = DockStyle.Fill;
            dgvMaterii.Location = new Point(3, 23);
            dgvMaterii.Name = "dgvMaterii";
            dgvMaterii.RowHeadersWidth = 51;
            dgvMaterii.Size = new Size(505, 129);
            dgvMaterii.TabIndex = 1;
            // 
            // grpCautare
            // 
            grpCautare.Controls.Add(txtCauta);
            grpCautare.Controls.Add(btnCauta);
            grpCautare.Controls.Add(label1);
            grpCautare.Location = new Point(39, 198);
            grpCautare.Name = "grpCautare";
            grpCautare.Size = new Size(505, 98);
            grpCautare.TabIndex = 1;
            grpCautare.TabStop = false;
            grpCautare.Text = "Cautare materie";
            // 
            // btnCauta
            // 
            btnCauta.Location = new Point(303, 41);
            btnCauta.Name = "btnCauta";
            btnCauta.Size = new Size(139, 29);
            btnCauta.TabIndex = 2;
            btnCauta.Text = "Cauta";
            btnCauta.UseVisualStyleBackColor = true;
            btnCauta.Click += btnCauta_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 44);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 2;
            label1.Text = "Denumire";
            // 
            // btnInchide
            // 
            btnInchide.Location = new Point(450, 313);
            btnInchide.Name = "btnInchide";
            btnInchide.Size = new Size(94, 29);
            btnInchide.TabIndex = 3;
            btnInchide.Text = "Inchide";
            btnInchide.UseVisualStyleBackColor = true;
            btnInchide.Click += btnInchide_Click;
            // 
            // txtCauta
            // 
            txtCauta.Location = new Point(142, 41);
            txtCauta.Name = "txtCauta";
            txtCauta.Size = new Size(125, 27);
            txtCauta.TabIndex = 3;
            // 
            // MateriiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 403);
            Controls.Add(btnInchide);
            Controls.Add(grpCautare);
            Controls.Add(grpListaMaterii);
            Name = "MateriiForm";
            Text = "Gestionare Materii";
            Load += MateriiForm_Load;
            grpListaMaterii.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMaterii).EndInit();
            grpCautare.ResumeLayout(false);
            grpCautare.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpListaMaterii;
        private DataGridView dgvMaterii;
        private GroupBox grpCautare;
        private Button btnCauta;
        private Label label1;
        private Button btnInchide;
        private TextBox txtCauta;
    }
}