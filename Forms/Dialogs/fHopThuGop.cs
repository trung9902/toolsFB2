using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

/// <summary>
/// Pancake-style unified inbox: conversations of all selected accounts in one list, click to read, reply with quick templates.
/// Data comes from the logged-in Messenger web UI (see InboxService). Built in code (no designer).
/// </summary>
public class fHopThuGop : Form
{
    private readonly List<string> accountRows;
    private readonly DataGridView grid = new DataGridView();
    private readonly RichTextBox thread = new RichTextBox();
    private readonly TextBox reply = new TextBox();
    private readonly ComboBox quick = new ComboBox();
    private readonly Button btnRefresh = new Button();
    private readonly Button btnSend = new Button();
    private readonly Button btnInsert = new Button();
    private readonly Button btnSaveTpl = new Button();
    private readonly Button btnDelTpl = new Button();
    private readonly Label status = new Label();
    private readonly List<InboxConversation> conversations = new List<InboxConversation>();
    private readonly Dictionary<string, string[]> accounts = new Dictionary<string, string[]>();
    private InboxConversation current;
    private volatile bool busy;
    private volatile bool closing;

    private static string TemplatePath
    {
        get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings", "quickReplies.txt"); }
    }

    public fHopThuGop(List<string> rows)
    {
        accountRows = rows ?? new List<string>();
        Text = "Hộp thư gộp (kiểu Pancake) - " + accountRows.Count + " tài khoản";
        StartPosition = FormStartPosition.CenterScreen;
        Width = Math.Min(1200, Screen.PrimaryScreen.WorkingArea.Width - 40);
        Height = Math.Min(760, Screen.PrimaryScreen.WorkingArea.Height - 40);
        BuildUi();
        foreach (string r in accountRows)
        {
            string[] a = r.Split('|');
            if (a.Length >= 5 && a[0] != "") accounts[a[0]] = a;
        }
        LoadTemplates();
        Shown += delegate { Refresh_Click(null, null); };
    }

