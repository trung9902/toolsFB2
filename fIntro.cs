using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using lushcare.Properties;

public class fIntro : Form
{
	internal IContainer icontainer_0;

	internal ProgressBar progressBar;

	internal Timer B3B4C808;

	internal Timer C59B2682;

	internal Label label7;

	internal Panel plContainer;

	public fIntro()
	{
		InitializeComponent();
		base.Icon = Class155.D596C6A5;
		Language.CD21F0A9(this);
		UserControl userControl = null;
		userControl = ((!Base.bool_8) ? ((UserControl)new ucContact()) : ((UserControl)new ucContact3()));
		userControl.Dock = DockStyle.Fill;
		plContainer.Controls.Add(userControl);
	}

	private void DD97D39D(object sender, EventArgs e)
	{
		B3B4C808.Tick += B3B4C808_Tick;
		B3B4C808.Start();
	}

	private void B3B4C808_Tick(object sender, EventArgs e)
	{
		if (base.Opacity >= 1.0)
		{
			B3B4C808.Stop();
			try
			{			
				File.AppendAllText("startup_log.txt", "fIntro: Checking license...\r\n");
				string text3 = Commom.checkLicense2("", "");
				File.AppendAllText("startup_log.txt", "fIntro: License result = " + text3 + "\r\n");
				if (text3.StartsWith("0|"))
				{
					Hide();
					File.AppendAllText("startup_log.txt", "fIntro: Opening fActive dialog...\r\n");
					new fActive(text3.Substring(2)).ShowDialog();
					return;
				}
				text3 = text3.Substring(2);
				try
				{
					new System.Threading.Thread((System.Threading.ThreadStart)delegate
					{
						try
						{
							ChromeDriverUpdater.EnsureMatchingChromeDriver(Commom.smethod_95());
						}
						catch { }
					}) { IsBackground = true }.Start();
				}
				catch { }
				Hide();
				try
				{
					File.AppendAllText("startup_log.txt", "fIntro: Launching fMain(" + text3 + ")...\r\n");
					new fMain(text3).ShowDialog();
					File.AppendAllText("startup_log.txt", "fIntro: fMain closed.\r\n");
				}
				catch (Exception ex)
				{
					File.AppendAllText("startup_log.txt", "fIntro fMain Exception: " + ex.ToString() + "\r\n");
					MsBoxHelper.Show(ex.ToString(), 2);
					new fActive("").ShowDialog();
				}
				try
				{
					File.AppendAllText("startup_log.txt", "fIntro: Exiting process.\r\n");
					Environment.Exit(0);
				}
				catch (Exception)
				{
					Application.Exit();
				}
			}
			catch (Exception exception_)
			{
				File.AppendAllText("startup_log.txt", "fIntro Outer Exception: " + exception_.ToString() + "\r\n");
				MsBoxHelper.Show("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng liên hê\u0323 Admin đê\u0309 đươ\u0323c hô\u0303 trơ\u0323!", 2);
				Commom.smethod_57(null, exception_, "Run Program");
				Close();
			}
		}
		else
		{
			base.Opacity += 0.05;
		}
	}

	private void method_0(object sender, EventArgs e)
	{
		if (base.Opacity <= 0.0)
		{
			B3B4C808.Stop();
			Close();
		}
		else
		{
			base.Opacity -= 0.05;
		}
	}

	private void E92DFE03(object sender, EventArgs e)
	{
		if (progressBar.Value < 90)
		{
			progressBar.Value += 10;
		}
		else
		{
			C59B2682.Stop();
		}
	}

	protected override void Dispose(bool EBA15F1E)
	{
		if (EBA15F1E && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(EBA15F1E);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fIntro));
		progressBar = new System.Windows.Forms.ProgressBar();
		B3B4C808 = new System.Windows.Forms.Timer(icontainer_0);
		C59B2682 = new System.Windows.Forms.Timer(icontainer_0);
		label7 = new System.Windows.Forms.Label();
		plContainer = new System.Windows.Forms.Panel();
		SuspendLayout();
		progressBar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		progressBar.Location = new System.Drawing.Point(38, 508);
		progressBar.Name = "progressBar";
		progressBar.Size = new System.Drawing.Size(668, 23);
		progressBar.Step = 50;
		progressBar.TabIndex = 7;
		B3B4C808.Interval = 30;
		C59B2682.Enabled = true;
		C59B2682.Tick += new System.EventHandler(E92DFE03);
		label7.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.Color.DarkViolet;
		label7.Location = new System.Drawing.Point(556, 488);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(154, 16);
		label7.TabIndex = 9;
		label7.Text = "Đang kiểm tra thông tin...";
		plContainer.Location = new System.Drawing.Point(13, 13);
		plContainer.Name = "plContainer";
		plContainer.Size = new System.Drawing.Size(714, 470);
		plContainer.TabIndex = 10;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		BackColor = System.Drawing.Color.WhiteSmoke;
		base.ClientSize = new System.Drawing.Size(746, 543);
		base.Controls.Add(plContainer);
		base.Controls.Add(label7);
		base.Controls.Add(progressBar);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "fIntro";
		base.Opacity = 0.0;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Kiểm tra thông tin";
		base.Load += new System.EventHandler(DD97D39D);
		ResumeLayout(false);
		PerformLayout();
	}
}
