using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace CatalogScolar
{
    internal class IstoricHelper
    {
        static string caleBazaDeDate = System.IO.Path.GetFullPath(
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CatalogScolarDB.mdf"));
        static string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{caleBazaDeDate}"";Integrated Security=True";
        // Utilizatorul logat - se seteaza la login
        public static string UtilizatorCurent { get; set; } = "Necunoscut";
        public static void Salveaza(string actiune, string detalii)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Istoric (utilizator, actiune, detalii, data_ora) " +
                        "VALUES (@utilizator, @actiune, @detalii, @data_ora)", con);
                    cmd.Parameters.AddWithValue("@utilizator", UtilizatorCurent);
                    cmd.Parameters.AddWithValue("@actiune", actiune);
                    cmd.Parameters.AddWithValue("@detalii", detalii);
                    cmd.Parameters.AddWithValue("@data_ora", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { /* nu bloca aplicatia daca istoricul esueaza */ }
        }
    }
}
