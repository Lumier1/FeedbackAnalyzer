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
            SetupControls();
            LoadData();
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

        // Подсветка критических отзывов (оценка 1–2) светло-красным цветом
        private void dgvReviews_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvReviews.Rows)
            {
                var review = row.DataBoundItem as Review;
                if (review != null && review.Rating <= 2)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                }
            }
        }

        private void UpdateAnalytics()
        {
            var sb = new StringBuilder();
            double overallAvg = ReviewAnalytics.CalculateAverageRating(allReviews);
            List<Review> criticalList = ReviewAnalytics.GetCriticalReviews(allReviews);

            sb.AppendLine("=== ОБЩАЯ СТАТИСТИКА ЛОЯЛЬНОСТИ ===");
            sb.AppendLine(string.Format("Всего отзывов: {0}  |  Общая средняя оценка: {1}  |  Критических (1-2): {2}",
                allReviews.Count,
                allReviews.Count > 0 ? overallAvg.ToString("F2") + " / 5.00" : "нет данных",
                criticalList.Count));
            sb.AppendLine();
            sb.AppendLine("=== СРЕДНЯЯ ОЦЕНКА ПО КАТЕГОРИЯМ ===");

            foreach (string cat in ReviewAnalytics.Categories)
            {
                int count;
                double avg = ReviewAnalytics.CalculateAverageByCategory(allReviews, cat, out count);
                string avgText = count > 0 ? avg.ToString("F2") : "нет данных";
                sb.AppendLine(string.Format("• {0,-18} — средний балл: {1,-10} (отзывов: {2})",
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