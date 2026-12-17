
namespace FeedbackAnalyzer
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblLegend = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.chkOnlyCritical = new System.Windows.Forms.CheckBox();
            this.cmbFilterRating = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblFiltersTitle = new System.Windows.Forms.Label();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKpiTotal = new System.Windows.Forms.Panel();
            this.lblKpiTotalValue = new System.Windows.Forms.Label();
            this.lblKpiTotalCaption = new System.Windows.Forms.Label();
            this.pnlKpiAvg = new System.Windows.Forms.Panel();
            this.lblKpiAvgValue = new System.Windows.Forms.Label();
            this.lblKpiAvgCaption = new System.Windows.Forms.Label();
            this.pnlKpiCritical = new System.Windows.Forms.Panel();
            this.lblKpiCriticalValue = new System.Windows.Forms.Label();
            this.lblKpiCriticalCaption = new System.Windows.Forms.Label();
            this.pnlTableWrap = new System.Windows.Forms.Panel();
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.txtStats = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlReviewDetail = new System.Windows.Forms.Panel();
            this.txtReviewDetail = new System.Windows.Forms.TextBox();
            this.lblReviewDetailTitle = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbSort = new System.Windows.Forms.ComboBox();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.tlpKpi.SuspendLayout();
            this.pnlKpiTotal.SuspendLayout();
            this.pnlKpiAvg.SuspendLayout();
            this.pnlKpiCritical.SuspendLayout();
            this.pnlTableWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
            this.tlpBottom.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlReviewDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(23)))), ((int)(((byte)(37)))));
            this.pnlHeader.Controls.Add(this.lblHeaderSub);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1160, 74);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoSize = true;
            this.lblHeaderSub.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(168)))), ((int)(((byte)(198)))));
            this.lblHeaderSub.Location = new System.Drawing.Point(21, 43);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(387, 17);
            this.lblHeaderSub.TabIndex = 1;
            this.lblHeaderSub.Text = "Панель администратора  •  Мониторинг отзывов и лояльности";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.lblHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(256, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "EchoPulse — Аналитика";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(28)))), ((int)(((byte)(43)))));
            this.pnlSidebar.Controls.Add(this.cmbSort);
            this.pnlSidebar.Controls.Add(this.label4);
            this.pnlSidebar.Controls.Add(this.lblLegend);
            this.pnlSidebar.Controls.Add(this.btnRefresh);
            this.pnlSidebar.Controls.Add(this.btnReset);
            this.pnlSidebar.Controls.Add(this.chkOnlyCritical);
            this.pnlSidebar.Controls.Add(this.cmbFilterRating);
            this.pnlSidebar.Controls.Add(this.label2);
            this.pnlSidebar.Controls.Add(this.cmbFilterCategory);
            this.pnlSidebar.Controls.Add(this.label1);
            this.pnlSidebar.Controls.Add(this.lblFiltersTitle);
            this.pnlSidebar.Location = new System.Drawing.Point(16, 90);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(238, 594);
            this.pnlSidebar.TabIndex = 1;
            // 
            // lblLegend
            // 
            this.lblLegend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLegend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(168)))), ((int)(((byte)(198)))));
            this.lblLegend.Location = new System.Drawing.Point(18, 480);
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Size = new System.Drawing.Size(202, 96);
            this.lblLegend.TabIndex = 8;
            this.lblLegend.Text = "Подсказка:\r\n■ Бордовый — оценка 1–2\r\n■ Клик по строке — полный текст\r\n■ База данных" +
    ": feedback.db";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(224)))), ((int)(((byte)(200)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(19)))), ((int)(((byte)(26)))));
            this.btnRefresh.Location = new System.Drawing.Point(18, 320);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(202, 44);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "Обновить данные";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(53)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnReset.Location = new System.Drawing.Point(18, 262);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(202, 44);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Сбросить фильтры";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // chkOnlyCritical
            // 
            this.chkOnlyCritical.AutoSize = true;
            this.chkOnlyCritical.BackColor = System.Drawing.Color.Transparent;
            this.chkOnlyCritical.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkOnlyCritical.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkOnlyCritical.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(165)))));
            this.chkOnlyCritical.Location = new System.Drawing.Point(18, 214);
            this.chkOnlyCritical.Name = "chkOnlyCritical";
            this.chkOnlyCritical.Size = new System.Drawing.Size(191, 21);
            this.chkOnlyCritical.TabIndex = 5;
            this.chkOnlyCritical.Text = "Только критические (1–2)";
            this.chkOnlyCritical.UseVisualStyleBackColor = false;
            // 
            // cmbFilterRating
            // 
            this.cmbFilterRating.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(34)))));
            this.cmbFilterRating.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterRating.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbFilterRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.cmbFilterRating.FormattingEnabled = true;
            this.cmbFilterRating.Location = new System.Drawing.Point(18, 158);
            this.cmbFilterRating.Name = "cmbFilterRating";
            this.cmbFilterRating.Size = new System.Drawing.Size(202, 25);
            this.cmbFilterRating.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.label2.Location = new System.Drawing.Point(18, 134);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Оценка:";
            // 
            // cmbFilterCategory
            // 
            this.cmbFilterCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(34)))));
            this.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbFilterCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.cmbFilterCategory.FormattingEnabled = true;
            this.cmbFilterCategory.Location = new System.Drawing.Point(18, 80);
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            this.cmbFilterCategory.Size = new System.Drawing.Size(202, 25);
            this.cmbFilterCategory.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(224)))), ((int)(((byte)(200)))));
            this.label1.Location = new System.Drawing.Point(18, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Категория:";
            // 
            // lblFiltersTitle
            // 
            this.lblFiltersTitle.AutoSize = true;
            this.lblFiltersTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFiltersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblFiltersTitle.Location = new System.Drawing.Point(18, 18);
            this.lblFiltersTitle.Name = "lblFiltersTitle";
            this.lblFiltersTitle.Size = new System.Drawing.Size(76, 20);
            this.lblFiltersTitle.TabIndex = 0;
            this.lblFiltersTitle.Text = "Фильтры";
            // 
            // tlpKpi
            // 
            this.tlpKpi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpKpi.BackColor = System.Drawing.Color.Transparent;
            this.tlpKpi.ColumnCount = 3;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpKpi.Controls.Add(this.pnlKpiTotal, 0, 0);
            this.tlpKpi.Controls.Add(this.pnlKpiAvg, 1, 0);
            this.tlpKpi.Controls.Add(this.pnlKpiCritical, 2, 0);
            this.tlpKpi.Location = new System.Drawing.Point(268, 90);
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Size = new System.Drawing.Size(876, 78);
            this.tlpKpi.TabIndex = 2;
            // 
            // pnlKpiTotal
            // 
            this.pnlKpiTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(28)))), ((int)(((byte)(43)))));
            this.pnlKpiTotal.Controls.Add(this.lblKpiTotalValue);
            this.pnlKpiTotal.Controls.Add(this.lblKpiTotalCaption);
            this.pnlKpiTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiTotal.Location = new System.Drawing.Point(0, 0);
            this.pnlKpiTotal.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlKpiTotal.Name = "pnlKpiTotal";
            this.pnlKpiTotal.Size = new System.Drawing.Size(283, 78);
            this.pnlKpiTotal.TabIndex = 0;
            // 
            // lblKpiTotalValue
            // 
            this.lblKpiTotalValue.AutoSize = true;
            this.lblKpiTotalValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblKpiTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblKpiTotalValue.Location = new System.Drawing.Point(14, 32);
            this.lblKpiTotalValue.Name = "lblKpiTotalValue";
            this.lblKpiTotalValue.Size = new System.Drawing.Size(33, 37);
            this.lblKpiTotalValue.TabIndex = 1;
            this.lblKpiTotalValue.Text = "0";
            // 
            // lblKpiTotalCaption
            // 
            this.lblKpiTotalCaption.AutoSize = true;
            this.lblKpiTotalCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblKpiTotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(168)))), ((int)(((byte)(198)))));
            this.lblKpiTotalCaption.Location = new System.Drawing.Point(16, 12);
            this.lblKpiTotalCaption.Name = "lblKpiTotalCaption";
            this.lblKpiTotalCaption.Size = new System.Drawing.Size(98, 17);
            this.lblKpiTotalCaption.TabIndex = 0;
            this.lblKpiTotalCaption.Text = "Всего отзывов";
            // 
            // pnlKpiAvg
            // 
            this.pnlKpiAvg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(28)))), ((int)(((byte)(43)))));
            this.pnlKpiAvg.Controls.Add(this.lblKpiAvgValue);
            this.pnlKpiAvg.Controls.Add(this.lblKpiAvgCaption);
            this.pnlKpiAvg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiAvg.Location = new System.Drawing.Point(297, 0);
            this.pnlKpiAvg.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pnlKpiAvg.Name = "pnlKpiAvg";
            this.pnlKpiAvg.Size = new System.Drawing.Size(279, 78);
            this.pnlKpiAvg.TabIndex = 1;
            // 
            // lblKpiAvgValue
            // 
            this.lblKpiAvgValue.AutoSize = true;
            this.lblKpiAvgValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblKpiAvgValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(255)))), ((int)(((byte)(107)))));
            this.lblKpiAvgValue.Location = new System.Drawing.Point(14, 32);
            this.lblKpiAvgValue.Name = "lblKpiAvgValue";
            this.lblKpiAvgValue.Size = new System.Drawing.Size(72, 37);
            this.lblKpiAvgValue.TabIndex = 1;
            this.lblKpiAvgValue.Text = "0.00";
            // 
            // lblKpiAvgCaption
            // 
            this.lblKpiAvgCaption.AutoSize = true;
            this.lblKpiAvgCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblKpiAvgCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(168)))), ((int)(((byte)(198)))));
            this.lblKpiAvgCaption.Location = new System.Drawing.Point(16, 12);
            this.lblKpiAvgCaption.Name = "lblKpiAvgCaption";
            this.lblKpiAvgCaption.Size = new System.Drawing.Size(143, 17);
            this.lblKpiAvgCaption.TabIndex = 0;
            this.lblKpiAvgCaption.Text = "Общий средний балл";
            // 
            // pnlKpiCritical
            // 
            this.pnlKpiCritical.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(28)))), ((int)(((byte)(43)))));
            this.pnlKpiCritical.Controls.Add(this.lblKpiCriticalValue);
            this.pnlKpiCritical.Controls.Add(this.lblKpiCriticalCaption);
            this.pnlKpiCritical.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiCritical.Location = new System.Drawing.Point(590, 0);
            this.pnlKpiCritical.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlKpiCritical.Name = "pnlKpiCritical";
            this.pnlKpiCritical.Size = new System.Drawing.Size(286, 78);
            this.pnlKpiCritical.TabIndex = 2;
            // 
            // lblKpiCriticalValue
            // 
            this.lblKpiCriticalValue.AutoSize = true;
            this.lblKpiCriticalValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblKpiCriticalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(117)))), ((int)(((byte)(148)))));
            this.lblKpiCriticalValue.Location = new System.Drawing.Point(14, 32);
            this.lblKpiCriticalValue.Name = "lblKpiCriticalValue";
            this.lblKpiCriticalValue.Size = new System.Drawing.Size(33, 37);
            this.lblKpiCriticalValue.TabIndex = 1;
            this.lblKpiCriticalValue.Text = "0";
            // 
            // lblKpiCriticalCaption
            // 
            this.lblKpiCriticalCaption.AutoSize = true;
            this.lblKpiCriticalCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblKpiCriticalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(168)))), ((int)(((byte)(198)))));
            this.lblKpiCriticalCaption.Location = new System.Drawing.Point(16, 12);
            this.lblKpiCriticalCaption.Name = "lblKpiCriticalCaption";
            this.lblKpiCriticalCaption.Size = new System.Drawing.Size(120, 17);
            this.lblKpiCriticalCaption.TabIndex = 0;
            this.lblKpiCriticalCaption.Text = "Критических (1–2)";
            // 
            // pnlTableWrap
            // 
            this.pnlTableWrap.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTableWrap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(28)))), ((int)(((byte)(43)))));
            this.pnlTableWrap.Controls.Add(this.dgvReviews);
            this.pnlTableWrap.Location = new System.Drawing.Point(268, 180);
            this.pnlTableWrap.Name = "pnlTableWrap";
            this.pnlTableWrap.Padding = new System.Windows.Forms.Padding(8);
            this.pnlTableWrap.Size = new System.Drawing.Size(876, 320);
            this.pnlTableWrap.TabIndex = 3;
            // 
            // dgvReviews
            // 
            this.dgvReviews.AllowUserToAddRows = false;
            this.dgvReviews.AllowUserToDeleteRows = false;
            this.dgvReviews.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReviews.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReviews.Location = new System.Drawing.Point(8, 8);
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.ReadOnly = true;
            this.dgvReviews.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReviews.Size = new System.Drawing.Size(860, 304);
            this.dgvReviews.TabIndex = 0;
            // 
            // tlpBottom
            // 
            this.tlpBottom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpBottom.BackColor = System.Drawing.Color.Transparent;
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpBottom.Controls.Add(this.pnlStats, 0, 0);
            this.tlpBottom.Controls.Add(this.pnlReviewDetail, 1, 0);
            this.tlpBottom.Location = new System.Drawing.Point(268, 514);
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Size = new System.Drawing.Size(876, 170);
            this.tlpBottom.TabIndex = 4;
            // 
            // pnlStats
            // 
            this.pnlStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(28)))), ((int)(((byte)(43)))));
            this.pnlStats.Controls.Add(this.txtStats);
            this.pnlStats.Controls.Add(this.label3);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStats.Location = new System.Drawing.Point(0, 0);
            this.pnlStats.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(465, 170);
            this.pnlStats.TabIndex = 0;
            // 
            // txtStats
            // 
            this.txtStats.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(34)))));
            this.txtStats.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStats.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtStats.Location = new System.Drawing.Point(14, 38);
            this.txtStats.Multiline = true;
            this.txtStats.Name = "txtStats";
            this.txtStats.ReadOnly = true;
            this.txtStats.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtStats.Size = new System.Drawing.Size(437, 118);
            this.txtStats.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(255)))), ((int)(((byte)(107)))));
            this.label3.Location = new System.Drawing.Point(14, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(253, 19);
            this.label3.TabIndex = 0;
            this.label3.Text = "Аналитическая сводка по категориям";
            // 
            // pnlReviewDetail
            // 
            this.pnlReviewDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(28)))), ((int)(((byte)(43)))));
            this.pnlReviewDetail.Controls.Add(this.txtReviewDetail);
            this.pnlReviewDetail.Controls.Add(this.lblReviewDetailTitle);
            this.pnlReviewDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReviewDetail.Location = new System.Drawing.Point(481, 0);
            this.pnlReviewDetail.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlReviewDetail.Name = "pnlReviewDetail";
            this.pnlReviewDetail.Size = new System.Drawing.Size(395, 170);
            this.pnlReviewDetail.TabIndex = 1;
            // 
            // txtReviewDetail
            // 
            this.txtReviewDetail.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtReviewDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(34)))));
            this.txtReviewDetail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReviewDetail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtReviewDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.txtReviewDetail.Location = new System.Drawing.Point(14, 38);
            this.txtReviewDetail.Multiline = true;
            this.txtReviewDetail.Name = "txtReviewDetail";
            this.txtReviewDetail.ReadOnly = true;
            this.txtReviewDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReviewDetail.Size = new System.Drawing.Size(367, 118);
            this.txtReviewDetail.TabIndex = 1;
            // 
            // lblReviewDetailTitle
            // 
            this.lblReviewDetailTitle.AutoSize = true;
            this.lblReviewDetailTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblReviewDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(224)))), ((int)(((byte)(200)))));
            this.lblReviewDetailTitle.Location = new System.Drawing.Point(14, 12);
            this.lblReviewDetailTitle.Name = "lblReviewDetailTitle";
            this.lblReviewDetailTitle.Size = new System.Drawing.Size(233, 19);
            this.lblReviewDetailTitle.TabIndex = 0;
            this.lblReviewDetailTitle.Text = "Полный текст выбранного отзыва";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(255)))), ((int)(((byte)(107)))));
            this.label4.Location = new System.Drawing.Point(18, 384);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 15);
            this.label4.TabIndex = 9;
            this.label4.Text = "Сортировка:";
            // 
            // cmbSort
            // 
            this.cmbSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort.FormattingEnabled = true;
            this.cmbSort.Location = new System.Drawing.Point(18, 408);
            this.cmbSort.Name = "cmbSort";
            this.cmbSort.Size = new System.Drawing.Size(202, 21);
            this.cmbSort.TabIndex = 10;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(17)))), ((int)(((byte)(27)))));
            this.ClientSize = new System.Drawing.Size(1160, 700);
            this.Controls.Add(this.tlpBottom);
            this.Controls.Add(this.pnlTableWrap);
            this.Controls.Add(this.tlpKpi);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(980, 640);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Панель администратора — Аналитика EchoPulse";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.tlpKpi.ResumeLayout(false);
            this.pnlKpiTotal.ResumeLayout(false);
            this.pnlKpiTotal.PerformLayout();
            this.pnlKpiAvg.ResumeLayout(false);
            this.pnlKpiAvg.PerformLayout();
            this.pnlKpiCritical.ResumeLayout(false);
            this.pnlKpiCritical.PerformLayout();
            this.pnlTableWrap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            this.tlpBottom.ResumeLayout(false);
            this.pnlStats.ResumeLayout(false);
            this.pnlStats.PerformLayout();
            this.pnlReviewDetail.ResumeLayout(false);
            this.pnlReviewDetail.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblFiltersTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbFilterRating;
        private System.Windows.Forms.CheckBox chkOnlyCritical;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblLegend;
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private System.Windows.Forms.Panel pnlKpiTotal;
        private System.Windows.Forms.Label lblKpiTotalCaption;
        private System.Windows.Forms.Label lblKpiTotalValue;
        private System.Windows.Forms.Panel pnlKpiAvg;
        private System.Windows.Forms.Label lblKpiAvgCaption;
        private System.Windows.Forms.Label lblKpiAvgValue;
        private System.Windows.Forms.Panel pnlKpiCritical;
        private System.Windows.Forms.Label lblKpiCriticalCaption;
        private System.Windows.Forms.Label lblKpiCriticalValue;
        private System.Windows.Forms.Panel pnlTableWrap;
        private System.Windows.Forms.DataGridView dgvReviews;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtStats;
        private System.Windows.Forms.Panel pnlReviewDetail;
        private System.Windows.Forms.Label lblReviewDetailTitle;
        private System.Windows.Forms.TextBox txtReviewDetail;
        private System.Windows.Forms.ComboBox cmbSort;
        private System.Windows.Forms.Label label4;
    }
}
