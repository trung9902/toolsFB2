using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fSoanThaoNoiDung : Form
{
	public string Content { get; set; } = "";
	public bool IsMultiPost { get; set; } = false;

	private BunifuCards bunifuCards1;
	private Panel pnlHeader;
	private BunifuCustomLabel lblTitle;
	private Button btnClose;
	private BunifuDragControl bunifuDragControl;

	private FlowLayoutPanel flpEmoji;
	private FlowLayoutPanel flpTags;
	private RadioButton rbDonDong;
	private RadioButton rbDaDong;
	private RichTextBox txtNoiDung;
	private Label lblStats;

	private Button btnXacNhan;
	private Button btnHuy;

	public fSoanThaoNoiDung(string initialText = "", int typeNganCach = 0)
	{
		InitializeComponent();
		txtNoiDung.Text = initialText ?? "";
		if (typeNganCach == 1 || (initialText != null && initialText.Contains("\n|\n")))
		{
			rbDaDong.Checked = true;
		}
		else
		{
			rbDonDong.Checked = true;
		}
		UpdateStats();
	}

	private void InitializeComponent()
	{
		Font fontTahoma = new Font("Tahoma", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		Font fontBold = new Font("Tahoma", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);

		bunifuCards1 = new BunifuCards();
		pnlHeader = new Panel();
		lblTitle = new BunifuCustomLabel();
		btnClose = new Button();
		bunifuDragControl = new BunifuDragControl();

		flpEmoji = new FlowLayoutPanel();
		flpTags = new FlowLayoutPanel();
		rbDonDong = new RadioButton();
		rbDaDong = new RadioButton();
		txtNoiDung = new RichTextBox();
		lblStats = new Label();
		btnXacNhan = new Button();
		btnHuy = new Button();

		SuspendLayout();

		// Form setup
		AutoScaleDimensions = new SizeF(7f, 16f);
		AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		ClientSize = new Size(760, 560);
		Font = fontTahoma;
		FormBorderStyle = FormBorderStyle.None;
		StartPosition = FormStartPosition.CenterParent;
		Name = "fSoanThaoNoiDung";
		Text = "Soạn thảo nội dung chi tiết";

		// Header
		bunifuCards1.BackColor = Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = Color.SaddleBrown;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.Dock = DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new Size(760, 38);
		bunifuCards1.TabIndex = 0;

		pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		pnlHeader.BackColor = Color.White;
		pnlHeader.Controls.Add(lblTitle);
		pnlHeader.Controls.Add(btnClose);
		pnlHeader.Cursor = Cursors.SizeAll;
		pnlHeader.Location = new Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new Size(760, 32);
		pnlHeader.TabIndex = 9;

		lblTitle.AutoSize = true;
		lblTitle.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
		lblTitle.ForeColor = Color.Black;
		lblTitle.Location = new Point(12, 7);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new Size(420, 17);
		lblTitle.Text = "✏️ SOẠN THẢO NỘI DUNG BÀI VIẾT (MỞ RỘNG CHI TIẾT)";

		btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnClose.Cursor = Cursors.Hand;
		btnClose.FlatAppearance.BorderSize = 0;
		btnClose.FlatStyle = FlatStyle.Flat;
		btnClose.Font = fontBold;
		btnClose.ForeColor = Color.Gray;
		btnClose.Location = new Point(725, 1);
		btnClose.Name = "btnClose";
		btnClose.Size = new Size(30, 30);
		btnClose.Text = "✕";
		btnClose.Click += (s, e) => Close();

		bunifuDragControl.Fixed = true;
		bunifuDragControl.Horizontal = true;
		bunifuDragControl.TargetControl = pnlHeader;
		bunifuDragControl.Vertical = true;

		// Emoji Bar
		flpEmoji.Location = new Point(12, 45);
		flpEmoji.Size = new Size(736, 32);
		flpEmoji.WrapContents = false;
		flpEmoji.AutoScroll = true;

		string[] emojis = new string[] {
			"🚨", "💡", "❌", "✅", "🎯", "📩", "📞", "🔥", "⭐", "👉", "🌐", "🎉", "📌", "💼", "🚀", "💥", "🎁", "💰"
		};
		foreach (string emoji in emojis)
		{
			Button btnE = new Button
			{
				Text = emoji,
				Size = new Size(28, 28),
				Margin = new Padding(1),
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0)
			};
			btnE.FlatAppearance.BorderColor = Color.LightGray;
			string eText = emoji;
			btnE.Click += (s, e) => InsertTextAtCursor(eText + " ");
			flpEmoji.Controls.Add(btnE);
		}

		// Tags Bar
		flpTags.Location = new Point(12, 80);
		flpTags.Size = new Size(736, 32);
		flpTags.WrapContents = false;

		Button btnSpin = new Button { Text = "{Spin} {A|B|C}", Size = new Size(110, 28), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Font = fontBold };
		btnSpin.FlatAppearance.BorderColor = Color.Silver;
		btnSpin.Click += (s, e) => InsertTextAtCursor("{Nội dung 1|Nội dung 2|Nội dung 3}");

		Button btnTagTime = new Button { Text = "{time}", Size = new Size(65, 28), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
		btnTagTime.FlatAppearance.BorderColor = Color.Silver;
		btnTagTime.Click += (s, e) => InsertTextAtCursor("{time}");

		Button btnTagRandom = new Button { Text = "{random}", Size = new Size(78, 28), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
		btnTagRandom.FlatAppearance.BorderColor = Color.Silver;
		btnTagRandom.Click += (s, e) => InsertTextAtCursor("{random}");

		Button btnDongTrong = new Button { Text = "+ Đoạn mới (Dòng trống)", Size = new Size(165, 28), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
		btnDongTrong.FlatAppearance.BorderColor = Color.Silver;
		btnDongTrong.Click += (s, e) => InsertTextAtCursor("\r\n\r\n");

		Button btnNgatBai = new Button { Text = "+ Ngắt bài mới (\\n|\\n)", Size = new Size(150, 28), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Font = fontBold };
		btnNgatBai.FlatAppearance.BorderColor = Color.Silver;
		btnNgatBai.Click += (s, e) => { InsertTextAtCursor("\r\n|\r\n"); rbDaDong.Checked = true; };

		flpTags.Controls.Add(btnSpin);
		flpTags.Controls.Add(btnTagTime);
		flpTags.Controls.Add(btnTagRandom);
		flpTags.Controls.Add(btnDongTrong);
		flpTags.Controls.Add(btnNgatBai);

		// Format Options
		Panel plFormat = new Panel { Location = new Point(12, 116), Size = new Size(736, 26) };
		Label lblTuyChon = new Label { Text = "Tùy chọn định dạng:", Location = new Point(0, 4), AutoSize = true, Font = fontBold };
		rbDonDong.Text = "Nội dung chỉ có 1 dòng";
		rbDonDong.Location = new Point(140, 2);
		rbDonDong.AutoSize = true;
		rbDonDong.Cursor = Cursors.Hand;

		rbDaDong.Text = "Nội dung có nhiều dòng (mỗi bài nhiều đoạn, các bài cách nhau bằng \\n|\\n)";
		rbDaDong.Location = new Point(310, 2);
		rbDaDong.AutoSize = true;
		rbDaDong.Cursor = Cursors.Hand;
		rbDaDong.Checked = true;

		plFormat.Controls.Add(lblTuyChon);
		plFormat.Controls.Add(rbDonDong);
		plFormat.Controls.Add(rbDaDong);

		// RichTextBox
		txtNoiDung.Location = new Point(12, 146);
		txtNoiDung.Size = new Size(736, 360);
		txtNoiDung.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 0);
		txtNoiDung.WordWrap = true;
		txtNoiDung.ScrollBars = RichTextBoxScrollBars.Both;
		txtNoiDung.TextChanged += (s, e) => UpdateStats();

		// Bottom controls
		lblStats.Location = new Point(12, 518);
		lblStats.Size = new Size(380, 26);
		lblStats.Font = fontBold;
		lblStats.ForeColor = Color.DarkSlateGray;
		lblStats.Text = "📊 Dòng: 0 | Ký tự: 0 | Từ: 0";

		btnXacNhan.Location = new Point(460, 514);
		btnXacNhan.Size = new Size(180, 34);
		btnXacNhan.Text = "✅ Xác nhận & Cập nhật";
		btnXacNhan.Font = fontBold;
		btnXacNhan.BackColor = Color.FromArgb(53, 120, 229);
		btnXacNhan.ForeColor = Color.White;
		btnXacNhan.FlatStyle = FlatStyle.Flat;
		btnXacNhan.FlatAppearance.BorderSize = 0;
		btnXacNhan.Cursor = Cursors.Hand;
		btnXacNhan.Click += BtnXacNhan_Click;

		btnHuy.Location = new Point(650, 514);
		btnHuy.Size = new Size(98, 34);
		btnHuy.Text = "Hủy";
		btnHuy.Font = fontBold;
		btnHuy.BackColor = Color.FromArgb(120, 120, 120);
		btnHuy.ForeColor = Color.White;
		btnHuy.FlatStyle = FlatStyle.Flat;
		btnHuy.FlatAppearance.BorderSize = 0;
		btnHuy.Cursor = Cursors.Hand;
		btnHuy.Click += (s, e) => Close();

		Controls.Add(bunifuCards1);
		Controls.Add(flpEmoji);
		Controls.Add(flpTags);
		Controls.Add(plFormat);
		Controls.Add(txtNoiDung);
		Controls.Add(lblStats);
		Controls.Add(btnXacNhan);
		Controls.Add(btnHuy);

		ResumeLayout(false);
	}

	private void InsertTextAtCursor(string text)
	{
		int selStart = txtNoiDung.SelectionStart;
		txtNoiDung.SelectedText = text;
		txtNoiDung.SelectionStart = selStart + text.Length;
		txtNoiDung.Focus();
	}

	private void UpdateStats()
	{
		string text = txtNoiDung.Text;
		int lines = string.IsNullOrEmpty(text) ? 0 : text.Split('\n').Length;
		int chars = text.Length;
		int words = string.IsNullOrWhiteSpace(text) ? 0 : Regex.Matches(text, @"\b\w+\b").Count;

		int postCount = 1;
		if (rbDaDong.Checked)
		{
			postCount = text.Split(new string[] { "\n|\n" }, StringSplitOptions.RemoveEmptyEntries).Length;
			if (postCount == 0 && text.Length > 0) postCount = 1;
		}

		lblStats.Text = string.Format("📊 Dòng: {0} | Ký tự: {1} | Từ: {2} | Số bài viết: {3}", lines, chars, words, postCount);
	}

	private void BtnXacNhan_Click(object sender, EventArgs e)
	{
		Content = txtNoiDung.Text.Trim();
		IsMultiPost = rbDaDong.Checked || Content.Contains("\n|\n");
		DialogResult = DialogResult.OK;
		Close();
	}
}
