using System;
using System.Windows.Forms;

namespace FeedbackAnalyzer
{
    public partial class ClientForm : Form
    {
        public ClientForm()
        {
            InitializeComponent();
            ApplyTheme();
            InitializeFormDefaults();
        }

        private void ApplyTheme()
        {
            EchoTheme.StyleForm(this);
            EchoTheme.StyleHeaderPanel(pnlHeader, showPulse: false);
            EchoTheme.StyleCardPanel(pnlCard, EchoTheme.AccentTurquoise, 12);

            EchoTheme.StyleTextBox(txtAuthor, EchoTheme.AccentTurquoise);
            EchoTheme.StyleTextBox(txtDate, EchoTheme.AccentSky);
            EchoTheme.StyleTextBox(txtRating, EchoTheme.AccentLime);
            EchoTheme.StyleTextBox(txtComment, EchoTheme.AccentTurquoise);
            EchoTheme.StyleComboBox(cmbCategory);

            EchoTheme.StylePrimaryButton(btnSubmit, EchoTheme.AccentLime, EchoTheme.AccentTurquoise, 10);
            EchoTheme.StyleSecondaryButton(btnClose, EchoTheme.AccentSky, 10);
        }

        private void InitializeFormDefaults()
        {
            txtDate.Text = DateTime.Today.ToString("dd.MM.yyyy");
            txtComment.MaxLength = ReviewAnalytics.MaxCommentLength;
            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(ReviewAnalytics.Categories);
            cmbCategory.SelectedIndex = -1; // По умолчанию пусто, чтобы можно было проверить валидацию
            UpdateCharCounter();
        }

        private void txtComment_TextChanged(object sender, EventArgs e)
        {
            UpdateCharCounter();
        }

        private void UpdateCharCounter()
        {
            int len = txtComment.Text.Trim().Length;
            int max = ReviewAnalytics.MaxCommentLength;
            lblCharCount.Text = string.Format("{0} / {1} символов", len, max);

            if (len >= max)
                lblCharCount.ForeColor = EchoTheme.CriticalAccent;
            else if (len >= ReviewAnalytics.MinCommentLength)
                lblCharCount.ForeColor = EchoTheme.AccentLime;
            else
                lblCharCount.ForeColor = EchoTheme.TextMuted;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            DateTime parsedDate;
            int parsedRating;
            string errorMessage;

            string selectedCategory = cmbCategory.SelectedItem != null
                ? cmbCategory.SelectedItem.ToString()
                : string.Empty;

            bool isValid = ReviewAnalytics.ValidateReview(
                txtAuthor.Text,
                txtDate.Text,
                selectedCategory,
                txtRating.Text,
                txtComment.Text,
                out parsedDate,
                out parsedRating,
                out errorMessage);

            if (!isValid)
            {
                MessageBox.Show(errorMessage, "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newReview = new Review
            {
                Author = txtAuthor.Text.Trim(),
                Date = parsedDate,
                Category = selectedCategory,
                Rating = parsedRating,
                Comment = txtComment.Text.Trim()
            };

            try
            {
                ReviewStorage.SaveReview(newReview);
                MessageBox.Show("Спасибо! Ваш отзыв успешно сохранен.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Очищаем поля для нового отзыва
                txtAuthor.Clear();
                txtDate.Text = DateTime.Today.ToString("dd.MM.yyyy");
                cmbCategory.SelectedIndex = -1;
                txtRating.Clear();
                txtComment.Clear();
                UpdateCharCounter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить отзыв: " + ex.Message, "Ошибка файла",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }
    }
}
