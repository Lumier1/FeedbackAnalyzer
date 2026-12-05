using System;
using System.Windows.Forms;

namespace FeedbackAnalyzer
{
    public partial class LoginForm : Form
    {
        private const string AdminPassword = "1234лол";

        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin; // Вход по клавише Enter
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == AdminPassword)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный пароль! Доступ к панели администратора запрещен.",
                    "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}