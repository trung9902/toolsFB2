using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

public class fViewChrome : Form
{
	[CompilerGenerated]
	private sealed class Class82
	{
		internal IntPtr intptr_0;

		internal fViewChrome fViewChrome_0;

		internal int AA1CC799;

		internal int DF8B2590;

		internal int int_0;

		internal int int_1;

		internal int int_2;

		internal void method_0()
		{
			User32Helper.SetParent(intptr_0, (from Control control_0 in fViewChrome_0.panelListDevice.Controls
				where control_0.Tag.Equals(AA1CC799)
				select control_0).FirstOrDefault().Handle);
			User32Helper.MoveWindow(intptr_0, DF8B2590, int_0, int_1, int_2, bool_0: true);
		}

		internal bool method_1(Control control_0)
		{
			return control_0.Tag.Equals(AA1CC799);
		}
	}

	[CompilerGenerated]
	private sealed class DD024185
	{
		internal fViewChrome FB864CB9;

		internal Control F402A093;

		internal void method_0()
		{
			FB864CB9.panelListDevice.Controls.Remove(F402A093);
		}
	}

	[CompilerGenerated]
	private sealed class Class83
	{
		internal fViewChrome fViewChrome_0;

		internal Panel FB156783;

		internal void CC868C2F()
		{
			fViewChrome_0.panelListDevice.Controls.Add(FB156783);
		}
	}

	[CompilerGenerated]
	private sealed class B52E7B8E
	{
		internal fViewChrome AB3C2028;

		internal int D8A2529C;

		internal void E8AC8B26()
		{
			AB3C2028.Text = AB3C2028.Text.Replace(Regex.Match(AB3C2028.Text, "\\((.*?)\\)").Value, "(" + D8A2529C + ")");
		}
	}

	internal fMain F5140524 = null;

	internal static fViewChrome fViewChrome_0;

	internal IContainer AD3B460C = null;

	internal FlowLayoutPanel panelListDevice;

	public fViewChrome()
	{
		InitializeComponent();
		base.Icon = Class155.D596C6A5;
		fViewChrome_0 = this;
		Language.CD21F0A9(this);
	}

	public fViewChrome(fMain fMain_0)
	{
		InitializeComponent();
		base.Icon = Class155.D596C6A5;
		fViewChrome_0 = this;
		F5140524 = fMain_0;
		Language.CD21F0A9(this);
	}

	public void method_0(IntPtr intptr_0, int int_0, int int_1, int int_2, int int_3 = -10, int AD020A96 = -30)
	{
		Invoke((MethodInvoker)delegate
		{
			User32Helper.SetParent(intptr_0, (from Control control_0 in panelListDevice.Controls
				where control_0.Tag.Equals(int_0)
				select control_0).FirstOrDefault().Handle);
			User32Helper.MoveWindow(intptr_0, int_3, AD020A96, int_1, int_2, bool_0: true);
		});
		method_4();
	}

	public void method_1(int int_0)
	{
		Control F402A93 = panelListDevice.Controls["dv" + int_0];
		if (F402A93 != null)
		{
			panelListDevice.Invoke((MethodInvoker)delegate
			{
				try
				{
					panelListDevice.Controls.Remove(F402A93);
					F402A93.Dispose();
				}
				catch {}
			});
			method_4();
		}
	}

	public void method_2(int int_0, int int_1, int int_2)
	{
		Panel FB156783 = new Panel();
		FB156783.Name = "dv" + int_0;
		FB156783.Tag = int_0;
		FB156783.Size = new Size(int_1, int_2);
		FB156783.BackColor = Color.White;
		FB156783.BorderStyle = BorderStyle.FixedSingle;
		Invoke((MethodInvoker)delegate
		{
			panelListDevice.Controls.Add(FB156783);
		});
		for (int i = 0; i < 10; i++)
		{
			if (panelListDevice.Controls["dv" + int_0] != null)
			{
				break;
			}
			Thread.Sleep(1000);
		}
	}

	private void method_3(object sender, EventArgs e)
	{
		method_1(Convert.ToInt32((sender as PictureBox).Name.Replace("pic", "")));
	}

	public void method_4()
	{
		int D8A2529C = panelListDevice.Controls.Count;
		Invoke((MethodInvoker)delegate
		{
			Text = Text.Replace(Regex.Match(Text, "\\((.*?)\\)").Value, "(" + D8A2529C + ")");
		});
		if (F5140524 != null)
		{
			F5140524.method_145(D8A2529C);
		}
	}

	protected override void Dispose(bool D111BF05)
	{
		if (D111BF05 && AD3B460C != null)
		{
			AD3B460C.Dispose();
		}
		base.Dispose(D111BF05);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fViewChrome));
		panelListDevice = new System.Windows.Forms.FlowLayoutPanel();
		SuspendLayout();
		panelListDevice.AutoScroll = true;
		panelListDevice.BackColor = System.Drawing.Color.White;
		panelListDevice.Dock = System.Windows.Forms.DockStyle.Fill;
		panelListDevice.Location = new System.Drawing.Point(0, 0);
		panelListDevice.Name = "panelListDevice";
		panelListDevice.Padding = new System.Windows.Forms.Padding(10);
		panelListDevice.Size = new System.Drawing.Size(933, 554);
		panelListDevice.TabIndex = 1;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(933, 554);
		base.Controls.Add(panelListDevice);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fViewChrome";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Form View Chrome (0)";
		ResumeLayout(false);
	}
}
