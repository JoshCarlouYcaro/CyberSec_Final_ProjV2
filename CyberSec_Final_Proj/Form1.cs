using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Security.Cryptography; // Kailangan ito para sa SHA256

namespace CyberSec_Final_Proj
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        // ===================================================
        // LAYER 1: HASHING (Dapat kapareho nito yung sa SignUp)
        // ===================================================
        private string ComputeHash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++) builder.Append(bytes[i].ToString("x2"));
                return builder.ToString();
            }
        }

        private void Login_Load(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e)
        {
            ForgotPass forgot = new ForgotPass();
            forgot.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            SignUp signup = new SignUp();
            signup.Show();
            this.Hide();
        }

        // ===================================================
        // LOGIN BUTTON (Updated with Hashing)
        // ===================================================
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    // 1. I-hash ang tinype na password ni user bago i-check sa DB
                    string hashedInput = ComputeHash(textBox2.Text);

                    // 2. SQL Query - Chine-check natin ang Hashed Password
                    // Note: Iniba ko yung status to 'Pending' o 'Active' depende sa logic niyo
                    string query = "SELECT * FROM tbl_users WHERE (username = @user OR email = @user) AND password_hash = @pass";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", textBox1.Text);
                    cmd.Parameters.AddWithValue("@pass", hashedInput); // HASHED PASS na ang gamit dito

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            MessageBox.Show("Login Successful! Welcome to PacketVault.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            PacketVault packetVault = new PacketVault();
                            packetVault.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username/Email or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}