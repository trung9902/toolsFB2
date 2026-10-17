using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ucContact : UserControl
{
    internal IContainer D3ACD5B1 = null;

    internal Label label12;

    internal Label label3;

    internal Panel DF0762A7;

    internal LinkLabel linkLabel1;

    internal LinkLabel linkLabel2;

    internal Label DEB5401A;

    internal Label label11;

    internal PictureBox pictureBox1;

    internal Label BA300099;

    internal Label ED92F381;

    internal Label D48B8297;

    internal Label label8;

    internal Label label2;
    internal PictureBox pictureBox2;
    internal PictureBox C0A2B2A1;

    public ucContact()
    {
        InitializeComponent();
        Language.CD21F0A9(this);
    }

    private void linkLabel2_Click(object sender, EventArgs e)
    {
        string d6BE2B8B = (sender as LinkLabel).Text;
        Commom.CE2E5B3B(d6BE2B8B);
    }

    private void F2B8A226(object sender, LinkLabelLinkClickedEventArgs e)
    {
    }

    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
    }

    protected override void Dispose(bool EBA15F1E)
    {
        if (EBA15F1E && D3ACD5B1 != null)
        {
            D3ACD5B1.Dispose();
        }
        base.Dispose(EBA15F1E);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucContact));
        this.label12 = new System.Windows.Forms.Label();
        this.label3 = new System.Windows.Forms.Label();
        this.DF0762A7 = new System.Windows.Forms.Panel();
        this.linkLabel1 = new System.Windows.Forms.LinkLabel();
        this.ED92F381 = new System.Windows.Forms.Label();
        this.pictureBox1 = new System.Windows.Forms.PictureBox();
        this.BA300099 = new System.Windows.Forms.Label();
        this.C0A2B2A1 = new System.Windows.Forms.PictureBox();
        this.pictureBox2 = new System.Windows.Forms.PictureBox();
        this.DF0762A7.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.C0A2B2A1)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
        this.SuspendLayout();
        // 
        // label12
        // 
        this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.label12.Font = new System.Drawing.Font("Segoe UI", 14.25F);
        this.label12.ForeColor = System.Drawing.Color.Red;
        this.label12.Location = new System.Drawing.Point(104, 331);
        this.label12.Name = "label12";
        this.label12.Size = new System.Drawing.Size(489, 100);
        this.label12.TabIndex = 28;
        this.label12.Text = "Chú ý: Nghiêm cấm sử dụng phần mềm vào các mục đích xấu, vi phạm pháp luật.";
        this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // label3
        // 
        this.label3.AutoSize = true;
        this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F);
        this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
        this.label3.Location = new System.Drawing.Point(201, 150);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(279, 46);
        this.label3.TabIndex = 27;
        this.label3.Text = "Thông tin liên hệ:";
        // 
        // DF0762A7
        // 
        this.DF0762A7.BackColor = System.Drawing.Color.WhiteSmoke;
        this.DF0762A7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.DF0762A7.Controls.Add(this.linkLabel1);
        this.DF0762A7.Controls.Add(this.ED92F381);
        this.DF0762A7.Location = new System.Drawing.Point(104, 217);
        this.DF0762A7.Name = "DF0762A7";
        this.DF0762A7.Size = new System.Drawing.Size(489, 80);
        this.DF0762A7.TabIndex = 25;
        // 
        // linkLabel1
        // 
        this.linkLabel1.AutoSize = true;
        this.linkLabel1.Font = new System.Drawing.Font("Segoe UI", 14.25F);
        this.linkLabel1.Location = new System.Drawing.Point(10, 10);
        this.linkLabel1.Name = "linkLabel1";
        this.linkLabel1.Size = new System.Drawing.Size(352, 46);
        this.linkLabel1.TabIndex = 9;
        this.linkLabel1.TabStop = true;
        this.linkLabel1.Text = "https://vuadichvu.com";
        this.linkLabel1.Click += new System.EventHandler(this.linkLabel2_Click);
        // 
        // ED92F381
        // 
        this.ED92F381.AutoSize = true;
        this.ED92F381.Font = new System.Drawing.Font("Segoe UI", 14.25F);
        this.ED92F381.ForeColor = System.Drawing.Color.Black;
        this.ED92F381.Location = new System.Drawing.Point(10, 40);
        this.ED92F381.Name = "ED92F381";
        this.ED92F381.Size = new System.Drawing.Size(325, 46);
        this.ED92F381.TabIndex = 2;
        this.ED92F381.Text = "Hotline: 0357630863";
        // 
        // pictureBox1
        // 
        this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
        this.pictureBox1.Location = new System.Drawing.Point(66, 3);
        this.pictureBox1.Name = "pictureBox1";
        this.pictureBox1.Size = new System.Drawing.Size(620, 130);
        this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
        this.pictureBox1.TabIndex = 30;
        this.pictureBox1.TabStop = false;
        this.pictureBox1.Visible = false;
        // 
        // BA300099
        // 
        this.BA300099.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.BA300099.Location = new System.Drawing.Point(33, 84);
        this.BA300099.Name = "BA300099";
        this.BA300099.Size = new System.Drawing.Size(653, 21);
        this.BA300099.TabIndex = 21;
        this.BA300099.Text = "PHẦN MỀM HỖ TRỢ KINH DOANH ONLINE";
        this.BA300099.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // C0A2B2A1
        // 
        this.C0A2B2A1.Image = ((System.Drawing.Image)(resources.GetObject("C0A2B2A1.Image")));
        this.C0A2B2A1.Location = new System.Drawing.Point(340, -3);
        this.C0A2B2A1.Name = "C0A2B2A1";
        this.C0A2B2A1.Size = new System.Drawing.Size(150, 150);
        this.C0A2B2A1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        this.C0A2B2A1.TabIndex = 31;
        this.C0A2B2A1.TabStop = false;
        this.C0A2B2A1.Visible = false;
        // 
        // pictureBox2
        // 
        this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
        this.pictureBox2.Location = new System.Drawing.Point(-17, 172);
        this.pictureBox2.Name = "pictureBox2";
        this.pictureBox2.Size = new System.Drawing.Size(229, 293);
        this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.pictureBox2.TabIndex = 29;
        this.pictureBox2.TabStop = false;
        this.pictureBox2.Visible = false;
        // 
        // ucContact
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.Controls.Add(this.label12);
        this.Controls.Add(this.label3);
        this.Controls.Add(this.DF0762A7);
        this.Controls.Add(this.pictureBox2);
        this.Controls.Add(this.pictureBox1);
        this.Controls.Add(this.BA300099);
        this.Controls.Add(this.C0A2B2A1);
        this.Font = new System.Drawing.Font("Tahoma", 9.75F);
        this.Margin = new System.Windows.Forms.Padding(4);
        this.Name = "ucContact";
        this.Size = new System.Drawing.Size(714, 470);
        this.DF0762A7.ResumeLayout(false);
        this.DF0762A7.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.C0A2B2A1)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

}