    private void BuildUi()
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 38 };
        btnRefresh.Text = "Làm mới";
        btnRefresh.SetBounds(6, 6, 90, 26);
        btnRefresh.Click += Refresh_Click;
        status.AutoSize = false;
        status.SetBounds(104, 6, 900, 26);
        status.TextAlign = ContentAlignment.MiddleLeft;
        top.Controls.Add(btnRefresh);
        top.Controls.Add(status);

        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 430 };

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Columns.Add("acc", "Tài khoản");
        grid.Columns.Add("name", "Khách");
        grid.Columns.Add("snip", "Tin cuối");
        grid.Columns.Add("unread", "Mới");
        grid.Columns[0].FillWeight = 22;
        grid.Columns[1].FillWeight = 26;
        grid.Columns[2].FillWeight = 44;
        grid.Columns[3].FillWeight = 8;
        grid.SelectionChanged += Grid_SelectionChanged;
        split.Panel1.Controls.Add(grid);

        thread.Dock = DockStyle.Fill;
        thread.ReadOnly = true;
        thread.BackColor = Color.White;
        thread.Font = new Font("Segoe UI", 10f);

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 150 };
        reply.Multiline = true;
        reply.ScrollBars = ScrollBars.Vertical;
        reply.SetBounds(6, 6, 520, 90);
        reply.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        quick.DropDownStyle = ComboBoxStyle.DropDownList;
        quick.SetBounds(6, 104, 360, 24);
        quick.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnInsert.Text = "Chèn mẫu";
        btnInsert.SetBounds(372, 102, 80, 26);
        btnInsert.Click += delegate { if (quick.SelectedItem != null) reply.Text = reply.Text + (reply.Text == "" ? "" : "\r\n") + quick.SelectedItem; };
        btnSaveTpl.Text = "Lưu làm mẫu";
        btnSaveTpl.SetBounds(458, 102, 96, 26);
        btnSaveTpl.Click += SaveTpl_Click;
        btnDelTpl.Text = "Xóa mẫu";
        btnDelTpl.SetBounds(560, 102, 80, 26);
        btnDelTpl.Click += DelTpl_Click;
        btnSend.Text = "Gửi";
        btnSend.SetBounds(534, 6, 106, 90);
        btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSend.Click += Send_Click;
        bottom.Controls.AddRange(new Control[] { reply, quick, btnInsert, btnSaveTpl, btnDelTpl, btnSend });

        split.Panel2.Controls.Add(thread);
        split.Panel2.Controls.Add(bottom);

        Controls.Add(split);
        Controls.Add(top);
    }

    private void SetStatus(string s)
    {
        if (closing || IsDisposed) return;
        try { BeginInvoke((MethodInvoker)delegate { status.Text = s; }); } catch { }
    }

    private void LoadTemplates()
    {
        quick.Items.Clear();
        try
        {
            if (File.Exists(TemplatePath))
            {
                foreach (string line in File.ReadAllLines(TemplatePath))
                {
                    if (line.Trim() != "") quick.Items.Add(line.Replace("\\n", "\r\n"));
                }
            }
        }
        catch (Exception ex) { Commom.Log("fHopThuGop.LoadTemplates: " + ex.Message); }
        if (quick.Items.Count == 0)
        {
            quick.Items.Add("Chào bạn, mình đã nhận được tin nhắn, mình sẽ phản hồi sớm nhất.");
            quick.Items.Add("Bạn cho mình xin số điện thoại để tư vấn nhanh hơn nhé.");
            quick.Items.Add("Cảm ơn bạn đã quan tâm!");
        }
        quick.SelectedIndex = 0;
    }

    private void SaveTemplates()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(TemplatePath));
            File.WriteAllLines(TemplatePath, quick.Items.Cast<object>().Select(o => o.ToString().Replace("\r\n", "\\n").Replace("\n", "\\n")));
        }
        catch (Exception ex) { Commom.Log("fHopThuGop.SaveTemplates: " + ex.Message); }
    }

    private void SaveTpl_Click(object sender, EventArgs e)
    {
        string t = reply.Text.Trim();
        if (t == "") { MessageBox.Show("Hãy soạn nội dung vào ô trả lời trước."); return; }
        quick.Items.Add(t);
        SaveTemplates();
        quick.SelectedIndex = quick.Items.Count - 1;
    }

    private void DelTpl_Click(object sender, EventArgs e)
    {
        if (quick.SelectedIndex < 0) return;
        quick.Items.RemoveAt(quick.SelectedIndex);
        SaveTemplates();
        if (quick.Items.Count > 0) quick.SelectedIndex = 0;
    }

    private void Refresh_Click(object sender, EventArgs e)
    {
        if (busy) { SetStatus("Đang bận, vui lòng đợi..."); return; }
        busy = true;
        btnRefresh.Enabled = false;
        var rows = new List<string[]>(accounts.Values);
        new Thread(delegate ()
        {
            var all = new List<InboxConversation>();
            int idx = 0;
            foreach (string[] a in rows)
            {
                if (closing) break;
                idx++;
                SetStatus("Đang tải " + idx + "/" + rows.Count + ": " + a[0] + " ...");
                string err;
                InboxSession s = InboxService.Open(a[0], a[1], a[2], a[3], a[4], out err);
                if (s == null) { SetStatus("Tài khoản " + a[0] + ": " + err); Thread.Sleep(1500); continue; }
                try { all.AddRange(InboxService.ListConversations(s)); }
                catch (Exception ex) { Commom.Log("fHopThuGop.Refresh " + a[0] + ": " + ex.Message); }
            }
            if (closing || IsDisposed) return;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    conversations.Clear();
                    conversations.AddRange(all.OrderByDescending(c => c.Unread));
                    grid.Rows.Clear();
                    foreach (var c in conversations)
                    {
                        int i = grid.Rows.Add(c.AccountUid, c.Name, c.Snippet, c.Unread ? "●" : "");
                        if (c.Unread) grid.Rows[i].DefaultCellStyle.Font = new Font(grid.Font, FontStyle.Bold);
                    }
                    status.Text = "Có " + conversations.Count + " hội thoại từ " + rows.Count + " tài khoản";
                    btnRefresh.Enabled = true;
                    busy = false;
                });
            }
            catch { busy = false; }
        }) { IsBackground = true }.Start();
    }

    private void Grid_SelectionChanged(object sender, EventArgs e)
    {
        if (grid.SelectedRows.Count == 0) return;
        int i = grid.SelectedRows[0].Index;
        if (i < 0 || i >= conversations.Count) return;
        var conv = conversations[i];
        if (conv == current && thread.TextLength > 0) return;
        current = conv;
        LoadThread(conv);
    }

    private void LoadThread(InboxConversation conv)
    {
        thread.Text = "Đang tải...";
        new Thread(delegate ()
        {
            string err;
            string[] a;
            if (!accounts.TryGetValue(conv.AccountUid, out a)) return;
            InboxSession s = InboxService.Open(a[0], a[1], a[2], a[3], a[4], out err);
            if (s == null) { ShowThread(conv, null, err); return; }
            List<InboxMessage> msgs = null;
            try { msgs = InboxService.ReadThread(s, conv.ConvId); }
            catch (Exception ex) { ShowThread(conv, null, ex.Message); return; }
            ShowThread(conv, msgs, "");
        }) { IsBackground = true }.Start();
    }

    private void ShowThread(InboxConversation conv, List<InboxMessage> msgs, string err)
    {
        if (closing || IsDisposed) return;
        try
        {
            BeginInvoke((MethodInvoker)delegate
            {
                if (conv != current) return;
                thread.Clear();
                if (msgs == null) { thread.Text = "Không tải được: " + err; return; }
                if (msgs.Count == 0) { thread.Text = "(Chưa đọc được tin nhắn nào trong cuộc trò chuyện này)"; return; }
                foreach (var m in msgs)
                {
                    thread.SelectionColor = m.Mine ? Color.DarkGreen : Color.DarkBlue;
                    thread.SelectionFont = new Font(thread.Font, FontStyle.Bold);
                    thread.AppendText(m.Sender + "  " + m.Time + "\r\n");
                    thread.SelectionColor = Color.Black;
                    thread.SelectionFont = thread.Font;
                    thread.AppendText(m.Text + "\r\n\r\n");
                }
                thread.SelectionStart = thread.TextLength;
                thread.ScrollToCaret();
            });
        }
        catch { }
    }

    private void Send_Click(object sender, EventArgs e)
    {
        if (current == null) { MessageBox.Show("Chọn một hội thoại bên trái trước."); return; }
        string text = reply.Text.Trim();
        if (text == "") return;
        if (busy) { SetStatus("Đang bận, vui lòng đợi..."); return; }
        var conv = current;
        busy = true;
        btnSend.Enabled = false;
        SetStatus("Đang gửi...");
        new Thread(delegate ()
        {
            string result = "Không tìm thấy tài khoản";
            string[] a;
            if (accounts.TryGetValue(conv.AccountUid, out a))
            {
                string err;
                InboxSession s = InboxService.Open(a[0], a[1], a[2], a[3], a[4], out err);
                result = s == null ? err : InboxService.Send(s, conv.ConvId, text);
            }
            if (closing || IsDisposed) return;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    busy = false;
                    btnSend.Enabled = true;
                    if (result == "")
                    {
                        reply.Clear();
                        status.Text = "Đã gửi cho " + conv.Name;
                        LoadThread(conv);
                    }
                    else
                    {
                        status.Text = "Gửi thất bại: " + result;
                        MessageBox.Show("Gửi thất bại: " + result);
                    }
                });
            }
            catch { busy = false; }
        }) { IsBackground = true }.Start();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        closing = true;
        base.OnFormClosing(e);
        new Thread(InboxService.CloseAll) { IsBackground = true }.Start();
    }
}
