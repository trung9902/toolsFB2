using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class fMain
{
    private void SetupUpdaterMenu()
    {
        try
        {
            // 1. Nút "Cập nhật phần mềm" trên MenuStrip chính
            ToolStripMenuItem menuUpdate = new ToolStripMenuItem
            {
                Text = "🔄 Cập nhật phần mềm",
                Font = new Font(this.D39C9728.Font.FontFamily, 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 130, 120),
                ToolTipText = "Mở LushCare Update Hub để kiểm tra và tự động cập nhật lên phiên bản mới nhất"
            };

            menuUpdate.Click += (s, e) =>
            {
                LaunchUpdaterApp();
            };

            this.D39C9728.Items.Add(menuUpdate);

            // 2. Thêm vào menu con "Tiện ích"
            if (this.toolStripMenuItem_18 != null)
            {
                ToolStripSeparator sep = new ToolStripSeparator();
                this.toolStripMenuItem_18.DropDownItems.Add(sep);

                ToolStripMenuItem subItem = new ToolStripMenuItem("🚀 Kiểm tra cập nhật (UpdaterApp)...")
                {
                    Font = new Font(this.toolStripMenuItem_18.Font.FontFamily, 9f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(0, 120, 215)
                };
                subItem.Click += (s, e) => LaunchUpdaterApp();
                this.toolStripMenuItem_18.DropDownItems.Add(subItem);
            }
        }
        catch { }
    }

    private void LaunchUpdaterApp()
    {
        try
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
            string updaterPath = Path.Combine(baseDir, "UpdaterApp.exe");

            if (!File.Exists(updaterPath))
            {
                // Fallback check parent or common project paths
                string[] checkPaths = new[]
                {
                    @"D:\UpdaterApp\bin\Release\net48\UpdaterApp.exe",
                    @"D:\MaxCare_v25.05.08\bin\Release\net48\UpdaterApp.exe"
                };

                foreach (var p in checkPaths)
                {
                    if (File.Exists(p))
                    {
                        updaterPath = p;
                        break;
                    }
                }
            }

            if (File.Exists(updaterPath))
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = updaterPath,
                    WorkingDirectory = Path.GetDirectoryName(updaterPath),
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            else
            {
                MessageBox.Show(
                    "Không tìm thấy trình cập nhật UpdaterApp.exe trong thư mục!\nVui lòng kiểm tra lại file UpdaterApp.exe.",
                    "LushCare Updater",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi khởi chạy UpdaterApp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
