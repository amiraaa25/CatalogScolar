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
    public partial class IstoricForm : Form
    {
        static string caleBazaDeDate = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CatalogScolarDB.mdf"));

        string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{caleBazaDeDate}"";Integrated Security=True";
        public IstoricForm()
        {
            InitializeComponent();
        }

        private void IstoricForm_Load(object sender, EventArgs e)
        {
            cmbFiltru.SelectedIndex = 0;
            IncarcaIstoric();
        }
        private void IncarcaIstoric()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string filtru = cmbFiltru.Text;

                string query;

                if (filtru == "Toate")
                {
                    query = @"SELECT 
                                id_istoric AS ID,
                                utilizator AS Utilizator,
                                actiune AS Actiune,
                                detalii AS Detalii,
                                data_ora AS [Data si Ora]
                              FROM Istoric
                              ORDER BY data_ora DESC";
                }
                else
                {
                    query = @"SELECT 
                                id_istoric AS ID,
                                utilizator AS Utilizator,
                                actiune AS Actiune,
                                detalii AS Detalii,
                                data_ora AS [Data si Ora]
                              FROM Istoric
                              WHERE actiune LIKE @filtru
                              ORDER BY data_ora DESC";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                if (filtru != "Toate")
                {
                    da.SelectCommand.Parameters.AddWithValue(
                        "@filtru",
                        "%" + filtru + "%");
                }

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvIstoric.DataSource = dt;

                lblTotal.Text = "Total înregistrări: " + dt.Rows.Count;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            IncarcaIstoric();
        }

        private void cmbFiltru_SelectedIndexChanged(object sender, EventArgs e)
        {
            IncarcaIstoric();
        }

        private void btnStergeIstoric_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "Ștergi tot istoricul?",
                "Confirmare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Istoric", con);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Istoricul a fost șters!");

                IncarcaIstoric();
            }
        }

        private void btnInchide_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
