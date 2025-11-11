using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Kiosk
{
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void EnsureDatabaseAndTable()
        {
            string masterConnString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True";
            string appConnString = ConfigurationManager.ConnectionStrings["Kiosk.Properties.Settings.KioskDBConnectionString"].ConnectionString;
            string dbName = "KioskDB";

            //Create database if not exists
            using (SqlConnection conn = new SqlConnection(masterConnString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand($@"
            IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = '{dbName}')
            BEGIN
                CREATE DATABASE {dbName};
            END", conn);
                cmd.ExecuteNonQuery();
            }

            //Create table if not exists
            using (SqlConnection conn = new SqlConnection(appConnString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"
            IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Accounts')
            BEGIN
                CREATE TABLE Accounts (
                    ID INT IDENTITY(1,1) PRIMARY KEY,
                    Username NVARCHAR(100) NOT NULL UNIQUE,
                    Password NVARCHAR(100) NOT NULL
                );
            END", conn);
                cmd.ExecuteNonQuery();
            }

            // Create UserCart table if not exists
            using (SqlConnection conn = new SqlConnection(appConnString))
            {
                conn.Open();
                SqlCommand cartCmd = new SqlCommand(@"
            IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'UserCart')
            BEGIN
                CREATE TABLE UserCart (
                    UserId INT NOT NULL,
                    Category NVARCHAR(100) NOT NULL,
                    ColorName NVARCHAR(50) NULL,
                    StickerName NVARCHAR(50) NULL,
                    Quantity INT NOT NULL,
                    FOREIGN KEY (UserId) REFERENCES Accounts(ID)
                );
            END", conn);
                cartCmd.ExecuteNonQuery();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            EnsureDatabaseAndTable();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (LoginForm loginForm = new LoginForm())
            {
                loginForm.WindowState = FormWindowState.Normal;
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    ProductForm kiosk = new ProductForm();
                    kiosk.ShowDialog();
                    this.Close();
                }
            }
        }

        private void createBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (CreateAccountForm createAccount = new CreateAccountForm())
            {
                createAccount.WindowState = FormWindowState.Normal;
                createAccount.ShowDialog(); // modal login
            }
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
