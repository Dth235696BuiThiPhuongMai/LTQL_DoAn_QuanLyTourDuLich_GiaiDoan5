namespace QuanLyTourDuLich.Forms
{
    partial class frmTrangChu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTrangChu));
            menuQuanLy = new MenuStrip();
            trangChuToolStripMenuItem = new ToolStripMenuItem();
            tuyếnDuLịchToolStripMenuItem = new ToolStripMenuItem();
            chuyếnĐiToolStripMenuItem = new ToolStripMenuItem();
            kháchHàngToolStripMenuItem = new ToolStripMenuItem();
            đặtVéToolStripMenuItem = new ToolStripMenuItem();
            nhânViênToolStripMenuItem = new ToolStripMenuItem();
            thốngKêDoanhThuToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripDropDownButton1 = new ToolStripDropDownButton();
            Login = new ToolStripMenuItem();
            Logout = new ToolStripMenuItem();
            infor = new ToolStripMenuItem();
            menuQuanLy.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuQuanLy
            // 
            menuQuanLy.Anchor = AnchorStyles.Left;
            menuQuanLy.BackColor = Color.Transparent;
            menuQuanLy.Dock = DockStyle.None;
            menuQuanLy.ImageScalingSize = new Size(24, 24);
            menuQuanLy.Items.AddRange(new ToolStripItem[] { trangChuToolStripMenuItem });
            menuQuanLy.Location = new Point(16, 20);
            menuQuanLy.Name = "menuQuanLy";
            menuQuanLy.RenderMode = ToolStripRenderMode.Professional;
            menuQuanLy.Size = new Size(97, 33);
            menuQuanLy.TabIndex = 0;
            menuQuanLy.Text = "menuTrangChu";
            // 
            // trangChuToolStripMenuItem
            // 
            trangChuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tuyếnDuLịchToolStripMenuItem, chuyếnĐiToolStripMenuItem, kháchHàngToolStripMenuItem, đặtVéToolStripMenuItem, nhânViênToolStripMenuItem, thốngKêDoanhThuToolStripMenuItem });
            trangChuToolStripMenuItem.Name = "trangChuToolStripMenuItem";
            trangChuToolStripMenuItem.Size = new Size(89, 29);
            trangChuToolStripMenuItem.Text = "Quản lý";
            // 
            // tuyếnDuLịchToolStripMenuItem
            // 
            tuyếnDuLịchToolStripMenuItem.Name = "tuyếnDuLịchToolStripMenuItem";
            tuyếnDuLịchToolStripMenuItem.Size = new Size(275, 34);
            tuyếnDuLịchToolStripMenuItem.Text = "Tuyến du lịch";
            // 
            // chuyếnĐiToolStripMenuItem
            // 
            chuyếnĐiToolStripMenuItem.Name = "chuyếnĐiToolStripMenuItem";
            chuyếnĐiToolStripMenuItem.Size = new Size(275, 34);
            chuyếnĐiToolStripMenuItem.Text = "Chuyến đi";
            // 
            // kháchHàngToolStripMenuItem
            // 
            kháchHàngToolStripMenuItem.Name = "kháchHàngToolStripMenuItem";
            kháchHàngToolStripMenuItem.Size = new Size(275, 34);
            kháchHàngToolStripMenuItem.Text = "Khách hàng";
            // 
            // đặtVéToolStripMenuItem
            // 
            đặtVéToolStripMenuItem.Name = "đặtVéToolStripMenuItem";
            đặtVéToolStripMenuItem.Size = new Size(275, 34);
            đặtVéToolStripMenuItem.Text = "Đặt vé";
            // 
            // nhânViênToolStripMenuItem
            // 
            nhânViênToolStripMenuItem.Name = "nhânViênToolStripMenuItem";
            nhânViênToolStripMenuItem.Size = new Size(275, 34);
            nhânViênToolStripMenuItem.Text = "Nhân viên";
            // 
            // thốngKêDoanhThuToolStripMenuItem
            // 
            thốngKêDoanhThuToolStripMenuItem.Name = "thốngKêDoanhThuToolStripMenuItem";
            thốngKêDoanhThuToolStripMenuItem.Size = new Size(275, 34);
            thốngKêDoanhThuToolStripMenuItem.Text = "Thống kê doanh thu";
            // 
            // toolStrip1
            // 
            toolStrip1.Anchor = AnchorStyles.Right;
            toolStrip1.Dock = DockStyle.None;
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripDropDownButton1 });
            toolStrip1.Location = new Point(831, 9);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(106, 33);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { Login, Logout, infor });
            toolStripDropDownButton1.Image = (Image)resources.GetObject("toolStripDropDownButton1.Image");
            toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new Size(42, 28);
            toolStripDropDownButton1.Text = "toolStripDropDownButton1";
            // 
            // Login
            // 
            Login.Name = "Login";
            Login.Size = new Size(270, 34);
            Login.Text = "Đăng nhập";
            // 
            // Logout
            // 
            Logout.Name = "Logout";
            Logout.Size = new Size(270, 34);
            Logout.Text = "Đăng xuất";
            // 
            // infor
            // 
            infor.Name = "infor";
            infor.Size = new Size(270, 34);
            infor.Text = "Thông tin cá nhân";
            // 
            // frmTrangChu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(toolStrip1);
            Controls.Add(menuQuanLy);
            Name = "frmTrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trang Chủ";
            menuQuanLy.ResumeLayout(false);
            menuQuanLy.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuQuanLy;
        private ToolStripMenuItem trangChuToolStripMenuItem;
        private ToolStripMenuItem tuyếnDuLịchToolStripMenuItem;
        private ToolStripMenuItem chuyếnĐiToolStripMenuItem;
        private ToolStripMenuItem kháchHàngToolStripMenuItem;
        private ToolStripMenuItem đặtVéToolStripMenuItem;
        private ToolStripMenuItem nhânViênToolStripMenuItem;
        private ToolStripMenuItem thốngKêDoanhThuToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripDropDownButton toolStripDropDownButton1;
        private ToolStripMenuItem Login;
        private ToolStripMenuItem Logout;
        private ToolStripMenuItem infor;
    }
}