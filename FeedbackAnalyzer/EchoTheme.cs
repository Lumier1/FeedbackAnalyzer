using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FeedbackAnalyzer
{
    /// <summary>
    /// Единая темная тема оформления EchoPulse (салатовый, бирюзовый, голубой).
    /// Реализована на стандартном GDI+ без сторонних библиотек.
    /// Все текстовые элементы шапок вынесены в конструктор Visual Studio для свободного редактирования.
    /// </summary>
    public static class EchoTheme
    {
        // Основная темная палитра
        public static readonly Color BgDark = Color.FromArgb(11, 17, 27);           // #0B111B — основной фон
        public static readonly Color BgHeader = Color.FromArgb(14, 23, 37);         // #0E1725 — шапка
        public static readonly Color BgCard = Color.FromArgb(18, 28, 43);           // #121C2B — карточки / панели
        public static readonly Color BgCardAlt = Color.FromArgb(22, 34, 53);        // #162235 — четные строки таблицы
        public static readonly Color BgInput = Color.FromArgb(13, 21, 34);          // #0D1522 — поля ввода
        public static readonly Color BorderSubtle = Color.FromArgb(35, 55, 82);     // #233752 — мягкая рамка

        // Фирменные акценты EchoPulse (салатовый, бирюзовый, голубой)
        public static readonly Color AccentLime = Color.FromArgb(124, 255, 107);    // #7CFF6B — салатовый
        public static readonly Color AccentTurquoise = Color.FromArgb(20, 224, 200);// #14E0C8 — бирюзовый
        public static readonly Color AccentSky = Color.FromArgb(56, 189, 248);      // #38BDF8 — голубой

        // Текст и статусы
        public static readonly Color TextPrimary = Color.FromArgb(234, 246, 255);   // #EAF6FF
        public static readonly Color TextMuted = Color.FromArgb(138, 168, 198);     // #8AA8C6
        public static readonly Color TextOnAccent = Color.FromArgb(7, 19, 26);      // #07131A

        // Критические отзывы (оценка 1–2)
        public static readonly Color CriticalRowBg = Color.FromArgb(58, 24, 38);    // #3A1826
        public static readonly Color CriticalRowSel = Color.FromArgb(92, 34, 56);   // #5C2238
        public static readonly Color CriticalAccent = Color.FromArgb(255, 117, 148);// #FF7594
        public static readonly Color CriticalText = Color.FromArgb(255, 196, 210);  // #FFC4D2

        public static readonly Color SelectionBg = Color.FromArgb(21, 71, 89);      // #154759

        // Создание скругленного прямоугольника для GDI+
        public static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            if (d <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Базовая настройка темного окна
        public static void StyleForm(Form form)
        {
            form.BackColor = BgDark;
            form.ForeColor = TextPrimary;
        }

        /// <summary>
        /// Оформляет фон шапки (градиент + нижняя неоновая линия).
        /// Весь текст внутри шапки задается обычными Label в конструкторе Visual Studio!
        /// Если захочется вернуть линию пульса на какой-либо форме, передайте showPulse: true.
        /// </summary>
        public static void StyleHeaderPanel(Panel headerPanel, bool showPulse = false)
        {
            headerPanel.BackColor = BgHeader;
            EnableDoubleBuffering(headerPanel);
            headerPanel.Resize += (s, e) => headerPanel.Invalidate();

            // Делаем все дочерние Label прозрачными, чтобы сквозь них был виден градиент шапки
            foreach (Control child in headerPanel.Controls)
            {
                if (child is Label)
                {
                    child.BackColor = Color.Transparent;
                }
            }

            headerPanel.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = headerPanel.ClientRectangle;
                if (rect.Width <= 0 || rect.Height <= 0) return;

                // Темный градиентный фон шапки
                using (var bgBrush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(16, 28, 46),
                    Color.FromArgb(10, 16, 26),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(bgBrush, rect);
                }

                if (showPulse)
                {
                    DrawPulseWave(g, rect);
                }

                // Нижняя градиентная линия (салатовый -> бирюзовый -> голубой)
                var lineRect = new Rectangle(0, rect.Height - 3, rect.Width, 3);
                using (var lineBrush = new LinearGradientBrush(lineRect, AccentLime, AccentSky, LinearGradientMode.Horizontal))
                {
                    var blend = new ColorBlend
                    {
                        Colors = new[] { AccentLime, AccentTurquoise, AccentSky },
                        Positions = new[] { 0f, 0.5f, 1f }
                    };
                    lineBrush.InterpolationColors = blend;
                    g.FillRectangle(lineBrush, lineRect);
                }
            };
        }

        private static void DrawPulseWave(Graphics g, Rectangle rect)
        {
            int waveStartX = Math.Max(rect.Width - 240, rect.Width / 2);
            int waveEndX = rect.Width - 20;
            if (waveEndX - waveStartX < 80) return;

            int midY = rect.Height / 2;
            int w = waveEndX - waveStartX;

            PointF[] pts =
            {
                new PointF(waveStartX, midY),
                new PointF(waveStartX + w * 0.16f, midY),
                new PointF(waveStartX + w * 0.24f, midY - 7),
                new PointF(waveStartX + w * 0.31f, midY + 5),
                new PointF(waveStartX + w * 0.40f, midY),
                new PointF(waveStartX + w * 0.48f, midY),
                new PointF(waveStartX + w * 0.54f, midY - 20),
                new PointF(waveStartX + w * 0.61f, midY + 16),
                new PointF(waveStartX + w * 0.68f, midY - 10),
                new PointF(waveStartX + w * 0.74f, midY + 4),
                new PointF(waveStartX + w * 0.80f, midY),
                new PointF(waveEndX, midY)
            };

            using (var glowPen = new Pen(Color.FromArgb(40, AccentTurquoise), 5.5f))
            {
                glowPen.LineJoin = LineJoin.Round;
                glowPen.StartCap = LineCap.Round;
                glowPen.EndCap = LineCap.Round;
                g.DrawLines(glowPen, pts);
            }

            var waveRect = new Rectangle(waveStartX, 0, Math.Max(w, 1), Math.Max(rect.Height, 1));
            using (var waveBrush = new LinearGradientBrush(waveRect, AccentLime, AccentSky, LinearGradientMode.Horizontal))
            {
                var blend = new ColorBlend
                {
                    Colors = new[] { Color.FromArgb(40, AccentLime), AccentLime, AccentTurquoise, AccentSky, Color.FromArgb(40, AccentSky) },
                    Positions = new[] { 0f, 0.28f, 0.55f, 0.82f, 1f }
                };
                waveBrush.InterpolationColors = blend;

                using (var pen = new Pen(waveBrush, 2.1f))
                {
                    pen.LineJoin = LineJoin.Round;
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLines(pen, pts);
                }
            }
        }

        // Скругленная темная карточка с тонкой рамкой и верхней акцентной полосой
        public static void StyleCardPanel(Panel panel, Color? topAccentColor = null, int radius = 12)
        {
            panel.BackColor = BgCard;
            EnableDoubleBuffering(panel);
            panel.Resize += (s, e) => panel.Invalidate();

            panel.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                if (rect.Width <= 2 || rect.Height <= 2) return;

                using (var path = CreateRoundedPath(rect, radius))
                using (var fill = new SolidBrush(BgCard))
                using (var border = new Pen(BorderSubtle, 1.2f))
                {
                    g.FillPath(fill, path);
                    g.DrawPath(border, path);
                }

                if (topAccentColor.HasValue)
                {
                    var topBar = new Rectangle(12, 0, Math.Max(panel.Width - 24, 10), 3);
                    using (var accentBrush = new SolidBrush(topAccentColor.Value))
                    {
                        g.FillRectangle(accentBrush, topBar);
                    }
                }
            };
        }

        // Главная кнопка с градиентом (салатовый -> бирюзовый) и плавным hover
        public static void StylePrimaryButton(Button btn, Color colorStart, Color colorEnd, int radius = 10)
        {
            ApplyCustomButton(btn, true, colorStart, colorEnd, Color.Transparent, TextOnAccent, radius);
        }

        // Вторичная темная кнопка с неоновой рамкой (голубой / бирюзовый)
        public static void StyleSecondaryButton(Button btn, Color borderAccent, int radius = 10)
        {
            ApplyCustomButton(btn, false, BgCardAlt, BgCard, borderAccent, TextPrimary, radius);
        }

        private static void ApplyCustomButton(
            Button btn,
            bool isGradientPrimary,
            Color c1,
            Color c2,
            Color borderColor,
            Color textColor,
            int radius)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = BgDark;
            btn.ForeColor = textColor;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            EnableDoubleBuffering(btn);

            bool isHovered = false;
            bool isPressed = false;

            btn.MouseEnter += (s, e) => { isHovered = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { isHovered = false; isPressed = false; btn.Invalidate(); };
            btn.MouseDown += (s, e) => { isPressed = true; btn.Invalidate(); };
            btn.MouseUp += (s, e) => { isPressed = false; btn.Invalidate(); };
            btn.SizeChanged += (s, e) => UpdateButtonRegion(btn, radius);
            UpdateButtonRegion(btn, radius);

            btn.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                Rectangle fullRect = btn.ClientRectangle;
                Rectangle rect = new Rectangle(1, 1, fullRect.Width - 3, fullRect.Height - 3);
                if (rect.Width <= 2 || rect.Height <= 2) return;

                using (var bgClear = new SolidBrush(btn.Parent != null ? btn.Parent.BackColor : BgDark))
                {
                    g.FillRectangle(bgClear, fullRect);
                }

                using (var path = CreateRoundedPath(rect, radius))
                {
                    if (isGradientPrimary)
                    {
                        Color start = isPressed ? BlendColor(c1, Color.Black, 0.18f) : (isHovered ? BlendColor(c1, Color.White, 0.14f) : c1);
                        Color end = isPressed ? BlendColor(c2, Color.Black, 0.18f) : (isHovered ? BlendColor(c2, Color.White, 0.14f) : c2);

                        using (var brush = new LinearGradientBrush(rect, start, end, LinearGradientMode.Horizontal))
                        {
                            g.FillPath(brush, path);
                        }
                    }
                    else
                    {
                        Color fillCol = isPressed
                            ? BlendColor(borderColor, BgDark, 0.72f)
                            : (isHovered ? BlendColor(borderColor, BgCardAlt, 0.80f) : BgCardAlt);

                        using (var brush = new SolidBrush(fillCol))
                        {
                            g.FillPath(brush, path);
                        }

                        float penW = isHovered ? 2.0f : 1.5f;
                        Color penCol = isHovered ? BlendColor(borderColor, Color.White, 0.2f) : borderColor;
                        using (var pen = new Pen(penCol, penW))
                        {
                            g.DrawPath(pen, path);
                        }
                    }
                }

                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var textBrush = new SolidBrush(btn.Enabled ? textColor : TextMuted))
                {
                    g.DrawString(btn.Text, btn.Font, textBrush, fullRect, sf);
                }
            };
        }

        private static void UpdateButtonRegion(Button btn, int radius)
        {
            if (btn.Width <= 4 || btn.Height <= 4) return;
            var rect = new Rectangle(0, 0, btn.Width, btn.Height);
            using (var path = CreateRoundedPath(rect, radius))
            {
                btn.Region = new Region(path);
            }
        }

        /// <summary>
        /// Оформление TextBox в темную скругленную рамку с полной прорисовкой всех 4 сторон.
        /// Внутренний TextBox не перекрывает нижнюю границу рамки.
        /// </summary>
        public static Panel StyleTextBox(TextBox txt, Color focusBorderColor)
        {
            Control parent = txt.Parent;
            Point origLoc = txt.Location;
            Size origSize = txt.Size;
            AnchorStyles origAnchor = txt.Anchor;
            int origTabIndex = txt.TabIndex;

            int wrapperHeight = txt.Multiline ? origSize.Height : Math.Max(origSize.Height, 36);

            var wrapper = new Panel
            {
                Location = origLoc,
                Size = new Size(origSize.Width, wrapperHeight),
                Anchor = origAnchor,
                BackColor = parent != null ? parent.BackColor : BgCard,
                TabIndex = origTabIndex,
                TabStop = false,
                Cursor = Cursors.IBeam
            };
            EnableDoubleBuffering(wrapper);

            bool isFocused = false;

            txt.BorderStyle = BorderStyle.None;
            txt.BackColor = BgInput;
            txt.ForeColor = TextPrimary;

            Action layoutInnerTextBox = () =>
            {
                if (txt.Multiline)
                {
                    txt.Location = new Point(10, 8);
                    txt.Size = new Size(
                        Math.Max(wrapper.Width - 20, 20),
                        Math.Max(wrapper.Height - 16, 20));
                }
                else
                {
                    int textH = txt.PreferredHeight;
                    int y = Math.Max(4, (wrapper.Height - textH) / 2);
                    txt.Location = new Point(11, y);
                    txt.Size = new Size(Math.Max(wrapper.Width - 22, 20), textH);
                }
            };

            txt.Dock = DockStyle.None;
            txt.Anchor = AnchorStyles.None;

            txt.Enter += (s, e) => { isFocused = true; wrapper.Invalidate(); };
            txt.Leave += (s, e) => { isFocused = false; wrapper.Invalidate(); };
            wrapper.Click += (s, e) => txt.Focus();
            wrapper.Resize += (s, e) =>
            {
                layoutInnerTextBox();
                wrapper.Invalidate();
            };

            wrapper.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Очищаем углы фоном родительской карточки
                Color outerBg = wrapper.Parent != null ? wrapper.Parent.BackColor : BgCard;
                using (var outerBrush = new SolidBrush(outerBg))
                {
                    g.FillRectangle(outerBrush, wrapper.ClientRectangle);
                }

                // Рисуем скругленный прямоугольник с отступом 1px, чтобы все 4 стороны не обрезались
                var rect = new Rectangle(1, 1, wrapper.Width - 3, wrapper.Height - 3);
                if (rect.Width <= 2 || rect.Height <= 2) return;

                using (var path = CreateRoundedPath(rect, 8))
                using (var fill = new SolidBrush(BgInput))
                using (var pen = new Pen(isFocused ? focusBorderColor : BorderSubtle, isFocused ? 1.7f : 1.2f))
                {
                    g.FillPath(fill, path);
                    g.DrawPath(pen, path);
                }
            };

            if (parent != null)
            {
                parent.Controls.Remove(txt);
                wrapper.Controls.Add(txt);
                parent.Controls.Add(wrapper);
                layoutInnerTextBox();
                wrapper.BringToFront();
            }

            return wrapper;
        }

        // Оформление ComboBox в темном стиле с бирюзовой подсветкой выбранного пункта
        public static void StyleComboBox(ComboBox cmb)
        {
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = BgInput;
            cmb.ForeColor = TextPrimary;
            cmb.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point, ((byte)(204)));
            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.ItemHeight = 28;
            cmb.DrawItem -= DrawDarkComboBoxItem;
            cmb.DrawItem += DrawDarkComboBoxItem;
        }

        private static void DrawDarkComboBoxItem(object sender, DrawItemEventArgs e)
        {
            var cmb = sender as ComboBox;
            if (cmb == null) return;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color back = !cmb.Enabled
                ? Color.FromArgb(20, 28, 40)
                : (isSelected ? SelectionBg : BgInput);
            Color fore = !cmb.Enabled
                ? TextMuted
                : (isSelected ? AccentLime : TextPrimary);

            using (var bgBrush = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }

            string text = (e.Index >= 0 && e.Index < cmb.Items.Count)
                ? cmb.GetItemText(cmb.Items[e.Index])
                : string.Empty;

            var textRect = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                text,
                e.Font,
                textRect,
                fore,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        // Темная современная таблица DataGridView с переносом строк и прокруткой
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = BgCard;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(30, 48, 72);
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.ScrollBars = ScrollBars.Both;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 22, 36);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = AccentTurquoise;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(13, 22, 36);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = AccentTurquoise;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold, GraphicsUnit.Point, ((byte)(204)));
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.RowTemplate.Height = 36;
            dgv.RowTemplate.MinimumHeight = 36;
            dgv.DefaultCellStyle.BackColor = BgCard;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = SelectionBg;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.75f, FontStyle.Regular, GraphicsUnit.Point, ((byte)(204)));
            dgv.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = BgCardAlt;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = SelectionBg;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            EnableDoubleBuffering(dgv);
        }

        public static void EnableDoubleBuffering(Control control)
        {
            try
            {
                var prop = typeof(Control).GetProperty(
                    "DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (prop != null)
                {
                    prop.SetValue(control, true, null);
                }
            }
            catch
            {
            }
        }

        private static Color BlendColor(Color a, Color b, float amount)
        {
            int r = (int)(a.R + (b.R - a.R) * amount);
            int g = (int)(a.G + (b.G - a.G) * amount);
            int bl = (int)(a.B + (b.B - a.B) * amount);
            return Color.FromArgb(
                Math.Max(0, Math.Min(255, r)),
                Math.Max(0, Math.Min(255, g)),
                Math.Max(0, Math.Min(255, bl)));
        }
    }
}
