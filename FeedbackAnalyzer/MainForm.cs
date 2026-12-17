using System;
using System.Windows.Forms;

namespace FeedbackAnalyzer
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            EchoTheme.StyleForm(this);
            // showPulse: false — без линии пульса; заголовок lblHeaderTitle редактируется прямо в конструкторе!
            EchoTheme.StyleHeaderPanel(pnlHeader, showPulse: false);
            EchoTheme.StylePrimaryButton(btnGuest, EchoTheme.AccentLime, EchoTheme.AccentTurquoise, 12);
            EchoTheme.StyleSecondaryButton(btnAdmin, EchoTheme.AccentSky, 12);
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            using (var clientForm = new ClientForm())
            {
                clientForm.ShowDialog();
            }
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    using (var adminForm = new AdminForm())
                    {
                        adminForm.ShowDialog();
                    }
                }
            }
        }
    }
}
