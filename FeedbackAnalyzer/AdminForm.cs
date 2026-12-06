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
            EchoTheme.AttachPulseHeader(pnlHeader, "ECHOPULSE  //  АНАЛИТИКА", "Панель администратора  •  Мониторинг качества и критических отзывов", false);

            EchoTheme.StyleCardPanel(pnlSidebar, EchoTheme.AccentTurquoise, 12);
            EchoTheme.StyleCardPanel(pnlKpiTotal, EchoTheme.AccentSky, 10);
            EchoTheme.StyleCardPanel(pnlKpiAvg, EchoTheme.AccentLime, 10);
            EchoTheme.StyleCardPanel(pnlKpiCritical, EchoTheme.CriticalAccent, 10);
            EchoTheme.StyleCardPanel(pnlTableWrap, EchoTheme.AccentSky, 12);
            EchoTheme.StyleCardPanel(pnlStats, EchoTheme.AccentLime, 12);

            EchoTheme.StyleComboBox(cmbFilterCategory);
            EchoTheme.StyleComboBox(cmbFilterRating);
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

            dgvReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReviews.DataBindingComplete += dgvReviews_DataBindingComplete;

            cmbFilterCategory.SelectedIndexChanged += FilterChanged;
            cmbFilterRating.SelectedIndexChanged += FilterChanged;
            chkOnlyCritical.CheckedChanged += chkOnlyCritical_CheckedChanged;

            isInitializing = false;
        }

        private void LoadData()
        {
            allReviews = ReviewStorage.LoadReviews();
            ApplyFilters();
            UpdateAnalytics();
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

            List<Review> filtered = ReviewAnalytics.FilterReviews(
                allReviews, category, rating, chkOnlyCritical.Checked);

            dgvReviews.DataSource = null;
            dgvReviews.DataSource = filtered;
        }

        // Подсветка критических отзывов (оценка 1–2) и пропорции столбцов
        private void dgvReviews_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvReviews.Columns.Contains("DateText"))
                dgvReviews.Columns["DateText"].FillWeight = 13;
            if (dgvReviews.Columns.Contains("Author"))
                dgvReviews.Columns["Author"].FillWeight = 20;
            if (dgvReviews.Columns.Contains("Category"))
                dgvReviews.Columns["Category"].FillWeight = 19;
            if (dgvReviews.Columns.Contains("Rating"))
            {
                dgvReviews.Columns["Rating"].FillWeight = 10;
                dgvReviews.Columns["Rating"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvReviews.Columns.Contains("Comment"))
                dgvReviews.Columns["Comment"].FillWeight = 38;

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
            sb.AppendLine(string.Format("Общая лояльность: {0}   |   Всего отзывов: {1}   |   Критических (1–2): {2}",
                allReviews.Count > 0 ? overallAvg.ToString("F2") + " / 5.00" : "нет данных",
                allReviews.Count,
                criticalList.Count));
            sb.AppendLine(new string('─', 78));

            foreach (string cat in ReviewAnalytics.Categories)
            {
                int count;
                double avg = ReviewAnalytics.CalculateAverageByCategory(allReviews, cat, out count);
                string avgText = count > 0 ? avg.ToString("F2") + " / 5.00" : "нет данных";
                sb.AppendLine(string.Format("  ●  {0,-18}  │  Средний балл: {1,-12}  │  Отзывов: {2}",
                    cat, avgText, count));
            }

            txtStats.Text = sb.ToString();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            isInitializing = true;
            cmbFilterCategory.SelectedIndex = 0;
            cmbFilterRating.SelectedIndex = 0;
            cmbFilterRating.Enabled = true;
            chkOnlyCritical.Checked = false;
            isInitializing = false;

            ApplyFilters();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
