#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class Host
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panel1 = new Panel();
            lblSidebarFooter = new Label();
            DangXuatBtn = new Guna.UI2.WinForms.Guna2Button();
            RankingBtn = new Guna.UI2.WinForms.Guna2Button();
            QuanLyPlayerBtn = new Guna.UI2.WinForms.Guna2Button();
            BtnDanhSach = new Guna.UI2.WinForms.Guna2Button();
            TaoPhongBtn = new Guna.UI2.WinForms.Guna2Button();
            pnlSidebarDivider = new Panel();
            lblSidebarRole = new Label();
            lblSidebarBrand = new Label();
            pnlColorBar = new TableLayoutPanel();
            barRed = new Panel();
            barBlue = new Panel();
            barYellow = new Panel();
            barGreen = new Panel();
            guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            panelContent = new Panel();
            layoutWelcome = new TableLayoutPanel();
            pnlWelcome = new Panel();
            btnQuickList = new Button();
            btnQuickCreate = new Button();
            lblWelcomeDesc = new Label();
            lblWelcomeTitle = new Label();
            pnlWelcomeAccent = new Panel();
            pnlTopBar = new Panel();
            lblHostName = new Label();
            lblHeaderTitle = new Label();
            pnlTopBarBorder = new Panel();
            panel1.SuspendLayout();
            pnlColorBar.SuspendLayout();
            guna2CustomGradientPanel1.SuspendLayout();
            panelContent.SuspendLayout();
            layoutWelcome.SuspendLayout();
            pnlWelcome.SuspendLayout();
            pnlTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(46, 23, 96);
            panel1.Controls.Add(lblSidebarFooter);
            panel1.Controls.Add(DangXuatBtn);
            panel1.Controls.Add(RankingBtn);
            panel1.Controls.Add(QuanLyPlayerBtn);
            panel1.Controls.Add(BtnDanhSach);
            panel1.Controls.Add(TaoPhongBtn);
            panel1.Controls.Add(pnlSidebarDivider);
            panel1.Controls.Add(lblSidebarRole);
            panel1.Controls.Add(lblSidebarBrand);
            panel1.Controls.Add(pnlColorBar);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(245, 720);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // lblSidebarFooter
            // 
            lblSidebarFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSidebarFooter.AutoSize = true;
            lblSidebarFooter.Font = new Font("Segoe UI", 8.5F);
            lblSidebarFooter.ForeColor = Color.FromArgb(155, 140, 195);
            lblSidebarFooter.Location = new Point(61, 681);
            lblSidebarFooter.Name = "lblSidebarFooter";
            lblSidebarFooter.Size = new Size(121, 15);
            lblSidebarFooter.TabIndex = 0;
            lblSidebarFooter.Text = "QuizLive v1.0 • NT106";
            // 
            // DangXuatBtn
            // 
            DangXuatBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            DangXuatBtn.BorderRadius = 8;
            DangXuatBtn.CheckedState.FillColor = Color.FromArgb(198, 40, 40);
            DangXuatBtn.Cursor = Cursors.Hand;
            DangXuatBtn.CustomizableEdges = customizableEdges1;
            DangXuatBtn.DisabledState.FillColor = Color.FromArgb(80, 65, 115);
            DangXuatBtn.DisabledState.ForeColor = Color.FromArgb(180, 175, 195);
            DangXuatBtn.FillColor = Color.FromArgb(72, 30, 108);
            DangXuatBtn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            DangXuatBtn.ForeColor = Color.FromArgb(245, 220, 225);
            DangXuatBtn.HoverState.FillColor = Color.FromArgb(198, 40, 40);
            DangXuatBtn.HoverState.ForeColor = Color.White;
            DangXuatBtn.Location = new Point(18, 622);
            DangXuatBtn.Click += DangXuatBtn_Click;
            DangXuatBtn.Name = "DangXuatBtn";
            DangXuatBtn.ShadowDecoration.CustomizableEdges = customizableEdges2;
            DangXuatBtn.Size = new Size(212, 44);
            DangXuatBtn.TabIndex = 5;
            DangXuatBtn.Text = "Đăng xuất";
            DangXuatBtn.TextOffset = new Point(10, 0);
            // 
            // RankingBtn
            // 
            RankingBtn.BorderRadius = 8;
            RankingBtn.CheckedState.FillColor = Color.FromArgb(93, 46, 168);
            RankingBtn.Cursor = Cursors.Hand;
            RankingBtn.CustomizableEdges = customizableEdges3;
            RankingBtn.DisabledState.FillColor = Color.FromArgb(80, 65, 115);
            RankingBtn.DisabledState.ForeColor = Color.FromArgb(180, 175, 195);
            RankingBtn.FillColor = Color.FromArgb(60, 34, 118);
            RankingBtn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            RankingBtn.ForeColor = Color.White;
            RankingBtn.HoverState.FillColor = Color.FromArgb(93, 46, 168);
            RankingBtn.HoverState.ForeColor = Color.White;
            RankingBtn.Location = new Point(18, 296);
            RankingBtn.Name = "RankingBtn";
            RankingBtn.ShadowDecoration.CustomizableEdges = customizableEdges4;
            RankingBtn.Size = new Size(212, 46);
            RankingBtn.TabIndex = 4;
            RankingBtn.Text = "Lịch sử && Xếp hạng";
            RankingBtn.TextOffset = new Point(10, 0);
            RankingBtn.Click += RankingBtn_Click;
            // 
            // QuanLyPlayerBtn
            // 
            QuanLyPlayerBtn.BorderRadius = 8;
            QuanLyPlayerBtn.CheckedState.FillColor = Color.FromArgb(93, 46, 168);
            QuanLyPlayerBtn.Cursor = Cursors.Hand;
            QuanLyPlayerBtn.CustomizableEdges = customizableEdges5;
            QuanLyPlayerBtn.DisabledState.FillColor = Color.FromArgb(80, 65, 115);
            QuanLyPlayerBtn.DisabledState.ForeColor = Color.FromArgb(180, 175, 195);
            QuanLyPlayerBtn.FillColor = Color.FromArgb(60, 34, 118);
            QuanLyPlayerBtn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            QuanLyPlayerBtn.ForeColor = Color.White;
            QuanLyPlayerBtn.HoverState.FillColor = Color.FromArgb(93, 46, 168);
            QuanLyPlayerBtn.HoverState.ForeColor = Color.White;
            QuanLyPlayerBtn.Location = new Point(18, 240);
            QuanLyPlayerBtn.Name = "QuanLyPlayerBtn";
            QuanLyPlayerBtn.ShadowDecoration.CustomizableEdges = customizableEdges6;
            QuanLyPlayerBtn.Size = new Size(212, 46);
            QuanLyPlayerBtn.TabIndex = 3;
            QuanLyPlayerBtn.Text = "Quản lý người chơi";
            QuanLyPlayerBtn.TextOffset = new Point(10, 0);
            QuanLyPlayerBtn.Click += QuanLyPlayerBtn_Click;
            // 
            // BtnDanhSach
            // 
            BtnDanhSach.BorderRadius = 8;
            BtnDanhSach.CheckedState.FillColor = Color.FromArgb(93, 46, 168);
            BtnDanhSach.Cursor = Cursors.Hand;
            BtnDanhSach.CustomizableEdges = customizableEdges7;
            BtnDanhSach.DisabledState.FillColor = Color.FromArgb(80, 65, 115);
            BtnDanhSach.DisabledState.ForeColor = Color.FromArgb(180, 175, 195);
            BtnDanhSach.FillColor = Color.FromArgb(60, 34, 118);
            BtnDanhSach.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            BtnDanhSach.ForeColor = Color.White;
            BtnDanhSach.HoverState.FillColor = Color.FromArgb(93, 46, 168);
            BtnDanhSach.HoverState.ForeColor = Color.White;
            BtnDanhSach.Location = new Point(18, 184);
            BtnDanhSach.Name = "BtnDanhSach";
            BtnDanhSach.ShadowDecoration.CustomizableEdges = customizableEdges8;
            BtnDanhSach.Size = new Size(212, 46);
            BtnDanhSach.TabIndex = 2;
            BtnDanhSach.Text = "Quản lý bộ câu hỏi";
            BtnDanhSach.TextOffset = new Point(10, 0);
            BtnDanhSach.Click += BtnDanhSach_Click;
            // 
            // TaoPhongBtn
            // 
            TaoPhongBtn.BorderRadius = 8;
            TaoPhongBtn.CheckedState.FillColor = Color.FromArgb(93, 46, 168);
            TaoPhongBtn.Cursor = Cursors.Hand;
            TaoPhongBtn.CustomizableEdges = customizableEdges9;
            TaoPhongBtn.DisabledState.FillColor = Color.FromArgb(80, 65, 115);
            TaoPhongBtn.DisabledState.ForeColor = Color.FromArgb(180, 175, 195);
            TaoPhongBtn.FillColor = Color.FromArgb(60, 34, 118);
            TaoPhongBtn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            TaoPhongBtn.ForeColor = Color.White;
            TaoPhongBtn.HoverState.FillColor = Color.FromArgb(93, 46, 168);
            TaoPhongBtn.HoverState.ForeColor = Color.White;
            TaoPhongBtn.Location = new Point(18, 128);
            TaoPhongBtn.Name = "TaoPhongBtn";
            TaoPhongBtn.ShadowDecoration.CustomizableEdges = customizableEdges10;
            TaoPhongBtn.Size = new Size(212, 46);
            TaoPhongBtn.TabIndex = 1;
            TaoPhongBtn.Text = "Tạo bộ câu hỏi";
            TaoPhongBtn.TextOffset = new Point(10, 0);
            TaoPhongBtn.Click += TaoPhongBtn_Click;
            // 
            // pnlSidebarDivider
            // 
            pnlSidebarDivider.BackColor = Color.FromArgb(72, 44, 130);
            pnlSidebarDivider.Location = new Point(18, 100);
            pnlSidebarDivider.Name = "pnlSidebarDivider";
            pnlSidebarDivider.Size = new Size(212, 1);
            pnlSidebarDivider.TabIndex = 6;
            // 
            // lblSidebarRole
            // 
            lblSidebarRole.AutoSize = true;
            lblSidebarRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSidebarRole.ForeColor = Color.FromArgb(255, 210, 70);
            lblSidebarRole.Location = new Point(24, 68);
            lblSidebarRole.Name = "lblSidebarRole";
            lblSidebarRole.Size = new Size(86, 15);
            lblSidebarRole.TabIndex = 7;
            lblSidebarRole.Text = "HOST PORTAL";
            // 
            // lblSidebarBrand
            // 
            lblSidebarBrand.AutoSize = true;
            lblSidebarBrand.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblSidebarBrand.ForeColor = Color.White;
            lblSidebarBrand.Location = new Point(22, 24);
            lblSidebarBrand.Name = "lblSidebarBrand";
            lblSidebarBrand.Size = new Size(138, 41);
            lblSidebarBrand.TabIndex = 8;
            lblSidebarBrand.Text = "QuizLive";
            // 
            // pnlColorBar
            // 
            pnlColorBar.ColumnCount = 4;
            pnlColorBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlColorBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlColorBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlColorBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlColorBar.Controls.Add(barRed, 0, 0);
            pnlColorBar.Controls.Add(barBlue, 1, 0);
            pnlColorBar.Controls.Add(barYellow, 2, 0);
            pnlColorBar.Controls.Add(barGreen, 3, 0);
            pnlColorBar.Dock = DockStyle.Top;
            pnlColorBar.Location = new Point(0, 0);
            pnlColorBar.Margin = new Padding(0);
            pnlColorBar.Name = "pnlColorBar";
            pnlColorBar.RowCount = 1;
            pnlColorBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlColorBar.Size = new Size(245, 6);
            pnlColorBar.TabIndex = 9;
            // 
            // barRed
            // 
            barRed.BackColor = Color.FromArgb(226, 27, 60);
            barRed.Dock = DockStyle.Fill;
            barRed.Location = new Point(0, 0);
            barRed.Margin = new Padding(0);
            barRed.Name = "barRed";
            barRed.Size = new Size(61, 6);
            barRed.TabIndex = 0;
            // 
            // barBlue
            // 
            barBlue.BackColor = Color.FromArgb(19, 104, 206);
            barBlue.Dock = DockStyle.Fill;
            barBlue.Location = new Point(61, 0);
            barBlue.Margin = new Padding(0);
            barBlue.Name = "barBlue";
            barBlue.Size = new Size(61, 6);
            barBlue.TabIndex = 1;
            // 
            // barYellow
            // 
            barYellow.BackColor = Color.FromArgb(216, 158, 0);
            barYellow.Dock = DockStyle.Fill;
            barYellow.Location = new Point(122, 0);
            barYellow.Margin = new Padding(0);
            barYellow.Name = "barYellow";
            barYellow.Size = new Size(61, 6);
            barYellow.TabIndex = 2;
            // 
            // barGreen
            // 
            barGreen.BackColor = Color.FromArgb(38, 137, 12);
            barGreen.Dock = DockStyle.Fill;
            barGreen.Location = new Point(183, 0);
            barGreen.Margin = new Padding(0);
            barGreen.Name = "barGreen";
            barGreen.Size = new Size(62, 6);
            barGreen.TabIndex = 3;
            // 
            // guna2CustomGradientPanel1
            // 
            guna2CustomGradientPanel1.BackColor = Color.FromArgb(244, 242, 248);
            guna2CustomGradientPanel1.Controls.Add(panelContent);
            guna2CustomGradientPanel1.Controls.Add(pnlTopBar);
            guna2CustomGradientPanel1.CustomizableEdges = customizableEdges11;
            guna2CustomGradientPanel1.Dock = DockStyle.Fill;
            guna2CustomGradientPanel1.FillColor = Color.FromArgb(244, 242, 248);
            guna2CustomGradientPanel1.FillColor2 = Color.FromArgb(244, 242, 248);
            guna2CustomGradientPanel1.FillColor3 = Color.FromArgb(244, 242, 248);
            guna2CustomGradientPanel1.FillColor4 = Color.FromArgb(244, 242, 248);
            guna2CustomGradientPanel1.Location = new Point(245, 0);
            guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            guna2CustomGradientPanel1.ShadowDecoration.CustomizableEdges = customizableEdges12;
            guna2CustomGradientPanel1.Size = new Size(955, 720);
            guna2CustomGradientPanel1.TabIndex = 1;
            guna2CustomGradientPanel1.Paint += guna2CustomGradientPanel1_Paint;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(66, 20, 148);
            panelContent.Controls.Add(layoutWelcome);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 66);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(0);
            panelContent.Size = new Size(955, 654);
            panelContent.TabIndex = 1;
            panelContent.Paint += panelContent_Paint;
            // 
            // layoutWelcome
            // 
            layoutWelcome.BackColor = Color.Transparent;
            layoutWelcome.ColumnCount = 3;
            layoutWelcome.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutWelcome.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 540F));
            layoutWelcome.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutWelcome.Controls.Add(pnlWelcome, 1, 1);
            layoutWelcome.Dock = DockStyle.Fill;
            layoutWelcome.Location = new Point(0, 0);
            layoutWelcome.Name = "layoutWelcome";
            layoutWelcome.RowCount = 3;
            layoutWelcome.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutWelcome.RowStyles.Add(new RowStyle(SizeType.Absolute, 232F));
            layoutWelcome.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutWelcome.Size = new Size(955, 654);
            layoutWelcome.TabIndex = 0;
            // 
            // pnlWelcome
            // 
            pnlWelcome.BackColor = Color.White;
            pnlWelcome.Controls.Add(btnQuickList);
            pnlWelcome.Controls.Add(btnQuickCreate);
            pnlWelcome.Controls.Add(lblWelcomeDesc);
            pnlWelcome.Controls.Add(lblWelcomeTitle);
            pnlWelcome.Controls.Add(pnlWelcomeAccent);
            pnlWelcome.Dock = DockStyle.Fill;
            pnlWelcome.Location = new Point(146, 181);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(614, 244);
            pnlWelcome.TabIndex = 0;
            // 
            // btnQuickList
            // 
            btnQuickList.BackColor = Color.FromArgb(236, 232, 246);
            btnQuickList.Cursor = Cursors.Hand;
            btnQuickList.FlatAppearance.BorderSize = 0;
            btnQuickList.FlatStyle = FlatStyle.Flat;
            btnQuickList.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnQuickList.ForeColor = Color.FromArgb(70, 23, 143);
            btnQuickList.Location = new Point(276, 148);
            btnQuickList.Name = "btnQuickList";
            btnQuickList.Size = new Size(236, 44);
            btnQuickList.TabIndex = 0;
            btnQuickList.Text = "Quản lý bộ câu hỏi";
            btnQuickList.UseVisualStyleBackColor = false;
            btnQuickList.Click += BtnDanhSach_Click;
            // 
            // btnQuickCreate
            // 
            btnQuickCreate.BackColor = Color.FromArgb(70, 23, 143);
            btnQuickCreate.Cursor = Cursors.Hand;
            btnQuickCreate.FlatAppearance.BorderSize = 0;
            btnQuickCreate.FlatStyle = FlatStyle.Flat;
            btnQuickCreate.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnQuickCreate.ForeColor = Color.White;
            btnQuickCreate.Location = new Point(28, 148);
            btnQuickCreate.Name = "btnQuickCreate";
            btnQuickCreate.Size = new Size(232, 44);
            btnQuickCreate.TabIndex = 1;
            btnQuickCreate.Text = "Tạo bộ câu hỏi mới";
            btnQuickCreate.UseVisualStyleBackColor = false;
            btnQuickCreate.Click += TaoPhongBtn_Click;
            // 
            // lblWelcomeDesc
            // 
            lblWelcomeDesc.Font = new Font("Segoe UI", 10.5F);
            lblWelcomeDesc.ForeColor = Color.FromArgb(115, 115, 130);
            lblWelcomeDesc.Location = new Point(28, 72);
            lblWelcomeDesc.Name = "lblWelcomeDesc";
            lblWelcomeDesc.Size = new Size(484, 48);
            lblWelcomeDesc.TabIndex = 2;
            lblWelcomeDesc.Text = "Chọn 'Tạo bộ câu hỏi' để soạn đề mới hoặc 'Quản lý bộ câu hỏi' để mở phòng chơi.";
            // 
            // lblWelcomeTitle
            // 
            lblWelcomeTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWelcomeTitle.ForeColor = Color.FromArgb(35, 27, 49);
            lblWelcomeTitle.Location = new Point(28, 30);
            lblWelcomeTitle.Name = "lblWelcomeTitle";
            lblWelcomeTitle.Size = new Size(484, 36);
            lblWelcomeTitle.TabIndex = 3;
            lblWelcomeTitle.Text = "Chào mừng đến với QuizLive Host";
            // 
            // pnlWelcomeAccent
            // 
            pnlWelcomeAccent.BackColor = Color.FromArgb(70, 23, 143);
            pnlWelcomeAccent.Dock = DockStyle.Top;
            pnlWelcomeAccent.Location = new Point(0, 0);
            pnlWelcomeAccent.Name = "pnlWelcomeAccent";
            pnlWelcomeAccent.Size = new Size(614, 5);
            pnlWelcomeAccent.TabIndex = 4;
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Controls.Add(lblHostName);
            pnlTopBar.Controls.Add(lblHeaderTitle);
            pnlTopBar.Controls.Add(pnlTopBarBorder);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Padding = new Padding(26, 0, 26, 0);
            pnlTopBar.Size = new Size(955, 66);
            pnlTopBar.TabIndex = 0;
            // 
            // lblHostName
            // 
            lblHostName.AutoEllipsis = true;
            lblHostName.Dock = DockStyle.Right;
            lblHostName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblHostName.ForeColor = Color.FromArgb(70, 23, 143);
            lblHostName.Location = new Point(569, 0);
            lblHostName.Name = "lblHostName";
            lblHostName.Size = new Size(360, 65);
            lblHostName.TabIndex = 0;
            lblHostName.Text = "Host";
            lblHostName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Dock = DockStyle.Left;
            lblHeaderTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(35, 27, 49);
            lblHeaderTitle.Location = new Point(26, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(664, 65);
            lblHeaderTitle.TabIndex = 1;
            lblHeaderTitle.Text = "Bảng điều khiển Host";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTopBarBorder
            // 
            pnlTopBarBorder.BackColor = Color.FromArgb(226, 222, 238);
            pnlTopBarBorder.Dock = DockStyle.Bottom;
            pnlTopBarBorder.Location = new Point(26, 65);
            pnlTopBarBorder.Name = "pnlTopBarBorder";
            pnlTopBarBorder.Size = new Size(903, 1);
            pnlTopBarBorder.TabIndex = 2;
            // 
            // Host
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 242, 248);
            ClientSize = new Size(1200, 720);
            Controls.Add(guna2CustomGradientPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(960, 640);
            Name = "Host";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Host";
            WindowState = FormWindowState.Maximized;
            Load += Form_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlColorBar.ResumeLayout(false);
            guna2CustomGradientPanel1.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            layoutWelcome.ResumeLayout(false);
            pnlWelcome.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2Button TaoPhongBtn;
        private Guna.UI2.WinForms.Guna2Button QuanLyPlayerBtn;
        private Guna.UI2.WinForms.Guna2Button RankingBtn;
        private Guna.UI2.WinForms.Guna2Button DangXuatBtn;
        private Panel panel1;
        private TableLayoutPanel pnlColorBar;
        private Panel barRed;
        private Panel barBlue;
        private Panel barYellow;
        private Panel barGreen;
        private Label lblSidebarBrand;
        private Label lblSidebarRole;
        private Panel pnlSidebarDivider;
        private Label lblSidebarFooter;
        private Panel pnlTopBar;
        private Panel pnlTopBarBorder;
        private Label lblHeaderTitle;
        private Label lblHostName;
        private Panel panelContent;
        private TableLayoutPanel layoutWelcome;
        private Panel pnlWelcome;
        private Panel pnlWelcomeAccent;
        private Label lblWelcomeTitle;
        private Label lblWelcomeDesc;
        private Button btnQuickCreate;
        private Button btnQuickList;
        private Guna.UI2.WinForms.Guna2Button BtnDanhSach;
    }
}
