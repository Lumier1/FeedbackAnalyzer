using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FeedbackAnalyzer
{
    public partial class AdminForm : Form
    {
        private List<Review> allReviews = new List<Review>();
        private bool isInitializing = true;

        public AdminForm()
        {
            InitializeComponent();
            ApplyTheme();
            SetupControls();
            LoadData();
        }

        private void ApplyTheme()
        {
            EchoTheme.StyleForm(this);
            EchoTheme.StyleHeaderPanel(pnlHeader, showPulse: false);

            EchoTheme.StyleCardPanel(pnlSidebar, EchoTheme.AccentTurquoise, 12);
            EchoTheme.StyleCardPanel(pnlKpiTotal, EchoTheme.AccentSky, 10);
            EchoTheme.StyleCardPanel(pnlKpiAvg, EchoTheme.AccentLime, 10);
            EchoTheme.StyleCardPanel(pnlKpiCritical, EchoTheme.CriticalAccent, 10);
            EchoTheme.StyleCardPanel(pnlTableWrap, EchoTheme.AccentSky, 12);
            EchoTheme.StyleCardPanel(pnlStats, EchoTheme.AccentLime, 12);
            EchoTheme.StyleCardPanel(pnlReviewDetail, EchoTheme.AccentTurquoise, 12);

            EchoTheme.StyleComboBox(cmbFilterCategory);
            EchoTheme.StyleComboBox(cmbFilterRating);
            EchoTheme.StyleComboBox(cmbSort);
            EchoTheme.StyleDataGridView(dgvReviews);

            EchoTheme.StyleSecondaryButton(btnReset, EchoTheme.AccentSky, 10);
            EchoTheme.StylePrimaryButton(btnRefresh, EchoTheme.AccentLime, EchoTheme.AccentTurquoise, 10);
        }

        private void SetupControls()
        {
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.Add("Все категории");
            cmbFilterCategory.Items.AddRange(ReviewAnalytics.Categories);
            cmbFilterCategory.SelectedIndex = 0;

            cmbFilterRating.Items.Clear();
            cmbFilterRating.Items.Add("Все оценки");
            for (int i = 1; i <= 5; i++)
                cmbFilterRating.Items.Add(i.ToString());
            cmbFilterRating.SelectedIndex = 0;
            cmbSort.Items.Clear();
            cmbSort.Items.Add("По умолчанию");
            cmbSort.Items.Add("Дата: сначала новые");
            cmbSort.Items.Add("Дата: сначала старые");
            cmbSort.Items.Add("Оценка: от 5 к 1");
            cmbSort.Items.Add("Оценка: от 1 к 5");
            cmbSort.SelectedIndex = 0;

            dgvReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReviews.DataBindingComplete += dgvReviews_DataBindingComplete;
            dgvReviews.SelectionChanged += dgvReviews_SelectionChanged;

            cmbFilterCategory.SelectedIndexChanged += FilterChanged;
            cmbFilterRating.SelectedIndexChanged += FilterChanged;
            cmbSort.SelectedIndexChanged += FilterChanged;
            chkOnlyCritical.CheckedChanged += chkOnlyCritical_CheckedChanged;

            isInitializing = false;
        }

        private void LoadData()
        {
            try
            {
                allReviews = ReviewStorage.LoadReviews();
                ApplyFilters();
                UpdateAnalytics();
            }
            catch (Exception ex)
            {
                allReviews = new List<Review>();
                ApplyFilters();
                UpdateAnalytics();
                MessageBox.Show(
                    "Не удалось загрузить отзывы из базы данных feedback.db:\n" + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (!isInitializing)
                ApplyFilters();
        }

        private void chkOnlyCritical_CheckedChanged(object sender, EventArgs e)
        {
            if (isInitializing)
                return;

            cmbFilterRating.Enabled = !chkOnlyCritical.Checked;
            if (chkOnlyCritical.Checked)
                cmbFilterRating.SelectedIndex = 0;

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string category = cmbFilterCategory.SelectedItem != null
                ? cmbFilterCategory.SelectedItem.ToString()
                : "Все категории";

            int? rating = null;
            if (cmbFilterRating.SelectedIndex > 0)
            {
                int parsed;
                if (int.TryParse(cmbFilterRating.SelectedItem.ToString(), out parsed))
                    rating = parsed;
            }

            string sortMode = cmbSort.SelectedItem != null
            ? cmbSort.SelectedItem.ToString()
            : "По умолчанию";

            List<Review> filtered = ReviewAnalytics.FilterReviews(
                allReviews, category, rating, chkOnlyCritical.Checked);
            filtered = ReviewAnalytics.SortReviews(filtered, sortMode);

            dgvReviews.DataSource = null;
            dgvReviews.DataSource = filtered;
            UpdateSelectedReviewDetail();
        }

        // Подсветка критических отзывов (оценка 1–2), перенос текста и пропорции столбцов
        private void dgvReviews_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvReviews.Columns.Contains("DateText"))
            {
                dgvReviews.Columns["DateText"].FillWeight = 12;
                dgvReviews.Columns["DateText"].MinimumWidth = 90;
            }
            if (dgvReviews.Columns.Contains("Author"))
            {
                dgvReviews.Columns["Author"].FillWeight = 18;
                dgvReviews.Columns["Author"].MinimumWidth = 115;
            }
            if (dgvReviews.Columns.Contains("Category"))
            {
                dgvReviews.Columns["Category"].FillWeight = 17;
                dgvReviews.Columns["Category"].MinimumWidth = 115;
            }
            if (dgvReviews.Columns.Contains("Rating"))
            {
                dgvReviews.Columns["Rating"].FillWeight = 9;
                dgvReviews.Columns["Rating"].MinimumWidth = 70;
                dgvReviews.Columns["Rating"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvReviews.Columns.Contains("Comment"))
            {
                dgvReviews.Columns["Comment"].FillWeight = 44;
                dgvReviews.Columns["Comment"].MinimumWidth = 240;
                dgvReviews.Columns["Comment"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }

            foreach (DataGridViewRow row in dgvReviews.Rows)
            {
                var review = row.DataBoundItem as Review;
                if (review == null)
                    continue;

                if (review.Rating <= 2)
                {
                    row.DefaultCellStyle.BackColor = EchoTheme.CriticalRowBg;
                    row.DefaultCellStyle.ForeColor = EchoTheme.CriticalText;
                    row.DefaultCellStyle.SelectionBackColor = EchoTheme.CriticalRowSel;
                    row.DefaultCellStyle.SelectionForeColor = Color.White;
                }
                else if (review.Rating == 5 && dgvReviews.Columns.Contains("Rating"))
                {
                    row.Cells["Rating"].Style.ForeColor = EchoTheme.AccentLime;
                }
            }

            UpdateSelectedReviewDetail();
        }

        private void dgvReviews_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelectedReviewDetail();
        }

        // Вывод полного текста выбранного отзыва с возможностью вертикальной прокрутки
        private void UpdateSelectedReviewDetail()
        {
            if (dgvReviews.CurrentRow == null)
            {
                txtReviewDetail.Text = "Выберите любой отзыв в таблице, чтобы прочитать его полный текст.";
                return;
            }

            var review = dgvReviews.CurrentRow.DataBoundItem as Review;
            if (review == null)
            {
                txtReviewDetail.Text = "Выберите любой отзыв в таблице, чтобы прочитать его полный текст.";
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine(string.Format("{0}  •  {1}  •  {2}  •  Оценка: {3}/5",
                review.Author, review.DateText, review.Category, review.Rating));
            sb.AppendLine();
            sb.Append(review.Comment);

            txtReviewDetail.Text = sb.ToString();
            txtReviewDetail.SelectionStart = 0;
            txtReviewDetail.ScrollToCaret();
        }

        private void UpdateAnalytics()
        {
            double overallAvg = ReviewAnalytics.CalculateAverageRating(allReviews);
            List<Review> criticalList = ReviewAnalytics.GetCriticalReviews(allReviews);

            // Обновляем верхние KPI-карточки
            lblKpiTotalValue.Text = allReviews.Count.ToString();
            lblKpiAvgValue.Text = allReviews.Count > 0 ? overallAvg.ToString("F2") + " / 5" : "—";
            lblKpiCriticalValue.Text = criticalList.Count.ToString();

            // Обновляем подробную текстовую сводку по категориям
            var sb = new StringBuilder();
            foreach (string cat in ReviewAnalytics.Categories)
            {
                int count;
                double avg = ReviewAnalytics.CalculateAverageByCategory(allReviews, cat, out count);
                string avgText = count > 0 ? avg.ToString("F2") + " / 5" : "нет данных";
                sb.AppendLine(string.Format("● {0,-16} │ {1,-10} │ отзывов: {2}",
                    cat, avgText, count));
            }

            txtStats.Text = sb.ToString().TrimEnd();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            isInitializing = true;
            cmbFilterCategory.SelectedIndex = 0;
            cmbFilterRating.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
            cmbFilterRating.Enabled = true;
            chkOnlyCritical.Checked = false;
            isInitializing = false;

            ApplyFilters();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AdminForm_Load(object sender, EventArgs e)
        {

        }
    }
}
