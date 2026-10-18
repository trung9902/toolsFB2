using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public static class ModernTheme
{
    // High-Tech Modern Slate Palette
    public static readonly Color Background = Color.FromArgb(15, 23, 42);         // #0F172A
    public static readonly Color Surface = Color.FromArgb(24, 34, 53);            // #182235
    public static readonly Color Card = Color.FromArgb(30, 41, 59);               // #1E293B
    public static readonly Color CardHover = Color.FromArgb(51, 65, 85);          // #334155
    public static readonly Color Border = Color.FromArgb(51, 65, 85);             // #334155
    public static readonly Color BorderSubtle = Color.FromArgb(38, 50, 70);       // #263246

    // Text Colors
    public static readonly Color TextPrimary = Color.FromArgb(248, 250, 252);     // #F8FAFC
    public static readonly Color TextSecondary = Color.FromArgb(148, 163, 184);   // #94A3B8
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);       // #64748B

    // Brand & Accents
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);           // #2563EB Royal Blue
    public static readonly Color PrimaryHover = Color.FromArgb(59, 130, 246);     // #3B82F6
    public static readonly Color PrimaryActive = Color.FromArgb(29, 78, 216);    // #1D4ED8
    public static readonly Color Indigo = Color.FromArgb(99, 102, 241);           // #6366F1
    public static readonly Color Cyan = Color.FromArgb(6, 182, 212);              // #06B6D4

    // Status Colors
    public static readonly Color Success = Color.FromArgb(16, 185, 129);          // #10B981 Emerald
    public static readonly Color SuccessBg = Color.FromArgb(6, 78, 59);           // #064E3B
    public static readonly Color SuccessBorder = Color.FromArgb(5, 150, 105);     // #059669
    public static readonly Color SuccessText = Color.FromArgb(52, 211, 153);      // #34D399

    public static readonly Color Danger = Color.FromArgb(239, 68, 68);            // #EF4444 Rose Red
    public static readonly Color DangerBg = Color.FromArgb(69, 10, 10);           // #450A0A
    public static readonly Color DangerBorder = Color.FromArgb(220, 38, 38);      // #DC2626
    public static readonly Color DangerText = Color.FromArgb(248, 113, 113);      // #F87171

    public static readonly Color Warning = Color.FromArgb(245, 158, 11);          // #F59E0B Amber
    public static readonly Color WarningBg = Color.FromArgb(69, 26, 3);           // #451A03
    public static readonly Color WarningBorder = Color.FromArgb(217, 119, 6);     // #D97706
    public static readonly Color WarningText = Color.FromArgb(251, 191, 36);      // #FBBF24

    public static readonly Color Info = Color.FromArgb(59, 130, 246);
    public static readonly Color InfoBg = Color.FromArgb(30, 27, 75);             // #1E1B4B
    public static readonly Color InfoBorder = Color.FromArgb(99, 102, 241);
    public static readonly Color InfoText = Color.FromArgb(165, 180, 252);        // #A5B4FC

    // DataGridView Specific Colors
    public static readonly Color GridHeaderBg = Color.FromArgb(30, 41, 59);       // #1E293B
    public static readonly Color GridHeaderFg = Color.FromArgb(226, 232, 240);    // #E2E8F0
    public static readonly Color GridRowBg = Color.FromArgb(15, 23, 42);          // #0F172A
    public static readonly Color GridRowAltBg = Color.FromArgb(22, 31, 48);       // #161F30
    public static readonly Color GridRowSelected = Color.FromArgb(30, 58, 138);   // #1E3A8A Deep Blue
    public static readonly Color GridLine = Color.FromArgb(38, 50, 70);           // #263246

    // Fonts
    public static readonly Font FontUI = new Font("Segoe UI", 9.25f, FontStyle.Regular);
    public static readonly Font FontUIBold = new Font("Segoe UI", 9.25f, FontStyle.Bold);
    public static readonly Font FontHeader = new Font("Segoe UI", 9.75f, FontStyle.Bold);
    public static readonly Font FontTitle = new Font("Segoe UI", 10.5f, FontStyle.Bold);
    public static readonly Font FontSmall = new Font("Segoe UI", 8.25f, FontStyle.Regular);
    public static readonly Font FontSmallBold = new Font("Segoe UI", 8.25f, FontStyle.Bold);
    public static readonly Font FontStatNum = new Font("Segoe UI", 14f, FontStyle.Bold);

    public static GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
    {
        GraphicsPath path = new GraphicsPath();
        int diameter = radius * 2;
        Rectangle arc = new Rectangle(rect.X, rect.Y, diameter, diameter);

        // Top Left
        path.AddArc(arc, 180, 90);

        // Top Right
        arc.X = rect.Right - diameter;
        path.AddArc(arc, 270, 90);

        // Bottom Right
        arc.Y = rect.Bottom - diameter;
        path.AddArc(arc, 0, 90);

        // Bottom Left
        arc.X = rect.Left;
        path.AddArc(arc, 90, 90);

        path.CloseFigure();
        return path;
    }
}
