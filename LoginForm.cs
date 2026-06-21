using System.Data.SqlClient;

namespace CatalogScolar
{
    public partial class LoginForm : Form
    {
        static string caleBazaDeDate = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CatalogScolarDB.mdf"));
        string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{caleBazaDeDate}"";Integrated Security=True";
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnIesire_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtNume_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtNume.Text == "")
            {
                MessageBox.Show("Introdu numele!");
                return;
            }

            if (txtParola.Text == "")
            {
                MessageBox.Show("Introdu parola!");
                return;
            }

            progressLogin.Visible = true;
            progressLogin.Value = 0;
            timerLogin.Enabled = true;
            timerLogin.Start();
        }

        private void timerLogin_Tick(object sender, EventArgs e)
        {
            if (progressLogin.Value < 100)
            {
                progressLogin.Value = progressLogin.Value + 5;
            }
            else
            {
                timerLogin.Stop();
                VerificaLogin();
            }
        }
        private void VerificaLogin()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT rol, nume_complet FROM Utilizatori WHERE username = @user AND parola = @parola", con);
                cmd.Parameters.AddWithValue("@user", txtNume.Text.Trim());
                cmd.Parameters.AddWithValue("@parola", txtParola.Text.Trim());
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string rol = reader["rol"].ToString();
                    string numeComplet = reader["nume_complet"].ToString();
                    reader.Close();

                    IstoricHelper.UtilizatorCurent = numeComplet;
                    IstoricHelper.Salveaza("LOGIN", $"{numeComplet} s-a autentificat cu rolul {rol}");

                    MeniuPrincipalForm frm = new MeniuPrincipalForm(rol, numeComplet);
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    reader.Close();
                    progressLogin.Value = 0;
                    progressLogin.Visible = false;
                    MessageBox.Show("Nume de utilizator sau parolă incorectă!", "Eroare autentificare",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
        }
    }
}
