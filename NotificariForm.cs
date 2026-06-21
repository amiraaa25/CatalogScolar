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
    public partial class NotificariForm : Form
    {
        static string caleBazaDeDate = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CatalogScolarDB.mdf"));

        string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{caleBazaDeDate}"";Integrated Security=True";
        public NotificariForm()
        {
            InitializeComponent();
        }

        private void btnGenereaza_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    e.nume + ' ' + e.prenume AS Elev,
                    'Media sub 5' AS Notificare
                FROM Elevi e
                JOIN Note n ON e.id_elev = n.id_elev
                GROUP BY e.nume, e.prenume
                HAVING AVG(CAST(n.nota AS FLOAT)) < 5

                UNION

                SELECT 
                    e.nume + ' ' + e.prenume AS Elev,
                    'Peste 3 absențe nemotivate' AS Notificare
                FROM Elevi e
                JOIN Absente a ON e.id_elev = a.id_elev
                WHERE a.motivata = 0
                GROUP BY e.nume, e.prenume
                HAVING COUNT(a.id_absenta) > 3";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvNotificari.DataSource = dt;
            }
        }

        private void btnInchide_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
