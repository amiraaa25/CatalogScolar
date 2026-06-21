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
    public partial class ProfesoriForm : Form
    {
        static string caleBazaDeDate = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CatalogScolarDB.mdf"));

        string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{caleBazaDeDate}"";Integrated Security=True";
        public ProfesoriForm()
        {
            InitializeComponent();
        }

        private void ProfesoriForm_Load(object sender, EventArgs e)
        {
            IncarcaProfesori();
        }
        private void IncarcaProfesori()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    id_profesor AS ID,
                    nume AS Nume,
                    prenume AS Prenume,
                    specializare AS Specializare
                FROM Profesori";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProfesori.DataSource = dt;
            }
        }

        private void btnAdaugaProfesor_Click(object sender, EventArgs e)
        {
            if (txtNume.Text == "" || txtPrenume.Text == "" || txtSpecializare.Text == "")
            {
                MessageBox.Show("Completează toate câmpurile!");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO Profesori (nume, prenume, specializare)
                                 VALUES (@nume, @prenume, @specializare)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nume", txtNume.Text);
                cmd.Parameters.AddWithValue("@prenume", txtPrenume.Text);
                cmd.Parameters.AddWithValue("@specializare", txtSpecializare.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Profesor adăugat!");
            IncarcaProfesori();
        }

        private void btnModificaProfesor_Click(object sender, EventArgs e)
        {
            if (dgvProfesori.CurrentRow == null)
            {
                MessageBox.Show("Selectează un profesor!");
                return;
            }

            int idProfesor = Convert.ToInt32(dgvProfesori.CurrentRow.Cells["ID"].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                UPDATE Profesori
                SET nume = @nume,
                    prenume = @prenume,
                    specializare = @specializare
                WHERE id_profesor = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nume", txtNume.Text);
                cmd.Parameters.AddWithValue("@prenume", txtPrenume.Text);
                cmd.Parameters.AddWithValue("@specializare", txtSpecializare.Text);
                cmd.Parameters.AddWithValue("@id", idProfesor);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Profesor modificat!");
            IncarcaProfesori();
        }

        private void btnStergeProfesor_Click(object sender, EventArgs e)
        {
            if (dgvProfesori.CurrentRow == null)
            {
                MessageBox.Show("Selectează un profesor!");
                return;
            }

            int idProfesor = Convert.ToInt32(dgvProfesori.CurrentRow.Cells["ID"].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmdAbsente = new SqlCommand(
                    @"DELETE FROM Absente 
              WHERE id_materie IN (SELECT id_materie FROM Materii WHERE id_profesor=@id)", con);
                cmdAbsente.Parameters.AddWithValue("@id", idProfesor);
                cmdAbsente.ExecuteNonQuery();

                SqlCommand cmdNote = new SqlCommand(
                    @"DELETE FROM Note 
              WHERE id_materie IN (SELECT id_materie FROM Materii WHERE id_profesor=@id)", con);
                cmdNote.Parameters.AddWithValue("@id", idProfesor);
                cmdNote.ExecuteNonQuery();

                SqlCommand cmdMaterii = new SqlCommand(
                    "DELETE FROM Materii WHERE id_profesor=@id", con);
                cmdMaterii.Parameters.AddWithValue("@id", idProfesor);
                cmdMaterii.ExecuteNonQuery();

                SqlCommand cmdProfesor = new SqlCommand(
                    "DELETE FROM Profesori WHERE id_profesor=@id", con);
                cmdProfesor.Parameters.AddWithValue("@id", idProfesor);
                cmdProfesor.ExecuteNonQuery();
            }

            MessageBox.Show("Profesor șters!");
            IncarcaProfesori();
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    id_profesor AS ID,
                    nume AS Nume,
                    prenume AS Prenume,
                    specializare AS Specializare
                FROM Profesori
                WHERE nume LIKE @cautare OR prenume LIKE @cautare OR specializare LIKE @cautare";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@cautare", "%" + txtCauta.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProfesori.DataSource = dt;
            }
        }

        private void dgvProfesori_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProfesori.CurrentRow != null)
            {
                txtNume.Text = dgvProfesori.CurrentRow.Cells["Nume"].Value.ToString();
                txtPrenume.Text = dgvProfesori.CurrentRow.Cells["Prenume"].Value.ToString();
                txtSpecializare.Text = dgvProfesori.CurrentRow.Cells["Specializare"].Value.ToString();
            }
        }

        private void btnInchide_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
