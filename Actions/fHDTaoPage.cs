using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDTaoPage : Form
{
	internal GClass4 F82E652C;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal static bool B52DFEBC;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown nudSoLuongFrom;

	internal TextBox F2330119;

	internal Label label3;

	internal Label label1;

	internal Button A03915BA;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button C2BEC393;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal RichTextBox txtPageName;

	internal RichTextBox B3AE4A3F;

	internal Label lblPageName;

	internal Label lblCatagory;

	internal TextBox txtToCookie;

	internal Label lblToCookie;

	internal CheckBox F80D11AA;

	internal Label F8A604B3;

	internal Label label9;

	public static bool Boolean_0
	{
		[CompilerGenerated]
		get
		{
			return B52DFEBC;
		}
		[CompilerGenerated]
		set
		{
			B52DFEBC = value;
		}
	}

	public fHDTaoPage(string string_3, string string_4 = "")
	{
		InitializeComponent();
		Boolean_0 = false;
		string_0 = string_3;
		string_2 = string_4;
		string aA239C = Language.GetValue(bunifuCustomLabel1.Text).Replace("Cấu hình ", "").Replace("Configure ", "");
		string text = base.Name.Substring(1);
		Class154.FA0E41AD(text, aA239C);
		string text2 = "";
		if (string_4 == "")
		{
			DataTable dataTable = Class154.BD904B3B(text);
			string_1 = dataTable.Rows[0]["Id_TuongTac"].ToString();
			F2330119.Text = Language.GetValue(dataTable.Rows[0]["MoTa"].ToString());
		}
		else
		{
			DataTable dataTable2 = Class154.E6AD9687(string_4);
			text2 = dataTable2.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = Language.GetValue("Câ\u0323p nhâ\u0323t");
			F2330119.Text = dataTable2.Rows[0]["TenHanhDong"].ToString();
		}
		F82E652C = new GClass4(text2, F79F9AB5: true);
		Language.CD21F0A9(this);
		lblToCookie.Visible = Base.bool_0;
		txtToCookie.Visible = Base.bool_0;
	}

	private void fHDTaoPage_Load(object sender, EventArgs e)
	{
		try
		{
			FormLoadHelper.SetNud(nudSoLuongFrom, F82E652C.method_2("nudSoLuongFrom", 1));
			FormLoadHelper.SetNud(nudSoLuongTo, F82E652C.method_2("nudSoLuongTo", 1));
			FormLoadHelper.SetNud(nudDelayFrom, F82E652C.method_2("nudDelayFrom", 3));
			FormLoadHelper.SetNud(nudDelayTo, F82E652C.method_2("nudDelayTo", 5));
			txtPageName.Text = F82E652C.BDB80B23("txtPageName");
			B3AE4A3F.Text = F82E652C.BDB80B23("txtCatagory");
			F80D11AA.Checked = F82E652C.method_3("ckbAutoDeleteContent");
			txtToCookie.Text = F82E652C.BDB80B23("txtToCookie");
		}
		catch
		{
		}
		txtPageName.AF8ADE0B("Nhập tên page (có thể sử dụng ký tự * để random 1 số từ 0 -> 9, ví dụ: Phần mềm nuôi nick ***)...");
		B3AE4A3F.AF8ADE0B("Nhập tên danh mục page bằng tiếng anh (ví dụ: digital creator, creator)...");
	}

	private void E32FB180(object sender, EventArgs e)
	{
		Close();
	}

	private void D33E1224(object sender, EventArgs e)
	{
		string text = F2330119.Text.Trim();
		if (text == "")
		{
			MsBoxHelper.Show("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass4 gClass = new GClass4();
		gClass.method_4("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_4("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_4("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_4("nudDelayTo", nudDelayTo.Value);
		gClass.method_4("txtPageName", (txtPageName.Text == Language.GetValue("Nhập tên page (có thể sử dụng ký tự * để random 1 số từ 0 -> 9, ví dụ: Phần mềm nuôi nick ***)...")) ? "" : txtPageName.Text);
		gClass.method_4("txtCatagory", (B3AE4A3F.Text == Language.GetValue("Nhập tên danh mục page bằng tiếng anh (ví dụ: digital creator, creator)...")) ? "" : B3AE4A3F.Text);
		gClass.method_4("ckbAutoDeleteContent", F80D11AA.Checked);
		gClass.method_4("txtToCookie", txtToCookie.Text);
		string e013A = gClass.ED11179C();
		if (string_2 == "")
		{
			if (MsBoxHelper.D41C45AC("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class154.smethod_11(string_0, text, string_1, e013A))
				{
					Boolean_0 = true;
					Close();
				}
				else
				{
					MsBoxHelper.Show("Thêm thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
				}
			}
		}
		else if (MsBoxHelper.D41C45AC("Ba\u0323n co\u0301 muô\u0301n câ\u0323p nhâ\u0323t ha\u0300nh đô\u0323ng?") == DialogResult.Yes)
		{
			if (Class154.smethod_13(string_2, text, e013A))
			{
				Boolean_0 = true;
				Close();
			}
			else
			{
				MsBoxHelper.Show("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void A03915BA_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void C114EEB3(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void txtPageName_TextChanged(object sender, EventArgs e)
	{
		Commom.A9BCAF05(txtPageName, lblPageName);
	}

	private void E40A2E16(object sender, EventArgs e)
	{
		Commom.A9BCAF05(B3AE4A3F, lblCatagory);
	}

	protected override void Dispose(bool AA0D663D)
	{
		if (AA0D663D && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(AA0D663D);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDTaoPage));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		C2BEC393 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		F80D11AA = new System.Windows.Forms.CheckBox();
		txtPageName = new System.Windows.Forms.RichTextBox();
		B3AE4A3F = new System.Windows.Forms.RichTextBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		lblPageName = new System.Windows.Forms.Label();
		lblCatagory = new System.Windows.Forms.Label();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		F2330119 = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		A03915BA = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		txtToCookie = new System.Windows.Forms.TextBox();
		lblToCookie = new System.Windows.Forms.Label();
		F8A604B3 = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(352, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Tạo page";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(C2BEC393);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(352, 31);
		pnlHeader.TabIndex = 9;
		C2BEC393.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		C2BEC393.Cursor = System.Windows.Forms.Cursors.Hand;
		C2BEC393.FlatAppearance.BorderSize = 0;
		C2BEC393.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C2BEC393.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C2BEC393.ForeColor = System.Drawing.Color.White;
		C2BEC393.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		C2BEC393.Location = new System.Drawing.Point(321, 1);
		C2BEC393.Name = "button1";
		C2BEC393.Size = new System.Drawing.Size(30, 30);
		C2BEC393.TabIndex = 77;
		C2BEC393.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		C2BEC393.UseVisualStyleBackColor = true;
		C2BEC393.Click += new System.EventHandler(E32FB180);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = Class155.DD225F0D;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(F8A604B3);
		panel1.Controls.Add(label9);
		panel1.Controls.Add(F80D11AA);
		panel1.Controls.Add(txtPageName);
		panel1.Controls.Add(B3AE4A3F);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(lblPageName);
		panel1.Controls.Add(lblCatagory);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(nudSoLuongFrom);
		panel1.Controls.Add(F2330119);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(A03915BA);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Controls.Add(txtToCookie);
		panel1.Controls.Add(lblToCookie);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(355, 438);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(C114EEB3);
		F80D11AA.AutoSize = true;
		F80D11AA.Cursor = System.Windows.Forms.Cursors.Hand;
		F80D11AA.Location = new System.Drawing.Point(132, 133);
		F80D11AA.Name = "ckbAutoDeleteContent";
		F80D11AA.Size = new System.Drawing.Size(169, 20);
		F80D11AA.TabIndex = 177;
		F80D11AA.Text = "Xóa nội dung đã sư\u0309 du\u0323ng";
		F80D11AA.UseVisualStyleBackColor = true;
		txtPageName.Location = new System.Drawing.Point(30, 153);
		txtPageName.Name = "txtPageName";
		txtPageName.Size = new System.Drawing.Size(295, 98);
		txtPageName.TabIndex = 47;
		txtPageName.Text = "";
		txtPageName.WordWrap = false;
		txtPageName.TextChanged += new System.EventHandler(txtPageName_TextChanged);
		B3AE4A3F.Location = new System.Drawing.Point(30, 272);
		B3AE4A3F.Name = "txtCatagory";
		B3AE4A3F.Size = new System.Drawing.Size(295, 98);
		B3AE4A3F.TabIndex = 47;
		B3AE4A3F.Text = "";
		B3AE4A3F.WordWrap = false;
		B3AE4A3F.TextChanged += new System.EventHandler(E40A2E16);
		nudDelayTo.Location = new System.Drawing.Point(229, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		lblPageName.AutoSize = true;
		lblPageName.Location = new System.Drawing.Point(27, 135);
		lblPageName.Name = "lblPageName";
		lblPageName.Size = new System.Drawing.Size(87, 16);
		lblPageName.TabIndex = 0;
		lblPageName.Text = "Tên page (0):";
		lblCatagory.AutoSize = true;
		lblCatagory.Location = new System.Drawing.Point(27, 254);
		lblCatagory.Name = "lblCatagory";
		lblCatagory.Size = new System.Drawing.Size(122, 16);
		lblCatagory.TabIndex = 0;
		lblCatagory.Text = "Danh mục page (0):";
		nudDelayFrom.Location = new System.Drawing.Point(132, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(199, 109);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(18, 16);
		label7.TabIndex = 46;
		label7.Text = ">";
		nudSoLuongTo.Location = new System.Drawing.Point(229, 78);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 2;
		nudSoLuongFrom.Location = new System.Drawing.Point(132, 78);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 1;
		F2330119.Location = new System.Drawing.Point(132, 49);
		F2330119.Name = "txtTenHanhDong";
		F2330119.Size = new System.Drawing.Size(194, 23);
		F2330119.TabIndex = 0;
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(199, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(18, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		A03915BA.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		A03915BA.BackColor = System.Drawing.Color.Maroon;
		A03915BA.Cursor = System.Windows.Forms.Cursors.Hand;
		A03915BA.FlatAppearance.BorderSize = 0;
		A03915BA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A03915BA.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A03915BA.ForeColor = System.Drawing.Color.White;
		A03915BA.Location = new System.Drawing.Point(184, 394);
		A03915BA.Name = "btnCancel";
		A03915BA.Size = new System.Drawing.Size(92, 29);
		A03915BA.TabIndex = 7;
		A03915BA.Text = "Đóng";
		A03915BA.UseVisualStyleBackColor = false;
		A03915BA.Click += new System.EventHandler(A03915BA_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(77, 394);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(D33E1224);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(352, 37);
		bunifuCards1.TabIndex = 28;
		txtToCookie.Location = new System.Drawing.Point(147, 375);
		txtToCookie.Name = "txtToCookie";
		txtToCookie.Size = new System.Drawing.Size(178, 23);
		txtToCookie.TabIndex = 0;
		lblToCookie.AutoSize = true;
		lblToCookie.Location = new System.Drawing.Point(27, 377);
		lblToCookie.Name = "lblToCookie";
		lblToCookie.Size = new System.Drawing.Size(114, 16);
		lblToCookie.TabIndex = 31;
		lblToCookie.Text = "Cookie nhận page:";
		F8A604B3.AutoSize = true;
		F8A604B3.Location = new System.Drawing.Point(27, 109);
		F8A604B3.Name = "label2";
		F8A604B3.Size = new System.Drawing.Size(87, 16);
		F8A604B3.TabIndex = 178;
		F8A604B3.Text = "Gia\u0303n ca\u0301ch (s):";
		label9.AutoSize = true;
		label9.Location = new System.Drawing.Point(27, 80);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(63, 16);
		label9.TabIndex = 179;
		label9.Text = "Sô\u0301 lươ\u0323ng:";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(355, 438);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDTaoPage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDTaoPage_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
