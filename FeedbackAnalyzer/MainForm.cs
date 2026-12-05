using System;
using System.Windows.Forms;

namespace FeedbackAnalyzer
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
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