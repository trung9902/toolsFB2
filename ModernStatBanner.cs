using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class ModernStatBanner : Control
{
    public int TotalCount { get; private set; }
    public int LiveCount { get; private set; }
    public int DieCount { get; private set; }
    public int CheckpointCount { get; private set; }
    public int RunningCount { get; private set; }

    public ModernStatBanner()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = ModernTheme.Background;
        Height = 52;
    }

    public void UpdateStats(int total, int live, int die, int checkpoint, int running)
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => UpdateStats(total, live, die, checkpoint, running)));
            return;
        }

        bool changed = TotalCount != total ||
                        LiveCount != live ||
                        DieCount != die ||
                        CheckpointCount != checkpoint ||
                        RunningCount != running;

        if (changed)
        {
            TotalCount = total;
            LiveCount = live;
            DieCount = die;
            CheckpointCount = checkpoint;
            RunningCount = running;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        int cardCount = 5;
        int gap = 8;
        int totalWidth = Width;
        int cardWidth = (totalWidth - (cardCount - 1) * gap) / cardCount;
        int cardHeight = Height - 4;

        if (cardWidth < 60) return;

        DrawCard(g, 0 * (cardWidth + gap), 2, cardWidth, cardHeight, "TỔNG NICK", TotalCount.ToString("N0"), ModernTheme.Primary, ModernTheme.TextPrimary);
        DrawCard(g, 1 * (cardWidth + gap), 2, cardWidth, cardHeight, "LIVE", LiveCount.ToString("N0"), ModernTheme.Success, ModernTheme.SuccessText);
        DrawCard(g, 2 * (cardWidth + gap), 2, cardWidth, cardHeight, "DIE", DieCount.ToString("N0"), ModernTheme.Danger, ModernTheme.DangerText);
        DrawCard(g, 3 * (cardWidth + gap), 2, cardWidth, cardHeight, "CHECKPOINT", CheckpointCount.ToString("N0"), ModernTheme.Warning, ModernTheme.WarningText);
        DrawCard(g, 4 * (cardWidth + gap), 2, cardWidth, cardHeight, "ĐANG CHẠY", RunningCount.ToString("N0"), ModernTheme.Cyan, ModernTheme.Cyan);
    }

    private void DrawCard(Graphics g, int x, int y, int w, int h, string title, string val, Color accentColor, Color valueColor)
    {
        Rectangle cardRect = new Rectangle(x, y, w, h);
        using (GraphicsPath path = ModernTheme.CreateRoundedRectangle(cardRect, 6))
        {
            // Background fill
            using (SolidBrush bgBrush = new SolidBrush(ModernTheme.Card))
            {
                g.FillPath(bgBrush, path);
            }

            // Border
            using (Pen borderPen = new Pen(ModernTheme.Border, 1f))
            {
                g.DrawPath(borderPen, path);
            }
        }

        // Left accent indicator strip
        Rectangle accentRect = new Rectangle(x + 3, y + 6, 4, h - 12);
        using (GraphicsPath accentPath = ModernTheme.CreateRoundedRectangle(accentRect, 2))
        {
            using (SolidBrush accentBrush = new SolidBrush(accentColor))
            {
                g.FillPath(accentBrush, accentPath);
            }
        }

        // Title text
        int textLeft = x + 14;
        Rectangle titleRect = new Rectangle(textLeft, y + 6, w - 20, 14);
        using (SolidBrush titleBrush = new SolidBrush(ModernTheme.TextSecondary))
        {
            g.DrawString(title, ModernTheme.FontSmallBold, titleBrush, titleRect);
        }

        // Value text
        Rectangle valueRect = new Rectangle(textLeft, y + 20, w - 20, 24);
        using (SolidBrush valBrush = new SolidBrush(valueColor))
        {
            g.DrawString(val, ModernTheme.FontStatNum, valBrush, valueRect);
        }
    }
}
