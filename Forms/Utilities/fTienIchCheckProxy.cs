using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchCheckProxy : Form
{
	[CompilerGenerated]
	private sealed class CD04DCB1
	{
		internal int int_0;

		internal int int_1;

		internal fTienIchCheckProxy fTienIchCheckProxy_0;
	}

	[CompilerGenerated]
	private sealed class Class94
	{
		internal string string_0;

		internal CD04DCB1 E1ACBEA8;

		internal void method_0()
		{
			if (E1ACBEA8.fTienIchCheckProxy_0.method_0(string_0, E1ACBEA8.int_0))
			{
				E1ACBEA8.fTienIchCheckProxy_0.D51CDD02(E1ACBEA8.fTienIchCheckProxy_0.F12E0690, string_0);
			}
			else
			{
				E1ACBEA8.fTienIchCheckProxy_0.D51CDD02(E1ACBEA8.fTienIchCheckProxy_0.txtChuaTao, string_0);
			}
			Interlocked.Decrement(ref E1ACBEA8.int_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class95
	{
		internal RichTextBox richTextBox_0;

		internal string string_0;

		internal void A3BA3932()
		{
			Application.DoEvents();
			RichTextBox richTextBox = richTextBox_0;
			richTextBox.Text = richTextBox.Text + string_0 + "\r\n";
		}
	}

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel panel1;

	internal BunifuDragControl E3097E31;

	internal BunifuCards bunifuCards2;

	internal Panel D53B2539;

	internal Button button2;

	internal PictureBox C49297B2;

	internal Button btnMinimize;

	internal BunifuCustomLabel B13A1A24;

	internal Button CA205410;

	internal RichTextBox txtInput;

	internal GroupBox AD34CE20;

	internal RichTextBox F12E0690;

	internal GroupBox groupBox1;

	internal GroupBox grChuaTao;

	internal RichTextBox txtChuaTao;

	internal Label lblStatus;

	internal ComboBox cbbTypeProxy;

	internal Label label3;

	public fTienIchCheckProxy()
	{
		InitializeComponent();
		Language.CD21F0A9(this);
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void CA205410_Click(object sender, EventArgs e)
	{
		try
		{
			int int_0 = cbbTypeProxy.SelectedIndex;
			List<string> list = new List<string>();
			list = txtInput.Lines.ToList();
			int int_1 = 0;
			int num = 50;
			lblStatus.Invoke((MethodInvoker)delegate
			{
				lblStatus.Visible = true;
			});
			int num2 = 0;
			while (num2 < list.Count)
			{
				if (int_1 < num)
				{
					Interlocked.Increment(ref int_1);
					string string_0 = list[num2++];
					new Thread((ThreadStart)delegate
					{
						if (method_0(string_0, int_0))
						{
							D51CDD02(F12E0690, string_0);
						}
						else
						{
							D51CDD02(txtChuaTao, string_0);
						}
						Interlocked.Decrement(ref int_1);
					}).Start();
				}
				else
				{
					Application.DoEvents();
					Commom.smethod_52(1.0);
				}
			}
			while (int_1 > 0)
			{
				Commom.smethod_52(1.0);
			}
			lblStatus.Invoke((MethodInvoker)delegate
			{
				lblStatus.Visible = false;
			});
			MsBoxHelper.Show("Đã check xong!");
		}
		catch (Exception)
		{
			MsBoxHelper.Show("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void D51CDD02(RichTextBox richTextBox_0, string string_0)
	{
		richTextBox_0.Invoke((MethodInvoker)delegate
		{
			Application.DoEvents();
			RichTextBox richTextBox = richTextBox_0;
			richTextBox.Text = richTextBox.Text + string_0 + "\r\n";
		});
	}

	private bool method_0(string B729DD8C, int int_0)
	{
		try
		{
			if (Commom.BD994637(B729DD8C, int_0) != "")
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void F22F6321(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtInput.Lines.ToList();
			list_ = Commom.smethod_36(list_);
			groupBox1.Text = string.Format(Language.GetValue("Nhập Proxy ({0})"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void BF2B0C9B(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = F12E0690.Lines.ToList();
			list_ = Commom.smethod_36(list_);
			AD34CE20.Text = "LIVE (" + list_.Count + ")";
		}
		catch
		{
		}
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void fTienIchCheckProxy_Load(object sender, EventArgs e)
	{
		cbbTypeProxy.SelectedIndex = 0;
	}

	private void txtChuaTao_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtChuaTao.Lines.ToList();
			list_ = Commom.smethod_36(list_);
			grChuaTao.Text = "DIE (" + list_.Count + ")";
		}
		catch
		{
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
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		lblStatus = new System.Windows.Forms.Label();
		grChuaTao = new System.Windows.Forms.GroupBox();
		txtChuaTao = new System.Windows.Forms.RichTextBox();
		AD34CE20 = new System.Windows.Forms.GroupBox();
		F12E0690 = new System.Windows.Forms.RichTextBox();
		groupBox1 = new System.Windows.Forms.GroupBox();
		cbbTypeProxy = new System.Windows.Forms.ComboBox();
		label3 = new System.Windows.Forms.Label();
		txtInput = new System.Windows.Forms.RichTextBox();
		CA205410 = new System.Windows.Forms.Button();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		D53B2539 = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		C49297B2 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		B13A1A24 = new Bunifu.Framework.UI.BunifuCustomLabel();
		E3097E31 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		panel1.SuspendLayout();
		grChuaTao.SuspendLayout();
		AD34CE20.SuspendLayout();
		groupBox1.SuspendLayout();
		bunifuCards2.SuspendLayout();
		D53B2539.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)C49297B2).BeginInit();
		SuspendLayout();
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 5;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(421, 47);
		bunifuCards1.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(lblStatus);
		panel1.Controls.Add(grChuaTao);
		panel1.Controls.Add(AD34CE20);
		panel1.Controls.Add(groupBox1);
		panel1.Controls.Add(CA205410);
		panel1.Controls.Add(bunifuCards2);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(750, 404);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		lblStatus.AutoSize = true;
		lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
		lblStatus.Location = new System.Drawing.Point(435, 59);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(70, 16);
		lblStatus.TabIndex = 52;
		lblStatus.Text = "Checking...";
		lblStatus.Visible = false;
		grChuaTao.Controls.Add(txtChuaTao);
		grChuaTao.ForeColor = System.Drawing.Color.DarkRed;
		grChuaTao.Location = new System.Drawing.Point(521, 91);
		grChuaTao.Name = "grChuaTao";
		grChuaTao.Size = new System.Drawing.Size(221, 307);
		grChuaTao.TabIndex = 51;
		grChuaTao.TabStop = false;
		grChuaTao.Text = "DIE (0)";
		txtChuaTao.Dock = System.Windows.Forms.DockStyle.Fill;
		txtChuaTao.Location = new System.Drawing.Point(3, 19);
		txtChuaTao.Name = "txtChuaTao";
		txtChuaTao.Size = new System.Drawing.Size(215, 285);
		txtChuaTao.TabIndex = 50;
		txtChuaTao.Text = "";
		txtChuaTao.WordWrap = false;
		txtChuaTao.TextChanged += new System.EventHandler(txtChuaTao_TextChanged);
		AD34CE20.Controls.Add(F12E0690);
		AD34CE20.ForeColor = System.Drawing.Color.DarkGreen;
		AD34CE20.Location = new System.Drawing.Point(294, 91);
		AD34CE20.Name = "grDaTao";
		AD34CE20.Size = new System.Drawing.Size(221, 307);
		AD34CE20.TabIndex = 51;
		AD34CE20.TabStop = false;
		AD34CE20.Text = "LIVE (0)";
		F12E0690.Dock = System.Windows.Forms.DockStyle.Fill;
		F12E0690.Location = new System.Drawing.Point(3, 19);
		F12E0690.Name = "txtDaTao";
		F12E0690.Size = new System.Drawing.Size(215, 285);
		F12E0690.TabIndex = 50;
		F12E0690.Text = "";
		F12E0690.WordWrap = false;
		F12E0690.TextChanged += new System.EventHandler(BF2B0C9B);
		groupBox1.Controls.Add(cbbTypeProxy);
		groupBox1.Controls.Add(label3);
		groupBox1.Controls.Add(txtInput);
		groupBox1.Location = new System.Drawing.Point(6, 40);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new System.Drawing.Size(282, 358);
		groupBox1.TabIndex = 51;
		groupBox1.TabStop = false;
		groupBox1.Text = "Nhập Proxy (0)";
		cbbTypeProxy.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeProxy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeProxy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbTypeProxy.FormattingEnabled = true;
		cbbTypeProxy.Items.AddRange(new object[2] { "HTTP/HTTPS", "Sock5" });
		cbbTypeProxy.Location = new System.Drawing.Point(83, 324);
		cbbTypeProxy.Name = "cbbTypeProxy";
		cbbTypeProxy.Size = new System.Drawing.Size(193, 24);
		cbbTypeProxy.TabIndex = 126;
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(6, 327);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(70, 16);
		label3.TabIndex = 125;
		label3.Text = "Loa\u0323i Proxy:";
		txtInput.Location = new System.Drawing.Point(9, 19);
		txtInput.Name = "txtInput";
		txtInput.Size = new System.Drawing.Size(267, 299);
		txtInput.TabIndex = 50;
		txtInput.Text = "";
		txtInput.WordWrap = false;
		txtInput.TextChanged += new System.EventHandler(F22F6321);
		CA205410.BackColor = System.Drawing.Color.Green;
		CA205410.Cursor = System.Windows.Forms.Cursors.Hand;
		CA205410.FlatAppearance.BorderSize = 0;
		CA205410.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		CA205410.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CA205410.ForeColor = System.Drawing.Color.White;
		CA205410.Location = new System.Drawing.Point(294, 49);
		CA205410.Name = "btnAdd";
		CA205410.Size = new System.Drawing.Size(135, 36);
		CA205410.TabIndex = 45;
		CA205410.Text = "Check";
		CA205410.UseVisualStyleBackColor = false;
		CA205410.Click += new System.EventHandler(CA205410_Click);
		bunifuCards2.BackColor = System.Drawing.Color.White;
		bunifuCards2.BorderRadius = 0;
		bunifuCards2.BottomSahddow = true;
		bunifuCards2.color = System.Drawing.Color.SaddleBrown;
		bunifuCards2.Controls.Add(D53B2539);
		bunifuCards2.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards2.LeftSahddow = false;
		bunifuCards2.Location = new System.Drawing.Point(0, 0);
		bunifuCards2.Name = "bunifuCards2";
		bunifuCards2.RightSahddow = true;
		bunifuCards2.ShadowDepth = 20;
		bunifuCards2.Size = new System.Drawing.Size(748, 37);
		bunifuCards2.TabIndex = 43;
		D53B2539.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D53B2539.BackColor = System.Drawing.Color.White;
		D53B2539.Controls.Add(button2);
		D53B2539.Controls.Add(C49297B2);
		D53B2539.Controls.Add(btnMinimize);
		D53B2539.Controls.Add(B13A1A24);
		D53B2539.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D53B2539.Location = new System.Drawing.Point(0, 3);
		D53B2539.Name = "pnlHeader";
		D53B2539.Size = new System.Drawing.Size(748, 31);
		D53B2539.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = Class155.Bitmap_15;
		button2.Location = new System.Drawing.Point(717, 1);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(30, 30);
		button2.TabIndex = 77;
		button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(button2_Click);
		C49297B2.Cursor = System.Windows.Forms.Cursors.Default;
		C49297B2.Image = Class155.DD225F0D;
		C49297B2.Location = new System.Drawing.Point(3, 2);
		C49297B2.Name = "pictureBox1";
		C49297B2.Size = new System.Drawing.Size(34, 27);
		C49297B2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		C49297B2.TabIndex = 76;
		C49297B2.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Location = new System.Drawing.Point(899, 1);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(30, 30);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		B13A1A24.BackColor = System.Drawing.Color.Transparent;
		B13A1A24.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B13A1A24.Dock = System.Windows.Forms.DockStyle.Fill;
		B13A1A24.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B13A1A24.ForeColor = System.Drawing.Color.Black;
		B13A1A24.Location = new System.Drawing.Point(0, 0);
		B13A1A24.Name = "lblTitle";
		B13A1A24.Size = new System.Drawing.Size(748, 31);
		B13A1A24.TabIndex = 12;
		B13A1A24.Text = "Check Proxy";
		B13A1A24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		E3097E31.Fixed = true;
		E3097E31.Horizontal = true;
		E3097E31.TargetControl = B13A1A24;
		E3097E31.Vertical = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(750, 404);
		base.Controls.Add(panel1);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fTienIchCheckProxy";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fTienIchCheckProxy_Load);
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		grChuaTao.ResumeLayout(false);
		AD34CE20.ResumeLayout(false);
		groupBox1.ResumeLayout(false);
		groupBox1.PerformLayout();
		bunifuCards2.ResumeLayout(false);
		D53B2539.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)C49297B2).EndInit();
		ResumeLayout(false);
	}

	[CompilerGenerated]
	private void BCB89124()
	{
		lblStatus.Visible = true;
	}

	[CompilerGenerated]
	private void method_1()
	{
		lblStatus.Visible = false;
	}
}
