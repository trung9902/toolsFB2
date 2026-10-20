using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fQuanLyNhom : Form
{
	internal bool B8370E01 = false;

	internal List<string> list_0;

	internal List<string> list_1 = new List<string>();

	internal List<string> E0235E9D = new List<string>();

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel D3AEE499;

	internal Button btnMinimize;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox pictureBox1;

	internal ContextMenuStrip ctmsAcc;

	internal ToolStripMenuItem A8AFB93D;

	internal ToolStripMenuItem FC0CE0B5;

	internal ToolStripMenuItem liveToolStripMenuItem;

	internal ToolStripMenuItem tinhTrangToolStripMenuItem;

	internal ToolStripMenuItem B20E301C;

	internal ToolStripMenuItem E130B736;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal ToolStripMenuItem trueToolStripMenuItem;

	internal ToolStripMenuItem falseToolStripMenuItem;

	internal StatusStrip C19F2A8D;

	internal ToolStripStatusLabel toolStripStatusLabel4;

	internal ToolStripStatusLabel lblCountHighline;

	internal ToolStripStatusLabel toolStripStatusLabel5;

	internal ToolStripStatusLabel EA1FA594;

	internal ToolStripStatusLabel DD31E926;

	internal ToolStripStatusLabel FF3D242F;

	internal DataGridViewTextBoxColumn BA9714A0;

	internal DataGridViewTextBoxColumn cThanhVien;

	internal DataGridViewTextBoxColumn cTen;

	internal DataGridViewTextBoxColumn E19F75A8;

	internal DataGridViewTextBoxColumn cStt;

	internal DataGridViewCheckBoxColumn DC88141E;

	internal DataGridView dtgvAcc;

	internal Label label1;

	internal ComboBox D6015904;

	public fQuanLyNhom(List<string> list_2)
	{
		InitializeComponent();
		Language.CD21F0A9(this);
		base.Icon = Class155.D596C6A5;
		pictureBox1.Image = Class155.DD225F0D;
		list_0 = list_2;
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void fQuanLyNhom_Load(object sender, EventArgs e)
	{
		method_1();
		method_0();
	}

	private void method_0()
	{
		try
		{
			E0235E9D = new List<string>();
			list_1 = new List<string>();
			string path = C5034B95.smethod_0("configBackupGroup").BDB80B23("txtFolderPath", Commom.smethod_95()) + "\\\\backupgroup";
			List<string> list = Directory.GetFiles(path).ToList();
			if (list_0.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(list[i]);
					if (!list_0.Contains(fileNameWithoutExtension))
					{
						list.RemoveAt(i--);
					}
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				string path2 = list[j];
				List<string> list2 = File.ReadAllText(path2).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).ToList();
				for (int k = 0; k < list2.Count; k++)
				{
					string text = list2[k].Replace(" |", " *").Replace("| ", "* ");
					if (text.Split('|').Length < 4)
					{
						for (int num = 0; num < 4 - text.Split('|').Length; num++)
						{
							text += "|";
						}
					}
					if (!E0235E9D.Contains(text.Split('|')[0]))
					{
						E0235E9D.Add(text.Split('|')[0]);
						list_1.Add(text);
					}
				}
			}
			dtgvAcc.Rows.Clear();
			for (int l = 0; l < list_1.Count; l++)
			{
				string text2 = list_1[l];
				dtgvAcc.Rows.Add(false, dtgvAcc.RowCount + 1, text2.Split('|')[0], text2.Split('|')[1], text2.Split('|')[2], text2.Split('|')[3].ToUpper());
			}
			method_4();
		}
		catch
		{
		}
	}

	private void D43FF981()
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			method_2(i, "cStt", i + 1);
		}
	}

	private void method_1()
	{
		List<string> list = new List<string> { "Tất cả", "Kiểm duyệt", "Không kiểm duyệt" };
		Commom.smethod_23(D6015904, list);
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		method_0();
	}

	public void method_2(int E5078596, string string_0, object E906E919)
	{
		EAB09F19.smethod_3(dtgvAcc, E5078596, string_0, E906E919);
	}

	public string method_3(int AF39ED33, string string_0)
	{
		return EAB09F19.E2A1ED2F(dtgvAcc, AF39ED33, string_0);
	}

	private void method_4()
	{
		try
		{
			FF3D242F.Text = dtgvAcc.RowCount.ToString();
		}
		catch
		{
		}
	}

	private void method_5(int CC133595 = -1)
	{
		if (CC133595 == -1)
		{
			CC133595 = 0;
			for (int i = 0; i < dtgvAcc.Rows.Count; i++)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
				{
					CC133595++;
				}
			}
		}
		EA1FA594.Text = CC133595.ToString();
	}

	private void FC0CE0B5_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			method_2(i, "cChose", true);
		}
		method_5(dtgvAcc.RowCount);
	}

	private void D78DF815(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			method_2(i, "cChose", false);
		}
		method_5(0);
	}

	private void D487F0A4(object sender, EventArgs e)
	{
		DataGridViewSelectedRowCollection selectedRows = dtgvAcc.SelectedRows;
		for (int i = 0; i < selectedRows.Count; i++)
		{
			method_2(selectedRows[i].Index, "cChose", true);
		}
		method_5();
	}

	private void trueToolStripMenuItem_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			method_2(i, "cChose", method_3(i, "cKiemDuyet").ToLower() == "true");
		}
		method_5();
	}

	private void falseToolStripMenuItem_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			method_2(i, "cChose", method_3(i, "cKiemDuyet").ToLower() == "false");
		}
		method_5();
	}

	private void E130B736_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			if (EA1FA594.Text == "0")
			{
				MsBoxHelper.Show(Language.GetValue("Vui lòng chọn những dòng muốn copy!"), 3);
				return;
			}
			for (int i = 0; i < dtgvAcc.RowCount; i++)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
				{
					text = text + method_3(i, "cId") + "\r\n";
				}
			}
			Commom.SetTextToClipboard(text.TrimEnd('\r', '\n'));
		}
		catch
		{
		}
	}

	private void B3950E36(object sender, EventArgs e)
	{
		dtgvAcc.Rows.Clear();
		if (D6015904.SelectedIndex == 0)
		{
			for (int i = 0; i < list_1.Count; i++)
			{
				string text = list_1[i];
				dtgvAcc.Rows.Add(false, dtgvAcc.RowCount + 1, text.Split('|')[0], text.Split('|')[1], text.Split('|')[2], text.Split('|')[3].ToUpper());
			}
		}
		else if (D6015904.SelectedIndex == 1)
		{
			for (int j = 0; j < list_1.Count; j++)
			{
				string text2 = list_1[j];
				if (text2.Split('|')[3].ToLower() == "true")
				{
					dtgvAcc.Rows.Add(false, dtgvAcc.RowCount + 1, text2.Split('|')[0], text2.Split('|')[1], text2.Split('|')[2], text2.Split('|')[3].ToUpper());
				}
			}
		}
		else if (D6015904.SelectedIndex == 2)
		{
			for (int k = 0; k < list_1.Count; k++)
			{
				string text3 = list_1[k];
				if (text3.Split('|')[3].ToLower() == "false")
				{
					dtgvAcc.Rows.Add(false, dtgvAcc.RowCount + 1, text3.Split('|')[0], text3.Split('|')[1], text3.Split('|')[2], text3.Split('|')[3].ToUpper());
				}
			}
		}
		method_5(0);
		method_4();
	}

	private void dtgvAcc_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 0)
		{
			try
			{
				dtgvAcc.CurrentRow.Cells["cChose"].Value = !Convert.ToBoolean(dtgvAcc.CurrentRow.Cells["cChose"].Value);
				method_5();
			}
			catch
			{
			}
		}
	}

	private void dtgvAcc_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			dtgvAcc.CurrentRow.Cells["cChose"].Value = !Convert.ToBoolean(dtgvAcc.CurrentRow.Cells["cChose"].Value);
			method_5();
		}
		catch
		{
		}
	}

	private void dtgvAcc_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dtgvAcc_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyValue == 32)
		{
			for (int i = 0; i < dtgvAcc.SelectedRows.Count; i++)
			{
				int index = dtgvAcc.SelectedRows[i].Index;
				method_2(index, "cChose", !Convert.ToBoolean(method_3(index, "cChose")));
			}
			method_5();
		}
	}

	private void dtgvAcc_SelectionChanged(object sender, EventArgs e)
	{
		lblCountHighline.Text = dtgvAcc.SelectedRows.Count.ToString();
	}

	private void BB248212(object sender, DataGridViewSortCompareEventArgs e)
	{
		List<string> list = new List<string> { "cStt", "cThanhVien" };
		if (list.Contains(e.Column.Name))
		{
			string text = "";
			text = ((e.CellValue1.ToString().Trim() == "") ? "-2" : ((!Commom.smethod_45(e.CellValue1.ToString())) ? "-1" : e.CellValue1.ToString()));
			string text2 = "";
			text2 = ((e.CellValue2.ToString().Trim() == "") ? "-2" : ((!Commom.smethod_45(e.CellValue2.ToString())) ? "-1" : e.CellValue2.ToString()));
			e.SortResult = int.Parse(text).CompareTo(int.Parse(text2));
			e.Handled = true;
		}
		else
		{
			e.SortResult = ((e.CellValue1.ToString() == "") ? "" : e.CellValue1.ToString()).CompareTo((e.CellValue2.ToString() == "") ? "" : e.CellValue2.ToString());
			e.Handled = true;
		}
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
	{
		try
		{
			List<string> list = new List<string>();
			DataObject dataObject = (DataObject)Clipboard.GetDataObject();
			string[] array = dataObject.GetData(DataFormats.Text).ToString().Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.Split('|').Length > 1 && !E0235E9D.Contains(text.Split('|')[0]))
				{
					E0235E9D.Add(text.Split('|')[0]);
					list_1.Add(text.Split('|')[0] + "|||" + text.Split('|')[1]);
					list.Add(text.Split('|')[0] + "|||" + text.Split('|')[1]);
					dtgvAcc.Rows.Add(false, dtgvAcc.RowCount + 1, text.Split('|')[0], "", "", text.Split('|')[1].ToUpper());
				}
			}
			File.AppendAllLines("backupgroup\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt", list);
			method_4();
		}
		catch
		{
		}
	}

	protected override void Dispose(bool BF2E173E)
	{
		if (BF2E173E && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(BF2E173E);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fQuanLyNhom));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		D3AEE499 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		ctmsAcc = new System.Windows.Forms.ContextMenuStrip(icontainer_0);
		A8AFB93D = new System.Windows.Forms.ToolStripMenuItem();
		FC0CE0B5 = new System.Windows.Forms.ToolStripMenuItem();
		liveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		tinhTrangToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		trueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		falseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		B20E301C = new System.Windows.Forms.ToolStripMenuItem();
		E130B736 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		C19F2A8D = new System.Windows.Forms.StatusStrip();
		toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
		lblCountHighline = new System.Windows.Forms.ToolStripStatusLabel();
		toolStripStatusLabel5 = new System.Windows.Forms.ToolStripStatusLabel();
		EA1FA594 = new System.Windows.Forms.ToolStripStatusLabel();
		DD31E926 = new System.Windows.Forms.ToolStripStatusLabel();
		FF3D242F = new System.Windows.Forms.ToolStripStatusLabel();
		BA9714A0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cThanhVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
		E19F75A8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
		DC88141E = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		dtgvAcc = new System.Windows.Forms.DataGridView();
		label1 = new System.Windows.Forms.Label();
		D6015904 = new System.Windows.Forms.ComboBox();
		bunifuCards1.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		ctmsAcc.SuspendLayout();
		C19F2A8D.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dtgvAcc).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(906, 38);
		bunifuCards1.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(D3AEE499);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(906, 32);
		pnlHeader.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = Class155.DD225F0D;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(874, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
		D3AEE499.BackColor = System.Drawing.Color.Transparent;
		D3AEE499.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D3AEE499.Dock = System.Windows.Forms.DockStyle.Fill;
		D3AEE499.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D3AEE499.ForeColor = System.Drawing.Color.Black;
		D3AEE499.Location = new System.Drawing.Point(0, 0);
		D3AEE499.Name = "bunifuCustomLabel1";
		D3AEE499.Size = new System.Drawing.Size(906, 32);
		D3AEE499.TabIndex = 1;
		D3AEE499.Text = "Quản lý nhóm";
		D3AEE499.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = D3AEE499;
		bunifuDragControl_0.Vertical = true;
		ctmsAcc.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { A8AFB93D, B20E301C, E130B736, toolStripMenuItem_0, toolStripMenuItem_1 });
		ctmsAcc.Name = "ctmsAcc";
		ctmsAcc.Size = new System.Drawing.Size(180, 114);
		A8AFB93D.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { FC0CE0B5, liveToolStripMenuItem, tinhTrangToolStripMenuItem });
		A8AFB93D.Image = (System.Drawing.Image)resources.GetObject("chọnLiveToolStripMenuItem.Image");
		A8AFB93D.Name = "chọnLiveToolStripMenuItem";
		A8AFB93D.Size = new System.Drawing.Size(179, 22);
		A8AFB93D.Text = "Chọn";
		FC0CE0B5.Image = (System.Drawing.Image)resources.GetObject("tấtCảToolStripMenuItem.Image");
		FC0CE0B5.Name = "tấtCảToolStripMenuItem";
		FC0CE0B5.Size = new System.Drawing.Size(134, 22);
		FC0CE0B5.Text = "Tất cả";
		FC0CE0B5.Click += new System.EventHandler(FC0CE0B5_Click);
		liveToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("liveToolStripMenuItem.Image");
		liveToolStripMenuItem.Name = "liveToolStripMenuItem";
		liveToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
		liveToolStripMenuItem.Text = "Bôi đen";
		liveToolStripMenuItem.Click += new System.EventHandler(D487F0A4);
		tinhTrangToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { trueToolStripMenuItem, falseToolStripMenuItem });
		tinhTrangToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("tinhTrangToolStripMenuItem.Image");
		tinhTrangToolStripMenuItem.Name = "tinhTrangToolStripMenuItem";
		tinhTrangToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
		tinhTrangToolStripMenuItem.Text = "Kiểm duyệt";
		trueToolStripMenuItem.Name = "trueToolStripMenuItem";
		trueToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
		trueToolStripMenuItem.Text = "True";
		trueToolStripMenuItem.Click += new System.EventHandler(trueToolStripMenuItem_Click);
		falseToolStripMenuItem.Name = "falseToolStripMenuItem";
		falseToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
		falseToolStripMenuItem.Text = "False";
		falseToolStripMenuItem.Click += new System.EventHandler(falseToolStripMenuItem_Click);
		B20E301C.Image = (System.Drawing.Image)resources.GetObject("bỏChọnTấtCảToolStripMenuItem.Image");
		B20E301C.Name = "bỏChọnTấtCảToolStripMenuItem";
		B20E301C.Size = new System.Drawing.Size(179, 22);
		B20E301C.Text = "Bỏ chọn tất cả";
		B20E301C.Click += new System.EventHandler(D78DF815);
		E130B736.Image = Class155.AE116F9B;
		E130B736.Name = "copyIDNhómToolStripMenuItem";
		E130B736.Size = new System.Drawing.Size(179, 22);
		E130B736.Text = "Copy ID nhóm";
		E130B736.Click += new System.EventHandler(E130B736_Click);
		toolStripMenuItem_0.Image = Class155.Bitmap_81;
		toolStripMenuItem_0.Name = "pasteIDKiểmDuyệtToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(179, 22);
		toolStripMenuItem_0.Text = "Paste ID|Kiểm duyệt";
		toolStripMenuItem_0.Click += new System.EventHandler(toolStripMenuItem_0_Click);
		toolStripMenuItem_1.Image = (System.Drawing.Image)resources.GetObject("tảiLạiDanhSáchToolStripMenuItem.Image");
		toolStripMenuItem_1.Name = "tảiLạiDanhSáchToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(179, 22);
		toolStripMenuItem_1.Text = "Tải lại danh sách";
		toolStripMenuItem_1.Click += new System.EventHandler(toolStripMenuItem_1_Click);
		C19F2A8D.BackColor = System.Drawing.SystemColors.Control;
		C19F2A8D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C19F2A8D.Items.AddRange(new System.Windows.Forms.ToolStripItem[6] { toolStripStatusLabel4, lblCountHighline, toolStripStatusLabel5, EA1FA594, DD31E926, FF3D242F });
		C19F2A8D.Location = new System.Drawing.Point(0, 558);
		C19F2A8D.Name = "statusStrip1";
		C19F2A8D.Size = new System.Drawing.Size(906, 22);
		C19F2A8D.SizingGrip = false;
		C19F2A8D.TabIndex = 10;
		C19F2A8D.Text = "statusStrip1";
		toolStripStatusLabel4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		toolStripStatusLabel4.Name = "toolStripStatusLabel4";
		toolStripStatusLabel4.Size = new System.Drawing.Size(59, 17);
		toolStripStatusLabel4.Text = "Bôi đen:";
		lblCountHighline.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblCountHighline.ForeColor = System.Drawing.Color.Blue;
		lblCountHighline.Name = "lblCountHighline";
		lblCountHighline.Size = new System.Drawing.Size(15, 17);
		lblCountHighline.Text = "0";
		toolStripStatusLabel5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		toolStripStatusLabel5.Name = "toolStripStatusLabel5";
		toolStripStatusLabel5.Size = new System.Drawing.Size(65, 17);
		toolStripStatusLabel5.Text = "Đã chọn:";
		EA1FA594.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EA1FA594.ForeColor = System.Drawing.Color.FromArgb(0, 64, 0);
		EA1FA594.Name = "lblCountSelect";
		EA1FA594.Size = new System.Drawing.Size(15, 17);
		EA1FA594.Text = "0";
		DD31E926.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DD31E926.Name = "toolStripStatusLabel2";
		DD31E926.Size = new System.Drawing.Size(52, 17);
		DD31E926.Text = "Tất cả:";
		FF3D242F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FF3D242F.ForeColor = System.Drawing.Color.Maroon;
		FF3D242F.Name = "lblCountTotal";
		FF3D242F.Size = new System.Drawing.Size(15, 17);
		FF3D242F.Text = "0";
		BA9714A0.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		BA9714A0.HeaderText = "Kiểm duyệt";
		BA9714A0.MinimumWidth = 200;
		BA9714A0.Name = "cKiemDuyet";
		cThanhVien.HeaderText = "Thành viên";
		cThanhVien.Name = "cThanhVien";
		cThanhVien.Width = 120;
		cTen.HeaderText = "Tên nhóm";
		cTen.Name = "cTen";
		cTen.Width = 200;
		E19F75A8.HeaderText = "ID Nhóm";
		E19F75A8.Name = "cId";
		E19F75A8.Width = 120;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		cStt.DefaultCellStyle = dataGridViewCellStyle;
		cStt.HeaderText = "STT";
		cStt.Name = "cStt";
		cStt.Width = 50;
		DC88141E.HeaderText = "Chọn";
		DC88141E.Name = "cChose";
		DC88141E.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		DC88141E.Width = 40;
		dtgvAcc.AllowUserToAddRows = false;
		dtgvAcc.AllowUserToDeleteRows = false;
		dtgvAcc.AllowUserToResizeRows = false;
		dtgvAcc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		dtgvAcc.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dtgvAcc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		dtgvAcc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dtgvAcc.Columns.AddRange(DC88141E, cStt, E19F75A8, cTen, cThanhVien, BA9714A0);
		dtgvAcc.ContextMenuStrip = ctmsAcc;
		dtgvAcc.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		dtgvAcc.Location = new System.Drawing.Point(12, 72);
		dtgvAcc.Name = "dtgvAcc";
		dtgvAcc.RowHeadersVisible = false;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dtgvAcc.RowsDefaultCellStyle = dataGridViewCellStyle3;
		dtgvAcc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dtgvAcc.Size = new System.Drawing.Size(882, 483);
		dtgvAcc.TabIndex = 5;
		dtgvAcc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvAcc_CellClick);
		dtgvAcc.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvAcc_CellDoubleClick);
		dtgvAcc.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvAcc_CellValueChanged);
		dtgvAcc.SelectionChanged += new System.EventHandler(dtgvAcc_SelectionChanged);
		dtgvAcc.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(BB248212);
		dtgvAcc.KeyDown += new System.Windows.Forms.KeyEventHandler(dtgvAcc_KeyDown);
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(10, 44);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(55, 16);
		label1.TabIndex = 6;
		label1.Text = "Hiển thị:";
		D6015904.Cursor = System.Windows.Forms.Cursors.Hand;
		D6015904.DropDownWidth = 350;
		D6015904.FormattingEnabled = true;
		D6015904.ItemHeight = 16;
		D6015904.Items.AddRange(new object[3] { "Toàn bộ", "Nhóm không kiểm duyệt", "Nhóm kiểm duyệt" });
		D6015904.Location = new System.Drawing.Point(71, 41);
		D6015904.Name = "cbbKiemDuyet";
		D6015904.Size = new System.Drawing.Size(184, 24);
		D6015904.TabIndex = 7;
		D6015904.SelectedIndexChanged += new System.EventHandler(B3950E36);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(906, 580);
		base.Controls.Add(C19F2A8D);
		base.Controls.Add(D6015904);
		base.Controls.Add(label1);
		base.Controls.Add(dtgvAcc);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fQuanLyNhom";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fQuanLyNhom_Load);
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ctmsAcc.ResumeLayout(false);
		C19F2A8D.ResumeLayout(false);
		C19F2A8D.PerformLayout();
		((System.ComponentModel.ISupportInitialize)dtgvAcc).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
