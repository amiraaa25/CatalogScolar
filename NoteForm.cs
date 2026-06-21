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
    public partial class NoteForm : Form
    {
        static string caleBazaDeDate = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CatalogScolarDB.mdf"));

        string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{caleBazaDeDate}"";Integrated Security=True";
        public NoteForm()
        {
            InitializeComponent();
        }

        private void NoteForm_Load(object sender, EventArgs e)
        {
            IncarcaElevi();
            IncarcaMaterii();
            IncarcaNote();
            CalculeazaStatistici();
        }
        private void IncarcaElevi()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT id_elev, nume + ' ' + prenume AS NumeComplet FROM Elevi", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbElev.DataSource = dt;
                cmbElev.DisplayMember = "NumeComplet";
                cmbElev.ValueMember = "id_elev";
            }
        }
        private void IncarcaMaterii()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT id_materie, denumire FROM Materii", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbMaterie.DataSource = dt;
                cmbMaterie.DisplayMember = "denumire";
                cmbMaterie.ValueMember = "id_materie";
            }
        }
        private void IncarcaNote()
        {
            if (cmbElev.SelectedValue == null || cmbElev.SelectedValue is DataRowView)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    n.id_nota AS ID,
                    e.nume + ' ' + e.prenume AS Elev,
                    m.denumire AS Materie,
                    n.nota AS Nota,
                    n.data_nota AS DataNota
                FROM Note n
                JOIN Elevi e ON n.id_elev = e.id_elev
                JOIN Materii m ON n.id_materie = m.id_materie
                WHERE n.id_elev = @id_elev";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@id_elev", cmbElev.SelectedValue);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvNote.DataSource = dt;
            }
        }
        private void CalculeazaStatistici()
        {
            if (cmbElev.SelectedValue == null || cmbElev.SelectedValue is DataRowView)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmdNr = new SqlCommand(
                    "SELECT COUNT(*) FROM Note WHERE id_elev = @id_elev", con);
                cmdNr.Parameters.AddWithValue("@id_elev", cmbElev.SelectedValue);

                int nrNote = Convert.ToInt32(cmdNr.ExecuteScalar());
                lblNumarNote.Text = nrNote.ToString();

                SqlCommand cmdMedia = new SqlCommand(
                    "SELECT ISNULL(AVG(CAST(nota AS FLOAT)), 0) FROM Note WHERE id_elev = @id_elev", con);
                cmdMedia.Parameters.AddWithValue("@id_elev", cmbElev.SelectedValue);

                double media = Convert.ToDouble(cmdMedia.ExecuteScalar());
                lblMedia.Text = media.ToString("0.00");
            }
        }

        private void btnAdaugaNota_Click(object sender, EventArgs e)
        {
            if (cmbElev.SelectedValue == null || cmbMaterie.SelectedValue == null)
            {
                MessageBox.Show("Selectează elevul și materia!");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                INSERT INTO Note (id_elev, id_materie, nota, data_nota)
                VALUES (@id_elev, @id_materie, @nota, @data)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id_elev", cmbElev.SelectedValue);
                cmd.Parameters.AddWithValue("@id_materie", cmbMaterie.SelectedValue);
                cmd.Parameters.AddWithValue("@nota", nudNota.Value);
                cmd.Parameters.AddWithValue("@data", dtpDataNota.Value.Date);

                cmd.ExecuteNonQuery();
                IstoricHelper.Salveaza("ADAUGARE NOTA",
    $"Nota {nudNota.Value} adaugata pentru elevul ID {cmbElev.SelectedValue} la {cmbMaterie.Text}");
            }

            MessageBox.Show("Nota a fost adăugată!");
            IncarcaNote();
            CalculeazaStatistici();
        }

        private void btnModificaNota_Click(object sender, EventArgs e)
        {
            if (dgvNote.CurrentRow == null)
            {
                MessageBox.Show("Selectează o notă din tabel!");
                return;
            }

            int idNota = Convert.ToInt32(dgvNote.CurrentRow.Cells["ID"].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                UPDATE Note
                SET id_materie = @id_materie,
                    nota = @nota,
                    data_nota = @data
                WHERE id_nota = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id_materie", cmbMaterie.SelectedValue);
                cmd.Parameters.AddWithValue("@nota", nudNota.Value);
                cmd.Parameters.AddWithValue("@data", dtpDataNota.Value.Date);
                cmd.Parameters.AddWithValue("@id", idNota);

                cmd.ExecuteNonQuery();
                IstoricHelper.Salveaza("MODIFICARE NOTA",
    $"Nota ID {idNota} modificata la valoarea {nudNota.Value}");
            }

            MessageBox.Show("Nota a fost modificată!");
            IncarcaNote();
            CalculeazaStatistici();
        }

        private void btnStergeNota_Click(object sender, EventArgs e)
        {
            if (dgvNote.CurrentRow == null)
            {
                MessageBox.Show("Selectează o notă din tabel!");
                return;
            }

            int idNota = Convert.ToInt32(dgvNote.CurrentRow.Cells["ID"].Value);

            DialogResult raspuns = MessageBox.Show(
                "Sigur vrei să ștergi nota?",
                "Confirmare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (raspuns == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Note WHERE id_nota = @id", con);

                    cmd.Parameters.AddWithValue("@id", idNota);
                    cmd.ExecuteNonQuery();
                    IstoricHelper.Salveaza("STERGERE NOTA",
    $"Nota ID {idNota} stearsa");
                }

                MessageBox.Show("Nota a fost ștearsă!");
                IncarcaNote();
                CalculeazaStatistici();
            }
        }

        private void btnActualizeaza_Click(object sender, EventArgs e)
        {
            IncarcaNote();
            CalculeazaStatistici();
        }

        private void cmbElev_SelectedIndexChanged(object sender, EventArgs e)
        {
            IncarcaNote();
            CalculeazaStatistici();
        }

        private void dgvNote_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvNote_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvNote.CurrentRow != null)
            {
                nudNota.Value = Convert.ToDecimal(dgvNote.CurrentRow.Cells["Nota"].Value);
                cmbMaterie.Text = dgvNote.CurrentRow.Cells["Materie"].Value.ToString();
                dtpDataNota.Value = Convert.ToDateTime(dgvNote.CurrentRow.Cells["DataNota"].Value);
            }
        }

        private void btnInchide_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
