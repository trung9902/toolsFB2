using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

public partial class fMain
{
    private ModernStatBanner modernStatBanner;
    private bool isModernThemeApplied = false;
    private bool allCheckedState = false;

    private void InitModernUI()
    {
        try
        {
            ApplyModernTheme();
            HookRealtimeStatEvents();
            RecalculateModernStats();
        }
        catch (Exception ex)
        {
            Console.WriteLine("[ModernUI] Init error: " + ex.Message);
        }
    }

    private void ApplyModernTheme()
    {
        if (isModernThemeApplied) return;
        isModernThemeApplied = true;

        // 1. Enable Double-Buffering across all critical controls to eliminate any flicker
        EnableDoubleBuffering(this);
        EnableDoubleBuffering(panel1);
        EnableDoubleBuffering(F5325785);
        EnableDoubleBuffering(FBA31BBA);
        EnableDoubleBuffering(statusStrip1);

        // 2. Hide legacy gradient line
        if (D7A63B91 != null)
        {
            D7A63B91.Visible = false;
        }

        // 3. Style Titlebar
        if (FBA31BBA != null)
        {
            FBA31BBA.BackColor = ModernTheme.Background;
            if (B526D03A != null)
            {
                B526D03A.ForeColor = ModernTheme.TextPrimary;
                B526D03A.Font = ModernTheme.FontTitle;
            }
        }

        // Style window control buttons
        StyleTitleButton(E836E3B2, ModernTheme.CardHover, Color.Transparent);
        StyleTitleButton(btnMaximize, ModernTheme.CardHover, Color.Transparent);
        StyleTitleButton(ADA8C634, ModernTheme.Danger, Color.Transparent);

        // 4. Style MenuStrip and ContextMenuStrip
        ModernToolStripRenderer modernRenderer = new ModernToolStripRenderer();
        if (D39C9728 != null)
        {
            D39C9728.Renderer = modernRenderer;
            D39C9728.BackColor = ModernTheme.Surface;
            D39C9728.ForeColor = ModernTheme.TextPrimary;
            D39C9728.Font = ModernTheme.FontUI;

            foreach (ToolStripItem item in D39C9728.Items)
            {
                item.ForeColor = ModernTheme.TextPrimary;
                item.Font = ModernTheme.FontUI;
            }
        }

        if (ctmsAcc != null)
        {
            ctmsAcc.Renderer = modernRenderer;
            ctmsAcc.BackColor = ModernTheme.Card;
            ctmsAcc.ForeColor = ModernTheme.TextPrimary;
            ctmsAcc.Font = ModernTheme.FontUI;
        }

        // 5. Style Panels & Toolbar
        if (panel1 != null)
        {
            panel1.BackColor = ModernTheme.Background;
        }

        // Action Buttons
        StyleButton(btnInteract, ModernTheme.Primary, ModernTheme.PrimaryHover, Color.White, ModernTheme.FontUIBold);
        
        if (metroButton1 != null)
        {
            metroButton1.Text = "Đóng Chromedriver";
            metroButton1.Width = 145;
            StyleButton(metroButton1, ModernTheme.Card, ModernTheme.Danger, ModernTheme.DangerText, ModernTheme.FontSmallBold);
        }

        StyleButton(CA9D953A, ModernTheme.Success, ModernTheme.SuccessBorder, Color.White, ModernTheme.FontSmallBold);

        // Small toolbar action buttons
        StyleSmallToolButton(AddFileAccount);
        StyleSmallToolButton(btnEditFile);
        StyleSmallToolButton(D1117A83);
        StyleSmallToolButton(btnLoadAcc);
        StyleSmallToolButton(BtnSearch);

        // Sub-panels
        StyleContainerPanel(plQuanLyThuMuc);
        StyleContainerPanel(DC993629);

        // Labels
        if (label1 != null) { label1.ForeColor = ModernTheme.TextSecondary; label1.Font = ModernTheme.FontUI; }
        if (label2 != null) { label2.ForeColor = ModernTheme.TextSecondary; label2.Font = ModernTheme.FontUI; }

        // Dropdowns & Inputs
        StyleComboBox(D38F4B00);
        StyleComboBox(FE921A1C);
        StyleComboBox(cbbSearch);
        StyleTextBox(txbSearch);

        // 6. Style StatusStrip
        if (statusStrip1 != null)
        {
            statusStrip1.BackColor = ModernTheme.Background;
            statusStrip1.ForeColor = ModernTheme.TextSecondary;
            statusStrip1.Font = ModernTheme.FontSmall;

            if (C3919999 != null) C3919999.ForeColor = ModernTheme.SuccessText;
            if (lblKey != null) lblKey.ForeColor = ModernTheme.Cyan;
            if (CC9D630E != null) CC9D630E.ForeColor = ModernTheme.TextPrimary;
            if (lblDateExpried != null) lblDateExpried.ForeColor = ModernTheme.TextSecondary;
            if (lblCountHighline != null) lblCountHighline.ForeColor = ModernTheme.Info;
            if (lblCountSelect != null) lblCountSelect.ForeColor = ModernTheme.SuccessText;
            if (lblCountTotal != null) lblCountTotal.ForeColor = ModernTheme.Indigo;
            if (D81D001E != null) D81D001E.ForeColor = ModernTheme.WarningText;
        }

        // 7. Inject Stat Banner & Adjust DataGridView layout
        if (modernStatBanner == null && panel1 != null && F5325785 != null)
        {
            modernStatBanner = new ModernStatBanner();
            modernStatBanner.Location = new Point(F5325785.Location.X, F5325785.Location.Y);
            modernStatBanner.Size = new Size(F5325785.Width, 52);
            modernStatBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            panel1.Controls.Add(modernStatBanner);

            // Shift DataGridView down to make room for stats banner
            int offset = 56;
            F5325785.Location = new Point(F5325785.Location.X, F5325785.Location.Y + offset);
            F5325785.Size = new Size(F5325785.Width, Math.Max(100, F5325785.Height - offset));
        }

        // 8. Style DataGridView
        if (F5325785 != null)
        {
            F5325785.BackgroundColor = ModernTheme.Background;
            F5325785.GridColor = ModernTheme.GridLine;
            F5325785.BorderStyle = BorderStyle.None;
            F5325785.EnableHeadersVisualStyles = false;
            F5325785.ColumnHeadersHeight = 34;
            F5325785.RowTemplate.Height = 28;

            // Column Headers
            F5325785.ColumnHeadersDefaultCellStyle.BackColor = ModernTheme.GridHeaderBg;
            F5325785.ColumnHeadersDefaultCellStyle.ForeColor = ModernTheme.GridHeaderFg;
            F5325785.ColumnHeadersDefaultCellStyle.Font = ModernTheme.FontHeader;
            F5325785.ColumnHeadersDefaultCellStyle.SelectionBackColor = ModernTheme.GridHeaderBg;

            // Rows
            F5325785.DefaultCellStyle.BackColor = ModernTheme.GridRowBg;
            F5325785.DefaultCellStyle.ForeColor = ModernTheme.TextPrimary;
            F5325785.DefaultCellStyle.Font = ModernTheme.FontUI;
            F5325785.DefaultCellStyle.SelectionBackColor = ModernTheme.GridRowSelected;
            F5325785.DefaultCellStyle.SelectionForeColor = Color.White;

            F5325785.AlternatingRowsDefaultCellStyle.BackColor = ModernTheme.GridRowAltBg;
            F5325785.AlternatingRowsDefaultCellStyle.ForeColor = ModernTheme.TextPrimary;
            F5325785.AlternatingRowsDefaultCellStyle.Font = ModernTheme.FontUI;
            F5325785.AlternatingRowsDefaultCellStyle.SelectionBackColor = ModernTheme.GridRowSelected;
            F5325785.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            // Optimization for column widths and tooltips
            F5325785.ShowCellToolTips = true;
            if (F5325785.Columns.Contains("cUid")) F5325785.Columns["cUid"].Width = 145;
            if (F5325785.Columns.Contains("cName")) F5325785.Columns["cName"].Width = 135;
            if (F5325785.Columns.Contains("cPassword")) F5325785.Columns["cPassword"].Width = 110;
            if (F5325785.Columns.Contains("cFa2")) F5325785.Columns["cFa2"].Width = 165;
            if (F5325785.Columns.Contains("cStatus")) F5325785.Columns["cStatus"].MinimumWidth = 220;

            // Attach modern pill badge rendering
            F5325785.CellPainting += ModernGrid_CellPainting;

            // Attach master checkbox header click handler
            F5325785.ColumnHeaderMouseClick += ModernGrid_ColumnHeaderMouseClick;
        }
    }

