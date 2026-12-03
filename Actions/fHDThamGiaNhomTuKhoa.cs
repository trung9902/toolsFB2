using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDThamGiaNhomTuKhoa : Form
{
	internal GClass4 gclass4_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl BC83F4B2;

	internal Panel C720BD87;

	internal NumericUpDown FC3F3DB3;

	internal NumericUpDown A201D5BB;

	internal TextBox E30D69BE;

	internal Label label3;

	internal Label label4;

	internal Label label1;

	internal Button AF98F523;

	internal Button E8328C06;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button D783C535;

	internal PictureBox CABA8A90;

	internal BunifuCustomLabel BE21B811;

	internal Label lblTuKhoa;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal Label label6;

	internal RichTextBox txtTuKhoa;

	internal ToolTip toolTip_0;

	internal Panel FE2DC62D;

	internal CheckBox ckbTuDongTraLoiCauHoi;

	internal Label lblCauTraLoi;

	internal RichTextBox txtCauTraLoi;

	internal Panel E4235A96;

	internal RichTextBox C120DEA6;

	internal Label lblGroupId;

	internal CheckBox F793392F;

	internal Label label2;

	internal Label AEA12D02;

	public static bool C387DA8F
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public fHDThamGiaNhomTuKhoa(string string_3, string B03FA29A = "")
	{
		InitializeComponent();
		C387DA8F = false;
		string_0 = string_3;
		string_2 = B03FA29A;
		string aA239C = Language.GetValue(BE21B811.Text).Replace("Cấu hình ", "").Replace("Configure ", "");
		string text = base.Name.Substring(1);
		Class154.FA0E41AD(text, aA239C);
		string text2 = "";
		if (B03FA29A == "")
		{
			DataTable dataTable = Class154.BD904B3B(text);
			string_1 = dataTable.Rows[0]["Id_TuongTac"].ToString();
			E30D69BE.Text = Language.GetValue(dataTable.Rows[0]["MoTa"].ToString());
		}
		else
		{
			DataTable dataTable2 = Class154.E6AD9687(B03FA29A);
			text2 = dataTable2.Rows[0]["CauHinh"].ToString();
			E8328C06.Text = Language.GetValue("Câ\u0323p nhâ\u0323t");
			E30D69BE.Text = dataTable2.Rows[0]["TenHanhDong"].ToString();
		}
		gclass4_0 = new GClass4(text2, F79F9AB5: true);
		Language.CD21F0A9(this);
		base.Width = (Base.DB801CBD ? 677 : 355);
	}

	private void F7BCA53D(object sender, EventArgs e)
	{
		try
		{
			FormLoadHelper.SetNud(A201D5BB, gclass4_0.method_2("nudSoLuongFrom", 3));
			FormLoadHelper.SetNud(FC3F3DB3, gclass4_0.method_2("nudSoLuongTo", 3));
			FormLoadHelper.SetNud(nudDelayFrom, gclass4_0.method_2("nudDelayFrom", 3));
			FormLoadHelper.SetNud(nudDelayTo, gclass4_0.method_2("nudDelayTo", 5));
			txtTuKhoa.Text = gclass4_0.BDB80B23("txtTuKhoa");
			ckbTuDongTraLoiCauHoi.Checked = gclass4_0.method_3("ckbTuDongTraLoiCauHoi");
			txtCauTraLoi.Text = gclass4_0.BDB80B23("txtCauTraLoi");
			F793392F.Checked = gclass4_0.method_3("ckbGroupId");
			C120DEA6.Text = gclass4_0.BDB80B23("txtGroupId");
		}
		catch
		{
		}
		method_0();
	}

	private void method_0()
	{
		F4A77AA4(null, null);
		A3BD0FAF(null, null);
	}

	private void AD0194AC(object sender, EventArgs e)
	{
		Close();
	}

	private void E8328C06_Click(object sender, EventArgs e)
	{
		string text = E30D69BE.Text.Trim();
		if (text == "")
		{
			MsBoxHelper.Show("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		List<string> list_ = txtTuKhoa.Lines.ToList();
		list_ = Commom.smethod_36(list_);
		if (list_.Count == 0)
		{
			MsBoxHelper.Show("Vui lo\u0300ng nhâ\u0323p danh sách từ khóa!", 3);
			return;
		}
		if (ckbTuDongTraLoiCauHoi.Checked)
		{
			list_ = txtCauTraLoi.Lines.ToList();
			list_ = Commom.smethod_36(list_);
			if (list_.Count == 0)
			{
				MsBoxHelper.Show("Vui lo\u0300ng nhâ\u0323p danh sách câu trả lời!", 3);
				return;
			}
		}
		GClass4 gClass = new GClass4();
		gClass.method_4("nudSoLuongFrom", A201D5BB.Value);
		gClass.method_4("nudSoLuongTo", FC3F3DB3.Value);
		gClass.method_4("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_4("nudDelayTo", nudDelayTo.Value);
		gClass.method_4("txtTuKhoa", txtTuKhoa.Text.Trim());
		gClass.method_4("ckbTuDongTraLoiCauHoi", ckbTuDongTraLoiCauHoi.Checked);
		gClass.method_4("txtCauTraLoi", txtCauTraLoi.Text.Trim());
		gClass.method_4("ckbGroupId", F793392F.Checked);
		gClass.method_4("txtGroupId", C120DEA6.Text.Trim());
		string e013A = gClass.ED11179C();
		if (string_2 == "")
		{
			if (MsBoxHelper.D41C45AC("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class154.smethod_11(string_0, text, string_1, e013A))
				{
					C387DA8F = true;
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
				C387DA8F = true;
				Close();
			}
			else
			{
				MsBoxHelper.Show("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void EE14893C(object sender, EventArgs e)
	{
		Close();
	}

	private void E214BF20(object sender, PaintEventArgs e)
	{
		if (C720BD87.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, C720BD87.ClientSize.Width - num, C720BD87.ClientSize.Height - num));
		}
	}

	private void BA0DF00D(object sender, EventArgs e)
	{
		Commom.A9BCAF05(sender as RichTextBox, lblTuKhoa);
	}

	private void F4A77AA4(object sender, EventArgs e)
	{
		FE2DC62D.Enabled = ckbTuDongTraLoiCauHoi.Checked;
	}

	private void txtCauTraLoi_TextChanged(object sender, EventArgs e)
	{
		Commom.A9BCAF05(sender as RichTextBox, lblCauTraLoi);
	}

	private void C120DEA6_TextChanged(object sender, EventArgs e)
	{
		Commom.A9BCAF05(sender as RichTextBox, lblGroupId);
	}

	private void A3BD0FAF(object sender, EventArgs e)
	{
		E4235A96.Enabled = F793392F.Checked;
	}

	protected override void Dispose(bool F9180004)
	{
		if (F9180004 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(F9180004);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDThamGiaNhomTuKhoa));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		BE21B811 = new Bunifu.Framework.UI.BunifuCustomLabel();
		BC83F4B2 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		D783C535 = new System.Windows.Forms.Button();
		CABA8A90 = new System.Windows.Forms.PictureBox();
		C720BD87 = new System.Windows.Forms.Panel();
		label2 = new System.Windows.Forms.Label();
		AEA12D02 = new System.Windows.Forms.Label();
		E4235A96 = new System.Windows.Forms.Panel();
		C120DEA6 = new System.Windows.Forms.RichTextBox();
		lblGroupId = new System.Windows.Forms.Label();
		FE2DC62D = new System.Windows.Forms.Panel();
		txtCauTraLoi = new System.Windows.Forms.RichTextBox();
		lblCauTraLoi = new System.Windows.Forms.Label();
		F793392F = new System.Windows.Forms.CheckBox();
		ckbTuDongTraLoiCauHoi = new System.Windows.Forms.CheckBox();
		txtTuKhoa = new System.Windows.Forms.RichTextBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		lblTuKhoa = new System.Windows.Forms.Label();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		FC3F3DB3 = new System.Windows.Forms.NumericUpDown();
		A201D5BB = new System.Windows.Forms.NumericUpDown();
		E30D69BE = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		AF98F523 = new System.Windows.Forms.Button();
		E8328C06 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)CABA8A90).BeginInit();
		C720BD87.SuspendLayout();
		E4235A96.SuspendLayout();
		FE2DC62D.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)FC3F3DB3).BeginInit();
		((System.ComponentModel.ISupportInitialize)A201D5BB).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = BE21B811;
		bunifuDragControl_0.Vertical = true;
		BE21B811.BackColor = System.Drawing.Color.Transparent;
		BE21B811.Cursor = System.Windows.Forms.Cursors.SizeAll;
		BE21B811.Dock = System.Windows.Forms.DockStyle.Fill;
		BE21B811.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BE21B811.ForeColor = System.Drawing.Color.Black;
		BE21B811.Location = new System.Drawing.Point(0, 0);
		BE21B811.Name = "bunifuCustomLabel1";
		BE21B811.Size = new System.Drawing.Size(352, 31);
		BE21B811.TabIndex = 12;
		BE21B811.Text = "Cấu hình Tham gia nhóm theo từ khóa";
		BE21B811.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		BC83F4B2.Fixed = true;
		BC83F4B2.Horizontal = true;
		BC83F4B2.TargetControl = pnlHeader;
		BC83F4B2.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(D783C535);
		pnlHeader.Controls.Add(CABA8A90);
		pnlHeader.Controls.Add(BE21B811);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(352, 31);
		pnlHeader.TabIndex = 9;
		D783C535.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		D783C535.Cursor = System.Windows.Forms.Cursors.Hand;
		D783C535.FlatAppearance.BorderSize = 0;
		D783C535.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D783C535.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D783C535.ForeColor = System.Drawing.Color.White;
		D783C535.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		D783C535.Location = new System.Drawing.Point(321, 1);
		D783C535.Name = "button1";
		D783C535.Size = new System.Drawing.Size(30, 30);
		D783C535.TabIndex = 77;
		D783C535.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		D783C535.UseVisualStyleBackColor = true;
		D783C535.Click += new System.EventHandler(AD0194AC);
		CABA8A90.Cursor = System.Windows.Forms.Cursors.Default;
		CABA8A90.Image = Class155.DD225F0D;
		CABA8A90.Location = new System.Drawing.Point(3, 2);
		CABA8A90.Name = "pictureBox1";
		CABA8A90.Size = new System.Drawing.Size(34, 27);
		CABA8A90.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		CABA8A90.TabIndex = 76;
		CABA8A90.TabStop = false;
		C720BD87.BackColor = System.Drawing.Color.White;
		C720BD87.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C720BD87.Controls.Add(label2);
		C720BD87.Controls.Add(AEA12D02);
		C720BD87.Controls.Add(E4235A96);
		C720BD87.Controls.Add(FE2DC62D);
		C720BD87.Controls.Add(F793392F);
		C720BD87.Controls.Add(ckbTuDongTraLoiCauHoi);
		C720BD87.Controls.Add(txtTuKhoa);
		C720BD87.Controls.Add(nudDelayTo);
		C720BD87.Controls.Add(lblTuKhoa);
		C720BD87.Controls.Add(nudDelayFrom);
		C720BD87.Controls.Add(label7);
		C720BD87.Controls.Add(label6);
		C720BD87.Controls.Add(FC3F3DB3);
		C720BD87.Controls.Add(A201D5BB);
		C720BD87.Controls.Add(E30D69BE);
		C720BD87.Controls.Add(label3);
		C720BD87.Controls.Add(label4);
		C720BD87.Controls.Add(label1);
		C720BD87.Controls.Add(AF98F523);
		C720BD87.Controls.Add(E8328C06);
		C720BD87.Controls.Add(bunifuCards1);
		C720BD87.Cursor = System.Windows.Forms.Cursors.Arrow;
		C720BD87.Dock = System.Windows.Forms.DockStyle.Fill;
		C720BD87.Location = new System.Drawing.Point(0, 0);
		C720BD87.Name = "panel1";
		C720BD87.Size = new System.Drawing.Size(355, 532);
		C720BD87.TabIndex = 0;
		C720BD87.Paint += new System.Windows.Forms.PaintEventHandler(E214BF20);
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 109);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(87, 16);
		label2.TabIndex = 117;
		label2.Text = "Gia\u0303n ca\u0301ch (s):";
		AEA12D02.AutoSize = true;
		AEA12D02.Location = new System.Drawing.Point(27, 80);
		AEA12D02.Name = "label9";
		AEA12D02.Size = new System.Drawing.Size(63, 16);
		AEA12D02.TabIndex = 118;
		AEA12D02.Text = "Sô\u0301 lươ\u0323ng:";
		E4235A96.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		E4235A96.Controls.Add(C120DEA6);
		E4235A96.Controls.Add(lblGroupId);
		E4235A96.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E4235A96.Location = new System.Drawing.Point(365, 159);
		E4235A96.Name = "plGroupId";
		E4235A96.Size = new System.Drawing.Size(278, 306);
		E4235A96.TabIndex = 116;
		C120DEA6.Location = new System.Drawing.Point(6, 23);
		C120DEA6.Name = "txtGroupId";
		C120DEA6.Size = new System.Drawing.Size(266, 278);
		C120DEA6.TabIndex = 117;
		C120DEA6.Text = "";
		C120DEA6.WordWrap = false;
		C120DEA6.TextChanged += new System.EventHandler(C120DEA6_TextChanged);
		lblGroupId.AutoSize = true;
		lblGroupId.Location = new System.Drawing.Point(3, 4);
		lblGroupId.Name = "lblGroupId";
		lblGroupId.Size = new System.Drawing.Size(143, 16);
		lblGroupId.TabIndex = 0;
		lblGroupId.Text = "Danh sách Id nhóm (0):";
		FE2DC62D.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		FE2DC62D.Controls.Add(txtCauTraLoi);
		FE2DC62D.Controls.Add(lblCauTraLoi);
		FE2DC62D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		FE2DC62D.Location = new System.Drawing.Point(30, 324);
		FE2DC62D.Name = "plTuongTac";
		FE2DC62D.Size = new System.Drawing.Size(296, 141);
		FE2DC62D.TabIndex = 116;
		txtCauTraLoi.Location = new System.Drawing.Point(6, 23);
		txtCauTraLoi.Name = "txtCauTraLoi";
		txtCauTraLoi.Size = new System.Drawing.Size(266, 113);
		txtCauTraLoi.TabIndex = 117;
		txtCauTraLoi.Text = "";
		txtCauTraLoi.WordWrap = false;
		txtCauTraLoi.TextChanged += new System.EventHandler(txtCauTraLoi_TextChanged);
		lblCauTraLoi.AutoSize = true;
		lblCauTraLoi.Location = new System.Drawing.Point(3, 4);
		lblCauTraLoi.Name = "lblCauTraLoi";
		lblCauTraLoi.Size = new System.Drawing.Size(153, 16);
		lblCauTraLoi.TabIndex = 0;
		lblCauTraLoi.Text = "Danh sách câu trả lời (0):";
		F793392F.AutoSize = true;
		F793392F.Cursor = System.Windows.Forms.Cursors.Hand;
		F793392F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		F793392F.Location = new System.Drawing.Point(365, 138);
		F793392F.Name = "ckbGroupId";
		F793392F.Size = new System.Drawing.Size(260, 20);
		F793392F.TabIndex = 115;
		F793392F.Text = "Chỉ tham gia nhóm thuộc danh sách sau:";
		F793392F.UseVisualStyleBackColor = true;
		F793392F.CheckedChanged += new System.EventHandler(A3BD0FAF);
		ckbTuDongTraLoiCauHoi.AutoSize = true;
		ckbTuDongTraLoiCauHoi.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongTraLoiCauHoi.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		ckbTuDongTraLoiCauHoi.Location = new System.Drawing.Point(30, 302);
		ckbTuDongTraLoiCauHoi.Name = "ckbTuDongTraLoiCauHoi";
		ckbTuDongTraLoiCauHoi.Size = new System.Drawing.Size(156, 20);
		ckbTuDongTraLoiCauHoi.TabIndex = 115;
		ckbTuDongTraLoiCauHoi.Text = "Tự động trả lời câu hỏi";
		ckbTuDongTraLoiCauHoi.UseVisualStyleBackColor = true;
		ckbTuDongTraLoiCauHoi.CheckedChanged += new System.EventHandler(F4A77AA4);
		txtTuKhoa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtTuKhoa.Location = new System.Drawing.Point(31, 159);
		txtTuKhoa.Name = "txtTuKhoa";
		txtTuKhoa.Size = new System.Drawing.Size(295, 136);
		txtTuKhoa.TabIndex = 114;
		txtTuKhoa.Text = "";
		txtTuKhoa.WordWrap = false;
		txtTuKhoa.TextChanged += new System.EventHandler(BA0DF00D);
		nudDelayTo.Location = new System.Drawing.Point(229, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		lblTuKhoa.AutoSize = true;
		lblTuKhoa.Location = new System.Drawing.Point(27, 139);
		lblTuKhoa.Name = "lblTuKhoa";
		lblTuKhoa.Size = new System.Drawing.Size(139, 16);
		lblTuKhoa.TabIndex = 0;
		lblTuKhoa.Text = "Danh sa\u0301ch từ khóa (0):";
		nudDelayFrom.Location = new System.Drawing.Point(132, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(194, 109);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(287, 109);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(30, 16);
		label6.TabIndex = 45;
		label6.Text = "giây";
		FC3F3DB3.Location = new System.Drawing.Point(229, 78);
		FC3F3DB3.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		FC3F3DB3.Name = "nudSoLuongTo";
		FC3F3DB3.Size = new System.Drawing.Size(56, 23);
		FC3F3DB3.TabIndex = 2;
		A201D5BB.Location = new System.Drawing.Point(132, 78);
		A201D5BB.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A201D5BB.Name = "nudSoLuongFrom";
		A201D5BB.Size = new System.Drawing.Size(56, 23);
		A201D5BB.TabIndex = 1;
		E30D69BE.Location = new System.Drawing.Point(132, 49);
		E30D69BE.Name = "txtTenHanhDong";
		E30D69BE.Size = new System.Drawing.Size(194, 23);
		E30D69BE.TabIndex = 0;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(194, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(287, 80);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(39, 16);
		label4.TabIndex = 35;
		label4.Text = "nhóm";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		AF98F523.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		AF98F523.BackColor = System.Drawing.Color.Maroon;
		AF98F523.Cursor = System.Windows.Forms.Cursors.Hand;
		AF98F523.FlatAppearance.BorderSize = 0;
		AF98F523.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AF98F523.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AF98F523.ForeColor = System.Drawing.Color.White;
		AF98F523.Location = new System.Drawing.Point(186, 486);
		AF98F523.Name = "btnCancel";
		AF98F523.Size = new System.Drawing.Size(92, 29);
		AF98F523.TabIndex = 7;
		AF98F523.Text = "Đóng";
		AF98F523.UseVisualStyleBackColor = false;
		AF98F523.Click += new System.EventHandler(EE14893C);
		E8328C06.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		E8328C06.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		E8328C06.Cursor = System.Windows.Forms.Cursors.Hand;
		E8328C06.FlatAppearance.BorderSize = 0;
		E8328C06.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E8328C06.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E8328C06.ForeColor = System.Drawing.Color.White;
		E8328C06.Location = new System.Drawing.Point(79, 486);
		E8328C06.Name = "btnAdd";
		E8328C06.Size = new System.Drawing.Size(92, 29);
		E8328C06.TabIndex = 6;
		E8328C06.Text = "Thêm";
		E8328C06.UseVisualStyleBackColor = false;
		E8328C06.Click += new System.EventHandler(E8328C06_Click);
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
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 0;
		toolTip_0.InitialDelay = 0;
		toolTip_0.ReshowDelay = 0;
		toolTip_0.ShowAlways = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(355, 532);
		base.Controls.Add(C720BD87);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDThamGiaNhomTuKhoa";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(F7BCA53D);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)CABA8A90).EndInit();
		C720BD87.ResumeLayout(false);
		C720BD87.PerformLayout();
		E4235A96.ResumeLayout(false);
		E4235A96.PerformLayout();
		FE2DC62D.ResumeLayout(false);
		FE2DC62D.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)FC3F3DB3).EndInit();
		((System.ComponentModel.ISupportInitialize)A201D5BB).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
