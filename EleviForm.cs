using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CatalogScolar
{
    public partial class EleviForm : Form
    {
        static string caleBazaDeDate = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CatalogScolarDB.mdf"));
        string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{caleBazaDeDate}"";Integrated Security=True";
        public EleviForm()
        {
            InitializeComponent();
        }

        private void btnModificaElev_Click(object sender, EventArgs e)
        {
            if (dvgElevi.CurrentRow == null)
            {
                MessageBox.Show("Selectează un elev!");
                return;
            }

            int idElev = Convert.ToInt32(dvgElevi.CurrentRow.Cells["ID"].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE Elevi
                         SET nume=@nume, prenume=@prenume, cnp=@cnp,
                             id_clasa=@id_clasa, telefon_parinte=@telefon
                         WHERE id_elev=@id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nume", txtNume.Text);
                cmd.Parameters.AddWithValue("@prenume", txtPrenume.Text);
                cmd.Parameters.AddWithValue("@cnp", txtCNP.Text);
                cmd.Parameters.AddWithValue("@id_clasa", cmbClasa.SelectedValue);
                cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                cmd.Parameters.AddWithValue("@id", idElev);

                cmd.ExecuteNonQuery();
                IstoricHelper.Salveaza("MODIFICARE ELEV",
    $"Elev ID {idElev} modificat");
            }

            MessageBox.Show("Elev modificat!");
            IncarcaElevi();
        }

        private void btnInchide_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EleviForm_Load(object sender, EventArgs e)
        {
            IncarcaClase();
            IncarcaElevi();
        }
        private void IncarcaClase()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT id_clasa, nume_clasa FROM Clase", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbClasa.DataSource = dt;
                cmbClasa.DisplayMember = "nume_clasa";
                cmbClasa.ValueMember = "id_clasa";
            }
        }
        private void IncarcaElevi()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    e.id_elev AS ID,
                    e.nume AS Nume,
                    e.prenume AS Prenume,
                    e.cnp AS CNP,
                    c.nume_clasa AS Clasa,
                    e.telefon_parinte AS [Telefon Parinte]
                FROM Elevi e
                JOIN Clase c ON e.id_clasa = c.id_clasa";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dvgElevi.DataSource = dt;
            }
        }

        private void btnStergeElev_Click(object sender, EventArgs e)
        {
            if (dvgElevi.CurrentRow == null)
            {
                MessageBox.Show("Selectează un elev!");
                return;
            }

            int idElev = Convert.ToInt32(dvgElevi.CurrentRow.Cells["ID"].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmdAbsente = new SqlCommand(
                    "DELETE FROM Absente WHERE id_elev=@id", con);
                cmdAbsente.Parameters.AddWithValue("@id", idElev);
                cmdAbsente.ExecuteNonQuery();

                SqlCommand cmdNote = new SqlCommand(
                    "DELETE FROM Note WHERE id_elev=@id", con);
                cmdNote.Parameters.AddWithValue("@id", idElev);
                cmdNote.ExecuteNonQuery();

                SqlCommand cmdElev = new SqlCommand(
                    "DELETE FROM Elevi WHERE id_elev=@id", con);
                cmdElev.Parameters.AddWithValue("@id", idElev);
                cmdElev.ExecuteNonQuery();
                IstoricHelper.Salveaza("STERGERE ELEV",
    $"Elev ID {idElev} sters");
            }

            MessageBox.Show("Elev șters!");
            IncarcaElevi();
        }

        private void btnActualizeaza_Click(object sender, EventArgs e)
        {
            txtCauta.Clear();
            IncarcaElevi();
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT e.id_elev AS ID, e.nume AS Nume, e.prenume AS Prenume,
               e.cnp AS CNP, c.nume_clasa AS Clasa,
               e.telefon_parinte AS [Telefon Parinte]
                FROM Elevi e
                JOIN Clase c ON e.id_clasa = c.id_clasa
                WHERE e.nume LIKE @cautare OR e.prenume LIKE @cautare";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@cautare", "%" + txtCauta.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dvgElevi.DataSource = dt;
            }
        }

        private void dvgElevi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dvgElevi.CurrentRow != null)
            {
                txtNume.Text = dvgElevi.CurrentRow.Cells["Nume"].Value.ToString();
                txtPrenume.Text = dvgElevi.CurrentRow.Cells["Prenume"].Value.ToString();
                txtCNP.Text = dvgElevi.CurrentRow.Cells["CNP"].Value.ToString();
                txtTelefon.Text = dvgElevi.CurrentRow.Cells["Telefon Parinte"].Value.ToString();
                cmbClasa.Text = dvgElevi.CurrentRow.Cells["Clasa"].Value.ToString();
            }
        }

        private void btnAdaugaElev_Click(object sender, EventArgs e)
        {
            if (txtNume.Text == "" || txtPrenume.Text == "" || txtTelefon.Text == "")
            {
                MessageBox.Show("Completează nume, prenume și telefon!");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO Elevi (nume, prenume, cnp, id_clasa, telefon_parinte)
                         VALUES (@nume, @prenume, @cnp, @id_clasa, @telefon)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nume", txtNume.Text);
                cmd.Parameters.AddWithValue("@prenume", txtPrenume.Text);
                cmd.Parameters.AddWithValue("@cnp", txtCNP.Text);
                cmd.Parameters.AddWithValue("@id_clasa", cmbClasa.SelectedValue);
                cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text);

                cmd.ExecuteNonQuery();
                IstoricHelper.Salveaza("ADAUGARE ELEV",
    $"Elev nou adaugat: {txtNume.Text} {txtPrenume.Text}");
            }

            MessageBox.Show("Elev adăugat!");
            IncarcaElevi();

            txtNume.Clear();
            txtPrenume.Clear();
            txtCNP.Clear();
            txtTelefon.Clear();
        }

        private void EleviForm_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }
    }
}
