using System;
using System.Windows.Forms;

namespace CyberSec_Final_Proj
{
    public partial class Verify : Form
    {
        private string sentOTP;
        private string userEmail;

        // Constructor na tumatanggap ng data mula sa SignUp
        public Verify(string otp, string email)
        {
            InitializeComponent();
            this.sentOTP = otp;
            this.userEmail = email;
        }

        // Ito ang handler para sa Verify Button
        private void button1_Click(object sender, EventArgs e)
        {
            if (txtVerifyCode.Text == sentOTP)
            {
                MessageBox.Show("Email Verified Successfully!", "PacketVault");
                Login log = new Login();
                log.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Code. Check your email.");
            }
        }

        // Ito ang handler para sa Back to Login
        private void label1_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }
    }
}