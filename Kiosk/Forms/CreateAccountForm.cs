using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kiosk
{
    public partial class CreateAccountForm : Form
    {
        public CreateAccountForm()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (LoginPage loginPage = new LoginPage())
            {
                loginPage.ShowDialog(); // modal login
            }
            this.Close();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)
                || username == "Username" || password == "Password")
            {
                MessageBox.Show("Please enter a valid username and password.");
                return;
            }

            string ConnectionString = ConfigurationManager.ConnectionStrings["Kiosk.Properties.Settings.KioskDBConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Accounts WHERE Username = @username", conn);
                checkCmd.Parameters.AddWithValue("@username", username);

                int userExists = (int)checkCmd.ExecuteScalar();

                if (userExists > 0)
                {
                    MessageBox.Show("Username already exists. Please choose another one.");
                    return;
                }

                SqlCommand cmd = new SqlCommand("INSERT INTO Accounts (Username, Password) VALUES (@username, @password)", conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.ExecuteNonQuery();
            }


            MessageBox.Show("Account created successfully!");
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