    private void ModernGrid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        try
        {
            if (e.ColumnIndex >= 0 && F5325785.Columns[e.ColumnIndex].Name == "cChose")
            {
                allCheckedState = !allCheckedState;
                for (int i = 0; i < F5325785.Rows.Count; i++)
                {
                    F5325785.Rows[i].Cells["cChose"].Value = allCheckedState;
                }
                F5325785.InvalidateColumn(e.ColumnIndex);
                EA1B25A9(); // Update footer selection count
            }
        }
        catch { }
    }

    private void ModernGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.ColumnIndex < 0 || e.ColumnIndex >= F5325785.Columns.Count) return;

        string colName = F5325785.Columns[e.ColumnIndex].Name;

        // Custom Master Checkbox in Column Header
        if (e.RowIndex == -1 && colName == "cChose")
        {
            e.PaintBackground(e.ClipBounds, true);

            int boxSize = 14;
            int boxX = e.CellBounds.X + (e.CellBounds.Width - boxSize) / 2;
            int boxY = e.CellBounds.Y + (e.CellBounds.Height - boxSize) / 2;
            Rectangle boxRect = new Rectangle(boxX, boxY, boxSize, boxSize);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = ModernTheme.CreateRoundedRectangle(boxRect, 3))
            {
                using (SolidBrush bgBrush = new SolidBrush(allCheckedState ? ModernTheme.Primary : ModernTheme.Card))
                {
                    g.FillPath(bgBrush, path);
                }
                using (Pen pen = new Pen(allCheckedState ? ModernTheme.PrimaryHover : ModernTheme.Border, 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            if (allCheckedState)
            {
                using (Pen checkPen = new Pen(Color.White, 2f))
                {
                    checkPen.StartCap = LineCap.Round;
                    checkPen.EndCap = LineCap.Round;
                    Point p1 = new Point(boxX + 3, boxY + 7);
                    Point p2 = new Point(boxX + 6, boxY + 10);
                    Point p3 = new Point(boxX + 11, boxY + 4);
                    g.DrawLines(checkPen, new Point[] { p1, p2, p3 });
                }
            }

            e.Handled = true;
            return;
        }

        if (e.RowIndex < 0) return;

        // Custom render status pill badge
        if (colName == "cStatus" || colName == "cInfo" || colName == "cStatus282")
        {
            string text = e.Value != null ? e.Value.ToString().Trim() : "";
            if (string.IsNullOrEmpty(text)) return;

            e.PaintBackground(e.ClipBounds, true);

            Color bgColor = ModernTheme.Card;
            Color borderColor = ModernTheme.Border;
            Color textColor = ModernTheme.TextSecondary;
            Color dotColor = ModernTheme.TextMuted;

            string lower = text.ToLower();
            if (lower.Contains("live") || lower.Contains("thành công") || lower.Contains("done") || lower.Contains("hoàn thành") || lower.Contains("đã duyệt") || lower.Contains("khôi phục thành công"))
            {
                bgColor = ModernTheme.SuccessBg;
                borderColor = ModernTheme.SuccessBorder;
                textColor = ModernTheme.SuccessText;
                dotColor = ModernTheme.Success;
            }
            else if (lower.Contains("die") || lower.Contains("sai pass") || lower.Contains("sai mật khẩu") || lower.Contains("khóa") || lower.Contains("bị khóa") || lower.Contains("lỗi") || lower.Contains("thất bại"))
            {
                bgColor = ModernTheme.DangerBg;
                borderColor = ModernTheme.DangerBorder;
                textColor = ModernTheme.DangerText;
                dotColor = ModernTheme.Danger;
            }
            else if (lower.Contains("checkpoint") || lower.Contains("956") || lower.Contains("282") || lower.Contains("xác minh") || lower.Contains("captcha"))
            {
                bgColor = ModernTheme.WarningBg;
                borderColor = ModernTheme.WarningBorder;
                textColor = ModernTheme.WarningText;
                dotColor = ModernTheme.Warning;
            }
            else if (lower.Contains("đang") || lower.Contains("chờ") || lower.Contains("running"))
            {
                bgColor = ModernTheme.InfoBg;
                borderColor = ModernTheme.InfoBorder;
                textColor = ModernTheme.InfoText;
                dotColor = ModernTheme.Cyan;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw pill badge
            Rectangle cell = e.CellBounds;
            int padX = 6;
            int padY = 4;
            Rectangle pill = new Rectangle(cell.X + padX, cell.Y + padY, Math.Min(cell.Width - padX * 2, 220), cell.Height - padY * 2);

            if (pill.Width > 20 && pill.Height > 10)
            {
                using (GraphicsPath path = ModernTheme.CreateRoundedRectangle(pill, 4))
                {
                    using (SolidBrush bgBrush = new SolidBrush(bgColor))
                    {
                        g.FillPath(bgBrush, path);
                    }
                    using (Pen borderPen = new Pen(borderColor, 1f))
                    {
                        g.DrawPath(borderPen, path);
                    }
                }

                // Draw indicator dot
                int dotSize = 6;
                int dotX = pill.X + 8;
                int dotY = pill.Y + (pill.Height - dotSize) / 2;
                using (SolidBrush dotBrush = new SolidBrush(dotColor))
                {
                    g.FillEllipse(dotBrush, dotX, dotY, dotSize, dotSize);
                }

                // Draw status text
                Rectangle textRect = new Rectangle(dotX + dotSize + 6, pill.Y, pill.Width - (dotSize + 16), pill.Height);
                TextRenderer.DrawText(g, text, ModernTheme.FontSmallBold, textRect, textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            e.Handled = true;
        }
        else if (colName == "cChose")
        {
            // Custom modern checkbox
            e.PaintBackground(e.ClipBounds, true);

            bool isChecked = false;
            try
            {
                isChecked = Convert.ToBoolean(e.Value);
            }
            catch { }

            int boxSize = 14;
            int boxX = e.CellBounds.X + (e.CellBounds.Width - boxSize) / 2;
            int boxY = e.CellBounds.Y + (e.CellBounds.Height - boxSize) / 2;
            Rectangle boxRect = new Rectangle(boxX, boxY, boxSize, boxSize);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = ModernTheme.CreateRoundedRectangle(boxRect, 3))
            {
                using (SolidBrush bgBrush = new SolidBrush(isChecked ? ModernTheme.Primary : ModernTheme.Card))
                {
                    g.FillPath(bgBrush, path);
                }
                using (Pen pen = new Pen(isChecked ? ModernTheme.PrimaryHover : ModernTheme.Border, 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            if (isChecked)
            {
                using (Pen checkPen = new Pen(Color.White, 2f))
                {
                    checkPen.StartCap = LineCap.Round;
                    checkPen.EndCap = LineCap.Round;
                    Point p1 = new Point(boxX + 3, boxY + 7);
                    Point p2 = new Point(boxX + 6, boxY + 10);
                    Point p3 = new Point(boxX + 11, boxY + 4);
                    g.DrawLines(checkPen, new Point[] { p1, p2, p3 });
                }
            }

            e.Handled = true;
        }
    }

    private void HookRealtimeStatEvents()
    {
        if (F5325785 == null) return;

        F5325785.RowsAdded += (s, e) => RecalculateModernStats();
        F5325785.RowsRemoved += (s, e) => RecalculateModernStats();
        F5325785.CellValueChanged += (s, e) =>
        {
            if (e.ColumnIndex >= 0 && e.ColumnIndex < F5325785.Columns.Count)
            {
                string name = F5325785.Columns[e.ColumnIndex].Name;
                if (name == "cStatus" || name == "cInfo" || name == "cStatus282" || name == "cChose")
                {
                    RecalculateModernStats();
                }
            }
        };
        F5325785.CellContentClick += (s, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.ColumnIndex < F5325785.Columns.Count)
            {
                if (F5325785.Columns[e.ColumnIndex].Name == "cChose")
                {
                    F5325785.CommitEdit(DataGridViewDataErrorContexts.Commit);
                    RecalculateModernStats();
                }
            }
        };
    }

    private void RecalculateModernStats()
    {
        if (F5325785 == null || modernStatBanner == null) return;

        try
        {
            int total = F5325785.Rows.Count;
            int live = 0;
            int die = 0;
            int cp = 0;
            int running = 0;

            int colStatusIdx = F5325785.Columns.Contains("cStatus") ? F5325785.Columns["cStatus"].Index : -1;
            int colInfoIdx = F5325785.Columns.Contains("cInfo") ? F5325785.Columns["cInfo"].Index : -1;
            int col282Idx = F5325785.Columns.Contains("cStatus282") ? F5325785.Columns["cStatus282"].Index : -1;

            for (int i = 0; i < total; i++)
            {
                string status = "";
                if (colStatusIdx >= 0 && F5325785.Rows[i].Cells[colStatusIdx].Value != null)
                    status += " " + F5325785.Rows[i].Cells[colStatusIdx].Value.ToString();
                if (colInfoIdx >= 0 && F5325785.Rows[i].Cells[colInfoIdx].Value != null)
                    status += " " + F5325785.Rows[i].Cells[colInfoIdx].Value.ToString();
                if (col282Idx >= 0 && F5325785.Rows[i].Cells[col282Idx].Value != null)
                    status += " " + F5325785.Rows[i].Cells[col282Idx].Value.ToString();

                string lower = status.ToLower();
                if (lower.Contains("live") || lower.Contains("thành công") || lower.Contains("done"))
                    live++;
                else if (lower.Contains("die") || lower.Contains("sai pass") || lower.Contains("sai mật khẩu") || lower.Contains("khóa"))
                    die++;
                else if (lower.Contains("checkpoint") || lower.Contains("956") || lower.Contains("282"))
                    cp++;
                else if (lower.Contains("đang") || lower.Contains("running"))
                    running++;
            }

            modernStatBanner.UpdateStats(total, live, die, cp, running);

            // Keep footer counts in perfect sync
            if (lblCountTotal != null) lblCountTotal.Text = total.ToString();
            EA1B25A9();
        }
        catch { }
    }

    private void StyleButton(Button btn, Color bg, Color hover, Color fg, Font font)
    {
        if (btn == null) return;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = bg;
        btn.ForeColor = fg;
        btn.Font = font;
        btn.Cursor = Cursors.Hand;
        btn.MouseEnter += (s, e) => btn.BackColor = hover;
        btn.MouseLeave += (s, e) => btn.BackColor = bg;
    }

    private void StyleTitleButton(Button btn, Color hoverColor, Color defaultBg)
    {
        if (btn == null) return;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = defaultBg;
        btn.Cursor = Cursors.Hand;
        btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
        btn.MouseLeave += (s, e) => btn.BackColor = defaultBg;
    }

    private void StyleSmallToolButton(Button btn)
    {
        if (btn == null) return;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = ModernTheme.Border;
        btn.FlatAppearance.BorderSize = 1;
        btn.BackColor = ModernTheme.Card;
        btn.ForeColor = ModernTheme.TextPrimary;
        btn.Cursor = Cursors.Hand;
        btn.MouseEnter += (s, e) => btn.BackColor = ModernTheme.CardHover;
        btn.MouseLeave += (s, e) => btn.BackColor = ModernTheme.Card;
    }

    private void StyleContainerPanel(Panel panel)
    {
        if (panel == null) return;
        panel.BackColor = ModernTheme.Surface;
        panel.BorderStyle = BorderStyle.FixedSingle;
    }

    private void StyleComboBox(ComboBox cbb)
    {
        if (cbb == null) return;
        cbb.BackColor = ModernTheme.Card;
        cbb.ForeColor = ModernTheme.TextPrimary;
        cbb.Font = ModernTheme.FontUI;
        cbb.FlatStyle = FlatStyle.Flat;
    }

    private void StyleTextBox(WindowsFormsControlLibrary1.BunifuCustomTextbox txb)
    {
        if (txb == null) return;
        txb.BackColor = ModernTheme.Card;
        txb.ForeColor = ModernTheme.TextPrimary;
        txb.BorderColor = ModernTheme.Border;
        txb.Font = ModernTheme.FontUI;
    }

    private static void EnableDoubleBuffering(Control control)
    {
        if (control == null) return;
        try
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, control, new object[] { true });
        }
        catch { }
    }
}
