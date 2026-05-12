using System;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Security.Cryptography;
using System.Net;
using System.Net.Mail;

namespace CyberSec_Final_Proj
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        // Layer 1: Hashing Security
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

        // Layer 2: Email Security (OTP)
        private void SendOTPEmail(string recipientEmail, string firstName, string otp)
        {
            try
            {
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential("joshycarovlogs@gmail.com", "dndddcbqnhtvqnye"),
                    EnableSsl = true
                };

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("joshycarovlogs@gmail.com", "PacketVault Security");
                mail.To.Add(recipientEmail);
                mail.Subject = "PacketVault Verification Code";
                mail.Body = $"Hi {firstName},\n\nWelcome to PacketVault! Your 6-digit verification code is: {otp}\n\nStay secure,\nCyberSec Team";

                client.Send(mail);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Email Error: " + ex.Message);
            }
        }

        // Layer 3: Sign Up Action with Captcha Overlay
        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Validation kung may laman lahat
            if (string.IsNullOrEmpty(txtFirstName.Text) || string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please fill up all fields!", "System Message");
                return;
            }

            // 2. TATAWAGIN NA NATIN YUNG CaptchaPopup.cs MO
            using (CaptchaPopup captchaForm = new CaptchaPopup())
            {
                // Ipapakita ang popup sa gitna ng SignUp form
                if (captchaForm.ShowDialog() == DialogResult.OK && captchaForm.IsVerified)
                {
                    // 3. PAG TAMA ANG CAPTCHA, PROCEED SA DB AT EMAIL
                    try
                    {
                        using (MySqlConnection conn = DbConfig.GetConnection())
                        {
                            conn.Open();
                            string hashedPass = ComputeHash(txtPassword.Text);

                            string sql = "INSERT INTO tbl_users (username, email, password_hash, role, is_verified, account_status) " +
                                         "VALUES (@uname, @email, @hash, 'User', 0, 'Pending')";

                            MySqlCommand cmd = new MySqlCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@uname", txtEmail.Text);
                            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                            cmd.Parameters.AddWithValue("@hash", hashedPass);

                            int result = cmd.ExecuteNonQuery();

                            if (result > 0)
                            {
                                Random rand = new Random();
                                string myOTP = rand.Next(100000, 999999).ToString();

                                SendOTPEmail(txtEmail.Text, txtFirstName.Text, myOTP);

                                // Lipat na sa next step
                                ConfirmEmail confirm = new ConfirmEmail(myOTP, txtEmail.Text);
                                confirm.Show();
                                this.Hide();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("DB Error: " + ex.Message);
                    }
                }
                else
                {
                    // Kung kinancel o maling captcha
                    // MessageBox.Show("Verification failed or cancelled.");
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }
    }
}