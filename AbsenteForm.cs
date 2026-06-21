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
    public partial class AbsenteForm : Form
    {
        static string caleBazaDeDate = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CatalogScolarDB.mdf"));

        string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{caleBazaDeDate}"";Integrated Security=True";

        public AbsenteForm()
        {
            InitializeComponent();
        }

        private void AbsenteForm_Load(object sender, EventArgs e)
        {
            IncarcaElevi();
            IncarcaMaterii();
            IncarcaAbsente();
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
        private void IncarcaAbsente()
        {
            if (cmbElev.SelectedValue == null || cmbElev.SelectedValue is DataRowView)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    a.id_absenta AS ID,
                    e.nume + ' ' + e.prenume AS Elev,
                    m.denumire AS Materie,
                    a.data_absenta AS Data,
                    CASE 
                        WHEN a.motivata = 1 THEN 'Da'
                        ELSE 'Nu'
                    END AS Motivata
                FROM Absente a
                JOIN Elevi e ON a.id_elev = e.id_elev
                JOIN Materii m ON a.id_materie = m.id_materie
                WHERE a.id_elev = @id_elev";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@id_elev", cmbElev.SelectedValue);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvAbsente.DataSource = dt;
            }
        }
        private void CalculeazaStatistici()
        {
            if (cmbElev.SelectedValue == null || cmbElev.SelectedValue is DataRowView)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmdMotivate = new SqlCommand(
                    "SELECT COUNT(*) FROM Absente WHERE id_elev = @id_elev AND motivata = 1", con);
                cmdMotivate.Parameters.AddWithValue("@id_elev", cmbElev.SelectedValue);

                int motivate = Convert.ToInt32(cmdMotivate.ExecuteScalar());
                lblMotivate.Text = motivate.ToString();

                SqlCommand cmdNemotivate = new SqlCommand(
                    "SELECT COUNT(*) FROM Absente WHERE id_elev = @id_elev AND motivata = 0", con);
                cmdNemotivate.Parameters.AddWithValue("@id_elev", cmbElev.SelectedValue);

                int nemotivate = Convert.ToInt32(cmdNemotivate.ExecuteScalar());
                lblNemotivate.Text = nemotivate.ToString();

                lblTotalAbsente.Text = (motivate + nemotivate).ToString();
            }
        }

        private void btnAdaugaAbsenta_Click(object sender, EventArgs e)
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
                INSERT INTO Absente (id_elev, id_materie, data_absenta, motivata)
                VALUES (@id_elev, @id_materie, @data, @motivata)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id_elev", cmbElev.SelectedValue);
                cmd.Parameters.AddWithValue("@id_materie", cmbMaterie.SelectedValue);
                cmd.Parameters.AddWithValue("@data", dtpDataAbsenta.Value.Date);
                cmd.Parameters.AddWithValue("@motivata", chkMotivata.Checked);

                cmd.ExecuteNonQuery();
                IstoricHelper.Salveaza("ADAUGARE ABSENTA",
    $"Absenta adaugata pentru elevul ID {cmbElev.SelectedValue} la {cmbMaterie.Text}");
            }

            MessageBox.Show("Absență adăugată!");
            IncarcaAbsente();
            CalculeazaStatistici();
        }

        private void btnMotiveaza_Click(object sender, EventArgs e)
        {
            if (dgvAbsente.CurrentRow == null)
            {
                MessageBox.Show("Selectează o absență din tabel!");
                return;
            }

            int idAbsenta = Convert.ToInt32(dgvAbsente.CurrentRow.Cells["ID"].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Absente SET motivata = 1 WHERE id_absenta = @id", con);

                cmd.Parameters.AddWithValue("@id", idAbsenta);
                cmd.ExecuteNonQuery();
                IstoricHelper.Salveaza("MOTIVARE ABSENTA",
    $"Absenta ID {idAbsenta} motivata");
            }

            MessageBox.Show("Absența a fost motivată!");
            IncarcaAbsente();
            CalculeazaStatistici();
        }

        private void btnStergeAbsenta_Click(object sender, EventArgs e)
        {
            if (dgvAbsente.CurrentRow == null)
            {
                MessageBox.Show("Selectează o absență din tabel!");
                return;
            }

            int idAbsenta = Convert.ToInt32(dgvAbsente.CurrentRow.Cells["ID"].Value);

            DialogResult raspuns = MessageBox.Show(
                "Sigur vrei să ștergi absența?",
                "Confirmare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (raspuns == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Absente WHERE id_absenta = @id", con);

                    cmd.Parameters.AddWithValue("@id", idAbsenta);
                    cmd.ExecuteNonQuery();
                    IstoricHelper.Salveaza("STERGERE ABSENTA",
    $"Absenta ID {idAbsenta} stearsa");
                }

                MessageBox.Show("Absența a fost ștearsă!");
                IncarcaAbsente();
                CalculeazaStatistici();
            }
        }

        private void btnActualizeaza_Click(object sender, EventArgs e)
        {
            IncarcaAbsente();
            CalculeazaStatistici();
        }

        private void cmbElev_SelectedIndexChanged(object sender, EventArgs e)
        {
            IncarcaAbsente();
            CalculeazaStatistici();
        }

        private void dgvAbsente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvAbsente.CurrentRow != null)
            {
                cmbMaterie.Text = dgvAbsente.CurrentRow.Cells["Materie"].Value.ToString();
                dtpDataAbsenta.Value = Convert.ToDateTime(dgvAbsente.CurrentRow.Cells["Data"].Value);

                string motivata = dgvAbsente.CurrentRow.Cells["Motivata"].Value.ToString();
                chkMotivata.Checked = motivata == "Da";
            }
        }

        private void btnInchide_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
