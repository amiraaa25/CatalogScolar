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
    public partial class MateriiForm : Form
    {
        static string caleBazaDeDate = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CatalogScolarDB.mdf"));

        string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{caleBazaDeDate}"";Integrated Security=True";
        public MateriiForm()
        {
            InitializeComponent();
        }

        private void MateriiForm_Load(object sender, EventArgs e)
        {
            IncarcaMaterii();
        }
        private void IncarcaMaterii()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    m.id_materie AS ID,
                    m.denumire AS Materie,
                    p.nume + ' ' + p.prenume AS Profesor,
                    p.specializare AS Specializare
                FROM Materii m
                JOIN Profesori p ON m.id_profesor = p.id_profesor";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvMaterii.DataSource = dt;
            }
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    m.id_materie AS ID,
                    m.denumire AS Materie,
                    p.nume + ' ' + p.prenume AS Profesor,
                    p.specializare AS Specializare
                FROM Materii m
                JOIN Profesori p ON m.id_profesor = p.id_profesor
                WHERE m.denumire LIKE @cautare";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@cautare", "%" + txtCauta.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvMaterii.DataSource = dt;
            }
        }

        private void btnInchide_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
