using System;
using System.Windows.Forms;

namespace CyberSec_Final_Proj
{
    public partial class ConfirmEmail : Form
    {
        // Dito natin itatago yung data habang nasa form na ito
        private string receivedOTP;
        private string receivedEmail;

        // Binago natin ang Constructor para tumanggap ng OTP at Email
        public ConfirmEmail(string otp, string email)
        {
            InitializeComponent();
            this.receivedOTP = otp;
            this.receivedEmail = email;
        }

        // Button papuntang Verify.cs
        private void button1_Click(object sender, EventArgs e)
        {
            // IPASA natin ang OTP at Email sa Verify form
            // Siguraduhin na ang Verify.cs mo ay may constructor na tumatanggap ng (string, string)
            Verify verify = new Verify(receivedOTP, receivedEmail);
            verify.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}