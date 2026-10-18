using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class ModernColorTable : ProfessionalColorTable
{
    public override Color MenuStripGradientBegin => ModernTheme.Surface;
    public override Color MenuStripGradientEnd => ModernTheme.Surface;

    public override Color ToolStripDropDownBackground => ModernTheme.Card;
    public override Color ImageMarginGradientBegin => ModernTheme.Card;
    public override Color ImageMarginGradientMiddle => ModernTheme.Card;
    public override Color ImageMarginGradientEnd => ModernTheme.Card;

    public override Color MenuBorder => ModernTheme.Border;
    public override Color MenuItemBorder => ModernTheme.Primary;
    public override Color MenuItemSelected => ModernTheme.CardHover;
    public override Color MenuItemSelectedGradientBegin => ModernTheme.CardHover;
    public override Color MenuItemSelectedGradientEnd => ModernTheme.CardHover;

    public override Color MenuItemPressedGradientBegin => ModernTheme.Surface;
    public override Color MenuItemPressedGradientEnd => ModernTheme.Surface;
    public override Color MenuItemPressedGradientMiddle => ModernTheme.Surface;

    public override Color CheckBackground => ModernTheme.Primary;
    public override Color CheckSelectedBackground => ModernTheme.PrimaryHover;
    public override Color CheckPressedBackground => ModernTheme.PrimaryActive;

    public override Color SeparatorDark => ModernTheme.Border;
    public override Color SeparatorLight => Color.Transparent;

    public override Color StatusStripGradientBegin => ModernTheme.Background;
    public override Color StatusStripGradientEnd => ModernTheme.Background;

    public override Color ButtonSelectedHighlight => ModernTheme.CardHover;
    public override Color ButtonSelectedBorder => ModernTheme.Primary;
    public override Color ButtonPressedHighlight => ModernTheme.PrimaryActive;
    public override Color ButtonPressedBorder => ModernTheme.Primary;
}

public class ModernToolStripRenderer : ToolStripProfessionalRenderer
{
    public ModernToolStripRenderer() : base(new ModernColorTable())
    {
        RoundedEdges = true;
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        if (e.Item.Selected || e.Item.Pressed)
        {
            Rectangle rect = new Rectangle(2, 1, e.Item.Width - 4, e.Item.Height - 2);
            using (GraphicsPath path = ModernTheme.CreateRoundedRectangle(rect, 4))
            {
                using (SolidBrush brush = new SolidBrush(e.Item.Pressed ? ModernTheme.Surface : ModernTheme.CardHover))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }
                using (Pen pen = new Pen(ModernTheme.Border, 1f))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }
        else
        {
            base.OnRenderMenuItemBackground(e);
        }
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = ModernTheme.TextPrimary;
        e.TextFont = ModernTheme.FontUI;
        base.OnRenderItemText(e);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        int y = e.Item.Height / 2;
        using (Pen pen = new Pen(ModernTheme.Border, 1f))
        {
            e.Graphics.DrawLine(pen, 28, y, e.Item.Width - 8, y);
        }
    }
}
