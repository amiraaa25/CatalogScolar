using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CatalogScolar
{
    public partial class MeniuPrincipalForm : Form
    {
        private string _rol;
        private string _numeComplet;
        public MeniuPrincipalForm()
        {
            InitializeComponent();
        }
        public MeniuPrincipalForm(string rol, string numeComplet)
        {
            InitializeComponent();
            _rol = rol;
            _numeComplet = numeComplet;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            MateriiForm frm = new MateriiForm();
            frm.ShowDialog();
        }

        private void btnElevi_Click(object sender, EventArgs e)
        {
            EleviForm frm = new EleviForm();
            frm.ShowDialog();
        }

        private void btnNote_Click(object sender, EventArgs e)
        {
            NoteForm frm = new NoteForm();
            frm.ShowDialog();
        }

        private void btnAbsente_Click(object sender, EventArgs e)
        {
            AbsenteForm frm = new AbsenteForm();
            frm.ShowDialog();
        }

        private void btnIesire_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MeniuPrincipalForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Meniu Principal - Catalog Scolar ({_numeComplet} | {_rol})";

            if (_rol == "Admin")
            {
                btnElevi.Visible = true;
                btnProfesori.Visible = true;
                btnMaterii.Visible = true;
                btnNote.Visible = true;
                btnAbsente.Visible = true;
                btnRapoarte.Visible = true;
                btnNotificari.Visible = true;
                btnIstoric.Visible = true;
            }
            else if (_rol == "Profesor")
            {
                btnElevi.Visible = false;
                btnProfesori.Visible = false;
                btnMaterii.Visible = false;

                btnNote.Visible = true;
                btnAbsente.Visible = true;
                btnRapoarte.Visible = true;
                btnNotificari.Visible = false;
                btnIstoric.Visible = false;
            }
            else if (_rol == "Elev")
            {
                btnElevi.Visible = false;
                btnProfesori.Visible = false;
                btnMaterii.Visible = false;
                btnRapoarte.Visible = false;

                btnNote.Visible = true;
                btnAbsente.Visible = true;
                btnNotificari.Visible = true;
                btnIstoric.Visible = false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnProfesori_Click(object sender, EventArgs e)
        {
            ProfesoriForm frm = new ProfesoriForm();
            frm.ShowDialog();
        }

        private void btnRapoarte_Click(object sender, EventArgs e)
        {
            RapoarteForm frm = new RapoarteForm();
            frm.ShowDialog();
        }

        private void btnNotificari_Click(object sender, EventArgs e)
        {
            NotificariForm frm = new NotificariForm();
            frm.ShowDialog();
        }

        private void btnIstoric_Click(object sender, EventArgs e)
        {
            IstoricForm frm = new IstoricForm();
            frm.ShowDialog();
        }
    }
}
