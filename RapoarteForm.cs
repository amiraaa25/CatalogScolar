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
    public partial class RapoarteForm : Form
    {
        static string caleBazaDeDate = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CatalogScolarDB.mdf"));

        string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{caleBazaDeDate}"";Integrated Security=True";
        public RapoarteForm()
        {
            InitializeComponent();
        }

        private void btnRapoarteAbsente_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT
            e.nume + ' ' + e.prenume AS Elev,
            COUNT(a.id_absenta) AS TotalAbsente
        FROM Elevi e
        LEFT JOIN Absente a
        ON e.id_elev = a.id_elev
        GROUP BY e.nume, e.prenume";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvRapoarte.DataSource = dt;
            }
        }

        private void btnRapoarteMedii_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT
            e.nume + ' ' + e.prenume AS Elev,
            ROUND(AVG(CAST(n.nota AS FLOAT)),2) AS Media
        FROM Elevi e
        JOIN Note n ON e.id_elev = n.id_elev
        GROUP BY e.nume, e.prenume";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvRapoarte.DataSource = dt;
            }
        }

        private void btnInchide_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void IncarcaStatistici()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Elevi", con);
                lblTotalElevi.Text = "Total elevi: " + cmd1.ExecuteScalar().ToString();

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Profesori", con);
                lblTotalProfesori.Text = "Total profesori: " + cmd2.ExecuteScalar().ToString();

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Note", con);
                lblTotalNote.Text = "Total note: " + cmd3.ExecuteScalar().ToString();

                SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Absente", con);
                lblTotalAbsente.Text = "Total absențe: " + cmd4.ExecuteScalar().ToString();
            }
        }

        private void RapoarteForm_Load(object sender, EventArgs e)
        {
            IncarcaStatistici();
        }
    }
}
