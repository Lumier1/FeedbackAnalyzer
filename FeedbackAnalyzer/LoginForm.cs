using System;
using System.Windows.Forms;

namespace FeedbackAnalyzer
{
    public partial class LoginForm : Form
    {
        private const string AdminPassword = "admin123";

        public LoginForm()
        {
            InitializeComponent();
            ApplyTheme();
            this.AcceptButton = btnLogin; // Вход по клавише Enter
            txtPassword.UseSystemPasswordChar = true;
        }

        private void ApplyTheme()
        {
            EchoTheme.StyleForm(this);
            EchoTheme.AttachPulseHeader(pnlHeader, "АВТОРИЗАЦИЯ", "Панель доступа EchoPulse Admin", false);
            EchoTheme.StyleCardPanel(pnlCard, EchoTheme.AccentSky, 12);
            EchoTheme.StyleTextBox(txtPassword, EchoTheme.AccentTurquoise);
            EchoTheme.StylePrimaryButton(btnLogin, EchoTheme.AccentTurquoise, EchoTheme.AccentSky, 10);
            EchoTheme.StyleSecondaryButton(btnCancel, EchoTheme.AccentTurquoise, 10);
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
            txtPassword.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
