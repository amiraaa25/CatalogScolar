namespace CatalogScolar
{
    partial class MeniuPrincipalForm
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
            lblTitlu = new Label();
            btnElevi = new Button();
            btnNote = new Button();
            btnAbsente = new Button();
            btnMaterii = new Button();
            btnIesire = new Button();
            btnProfesori = new Button();
            btnRapoarte = new Button();
            btnNotificari = new Button();
            btnIstoric = new Button();
            SuspendLayout();
            // 
            // lblTitlu
            // 
            lblTitlu.AutoSize = true;
            lblTitlu.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 238);
            lblTitlu.Location = new Point(143, 19);
            lblTitlu.Name = "lblTitlu";
            lblTitlu.Size = new Size(287, 41);
            lblTitlu.TabIndex = 0;
            lblTitlu.Text = "CATALOG SCOLAR";
            // 
            // btnElevi
            // 
            btnElevi.Location = new Point(70, 100);
            btnElevi.Name = "btnElevi";
            btnElevi.Size = new Size(190, 29);
            btnElevi.TabIndex = 1;
            btnElevi.Text = "Gestionare Elevi";
            btnElevi.UseVisualStyleBackColor = true;
            btnElevi.Click += btnElevi_Click;
            // 
            // btnNote
            // 
            btnNote.Location = new Point(70, 154);
            btnNote.Name = "btnNote";
            btnNote.Size = new Size(190, 29);
            btnNote.TabIndex = 2;
            btnNote.Text = "Gestionare Note";
            btnNote.UseVisualStyleBackColor = true;
            btnNote.Click += btnNote_Click;
            // 
            // btnAbsente
            // 
            btnAbsente.Location = new Point(324, 100);
            btnAbsente.Name = "btnAbsente";
            btnAbsente.Size = new Size(190, 29);
            btnAbsente.TabIndex = 3;
            btnAbsente.Text = "Gestionare Absente";
            btnAbsente.UseVisualStyleBackColor = true;
            btnAbsente.Click += btnAbsente_Click;
            // 
            // btnMaterii
            // 
            btnMaterii.Location = new Point(70, 207);
            btnMaterii.Name = "btnMaterii";
            btnMaterii.Size = new Size(190, 29);
            btnMaterii.TabIndex = 4;
            btnMaterii.Text = "Gestionare Materii";
            btnMaterii.UseVisualStyleBackColor = true;
            btnMaterii.Click += button4_Click;
            // 
            // btnIesire
            // 
            btnIesire.Location = new Point(207, 312);
            btnIesire.Name = "btnIesire";
            btnIesire.Size = new Size(190, 29);
            btnIesire.TabIndex = 5;
            btnIesire.Text = "Iesire";
            btnIesire.UseVisualStyleBackColor = true;
            btnIesire.Click += btnIesire_Click;
            // 
            // btnProfesori
            // 
            btnProfesori.Location = new Point(70, 262);
            btnProfesori.Name = "btnProfesori";
            btnProfesori.Size = new Size(190, 29);
            btnProfesori.TabIndex = 10;
            btnProfesori.Text = "Gestionare Profesori";
            btnProfesori.UseVisualStyleBackColor = true;
            btnProfesori.Click += btnProfesori_Click;
            // 
            // btnRapoarte
            // 
            btnRapoarte.Location = new Point(324, 154);
            btnRapoarte.Name = "btnRapoarte";
            btnRapoarte.Size = new Size(190, 29);
            btnRapoarte.TabIndex = 11;
            btnRapoarte.Text = "Rapoarte";
            btnRapoarte.UseVisualStyleBackColor = true;
            btnRapoarte.Click += btnRapoarte_Click;
            // 
            // btnNotificari
            // 
            btnNotificari.Location = new Point(324, 207);
            btnNotificari.Name = "btnNotificari";
            btnNotificari.Size = new Size(190, 29);
            btnNotificari.TabIndex = 12;
            btnNotificari.Text = "Notificari";
            btnNotificari.UseVisualStyleBackColor = true;
            btnNotificari.Click += btnNotificari_Click;
            // 
            // btnIstoric
            // 
            btnIstoric.Location = new Point(324, 262);
            btnIstoric.Name = "btnIstoric";
            btnIstoric.Size = new Size(190, 29);
            btnIstoric.TabIndex = 13;
            btnIstoric.Text = "Istoric";
            btnIstoric.UseVisualStyleBackColor = true;
            btnIstoric.Click += btnIstoric_Click;
            // 
            // MeniuPrincipalForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 353);
            Controls.Add(btnIstoric);
            Controls.Add(btnNotificari);
            Controls.Add(btnRapoarte);
            Controls.Add(btnProfesori);
            Controls.Add(btnIesire);
            Controls.Add(btnMaterii);
            Controls.Add(btnAbsente);
            Controls.Add(btnNote);
            Controls.Add(btnElevi);
            Controls.Add(lblTitlu);
            Name = "MeniuPrincipalForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Meniu Principal - Catalog Scolar";
            Load += MeniuPrincipalForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitlu;
        private Button btnElevi;
        private Button btnNote;
        private Button btnAbsente;
        private Button btnMaterii;
        private Button btnIesire;
        private Button btnProfesori;
        private Button btnRapoarte;
        private Button btnNotificari;
        private Button btnIstoric;
    }
}