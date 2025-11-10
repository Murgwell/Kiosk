using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace Kiosk
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["Kiosk.Properties.Settings.KioskDBConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Password FROM Accounts WHERE Username=@u", conn);
                cmd.Parameters.AddWithValue("@u", username);

                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Account does not exist.");
                    return;
                }

                string storedPassword = result.ToString();

                if (storedPassword == password)
                {
                    MessageBox.Show("Login successful!");

                    // Get user ID
                    SqlCommand getIdCmd = new SqlCommand("SELECT ID FROM Accounts WHERE Username=@u", conn);
                    getIdCmd.Parameters.AddWithValue("@u", username);
                    int userId = (int)getIdCmd.ExecuteScalar();

                    Session.UserId = userId; // store logged user ID
                    Session.Username = username;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Incorrect password.");
                }
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (LoginPage loginPage = new LoginPage())
            {
                loginPage.WindowState = FormWindowState.Normal;
                loginPage.ShowDialog(); // modal login
            }
            this.Close();
        }
    }
}
