using System.Drawing;
using System.Windows.Forms;


namespace QUIZLIVE.client.Forms
{
    partial class FrmLogin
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

        private void InitializeComponent()
        {
            pnlBrand = new Panel();
            barRed = new Panel();
            barBlue = new Panel();
            barYellow = new Panel();
            barGreen = new Panel();
            lblBadge = new Label();
            lblBrandTitle = new Label();
            lblBrandDesc = new Label();
            lblVersion = new Label();
            pnlMain = new Panel();
            lblWelcome = new Label();
            lblSub = new Label();
            lblUser = new Label();
            pnlUserBox = new Panel();
            txtUsername = new TextBox();
            pnlUserLine = new Panel();
            lblPass = new Label();
            pnlPassBox = new Panel();
            txtPassword = new TextBox();
            pnlPassLine = new Panel();
            chkShowPass = new CheckBox();
            btnLogin = new Button();
            lblAsk = new Label();
            lnkRegister = new LinkLabel();
            pnlBrand.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlUserBox.SuspendLayout();
            pnlPassBox.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(46, 23, 96);
            pnlBrand.Controls.Add(barRed);
            pnlBrand.Controls.Add(barBlue);
            pnlBrand.Controls.Add(barYellow);
            pnlBrand.Controls.Add(barGreen);
            pnlBrand.Controls.Add(lblBadge);
            pnlBrand.Controls.Add(lblBrandTitle);
            pnlBrand.Controls.Add(lblBrandDesc);
            pnlBrand.Controls.Add(lblVersion);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(362, 460);
            pnlBrand.TabIndex = 1;
            // 
            // barRed
            // 
            barRed.BackColor = Color.FromArgb(226, 27, 60);
            barRed.Location = new Point(0, 0);
            barRed.Name = "barRed";
            barRed.Size = new Size(80, 6);
            barRed.TabIndex = 0;
            // 
            // barBlue
            // 
            barBlue.BackColor = Color.FromArgb(19, 104, 206);
            barBlue.Location = new Point(80, 0);
            barBlue.Name = "barBlue";
            barBlue.Size = new Size(80, 6);
            barBlue.TabIndex = 1;
            // 
            // barYellow
            // 
            barYellow.BackColor = Color.FromArgb(216, 158, 0);
            barYellow.Location = new Point(160, 0);
            barYellow.Name = "barYellow";
            barYellow.Size = new Size(80, 6);
            barYellow.TabIndex = 2;
            // 
            // barGreen
            // 
            barGreen.BackColor = Color.FromArgb(38, 137, 12);
            barGreen.Location = new Point(240, 0);
            barGreen.Name = "barGreen";
            barGreen.Size = new Size(80, 6);
            barGreen.TabIndex = 3;
            // 
            // lblBadge
            // 
            lblBadge.AutoSize = true;
            lblBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBadge.ForeColor = Color.FromArgb(255, 210, 70);
            lblBadge.Location = new Point(32, 95);
            lblBadge.Name = "lblBadge";
            lblBadge.Size = new Size(109, 20);
            lblBadge.TabIndex = 4;
            lblBadge.Text = "HOST PORTAL";
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(27, 118);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(214, 62);
            lblBrandTitle.TabIndex = 5;
            lblBrandTitle.Text = "QuizLive";
            // 
            // lblBrandDesc
            // 
            lblBrandDesc.Font = new Font("Segoe UI", 10F);
            lblBrandDesc.ForeColor = Color.FromArgb(215, 205, 240);
            lblBrandDesc.Location = new Point(18, 180);
            lblBrandDesc.Name = "lblBrandDesc";
            lblBrandDesc.Size = new Size(338, 98);
            lblBrandDesc.TabIndex = 6;
            lblBrandDesc.Text = "Tổ chức trò chơi trắc nghiệm\ntrực tuyến thời gian thực.\nNhanh chóng – Trực quan – Sôi động.";
            
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Segoe UI", 8.5F);
            lblVersion.ForeColor = Color.FromArgb(155, 140, 195);
            lblVersion.Location = new Point(32, 418);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(196, 20);
            lblVersion.TabIndex = 7;
            lblVersion.Text = "QuizLive v1.0 • Đồ án NT106";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.White;
            pnlMain.Controls.Add(lblWelcome);
            pnlMain.Controls.Add(lblSub);
            pnlMain.Controls.Add(lblUser);
            pnlMain.Controls.Add(pnlUserBox);
            pnlMain.Controls.Add(lblPass);
            pnlMain.Controls.Add(pnlPassBox);
            pnlMain.Controls.Add(chkShowPass);
            pnlMain.Controls.Add(btnLogin);
            pnlMain.Controls.Add(lblAsk);
            pnlMain.Controls.Add(lnkRegister);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(362, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(429, 460);
            pnlMain.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(35, 35, 50);
            lblWelcome.Location = new Point(45, 42);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(194, 46);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Đăng nhập";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 9.5F);
            lblSub.ForeColor = Color.FromArgb(125, 125, 140);
            lblSub.Location = new Point(48, 83);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(296, 21);
            lblSub.TabIndex = 1;
            lblSub.Text = "Nhập thông tin tài khoản Host để bắt đầu";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(65, 65, 80);
            lblUser.Location = new Point(48, 125);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(123, 21);
            lblUser.TabIndex = 2;
            lblUser.Text = "Tên đăng nhập";
            // 
            // pnlUserBox
            // 
            pnlUserBox.BackColor = Color.FromArgb(245, 246, 250);
            pnlUserBox.Controls.Add(txtUsername);
            pnlUserBox.Controls.Add(pnlUserLine);
            pnlUserBox.Location = new Point(48, 148);
            pnlUserBox.Name = "pnlUserBox";
            pnlUserBox.Size = new Size(340, 38);
            pnlUserBox.TabIndex = 3;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(245, 246, 250);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(12, 8);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(316, 25);
            txtUsername.TabIndex = 0;
            txtUsername.Enter += txtUsername_Enter;
            txtUsername.Leave += txtUsername_Leave;
            // 
            // pnlUserLine
            // 
            pnlUserLine.BackColor = Color.FromArgb(210, 212, 220);
            pnlUserLine.Dock = DockStyle.Bottom;
            pnlUserLine.Location = new Point(0, 36);
            pnlUserLine.Name = "pnlUserLine";
            pnlUserLine.Size = new Size(340, 2);
            pnlUserLine.TabIndex = 1;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(65, 65, 80);
            lblPass.Location = new Point(48, 202);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(82, 21);
            lblPass.TabIndex = 4;
            lblPass.Text = "Mật khẩu";
            // 
            // pnlPassBox
            // 
            pnlPassBox.BackColor = Color.FromArgb(245, 246, 250);
            pnlPassBox.Controls.Add(txtPassword);
            pnlPassBox.Controls.Add(pnlPassLine);
            pnlPassBox.Location = new Point(48, 225);
            pnlPassBox.Name = "pnlPassBox";
            pnlPassBox.Size = new Size(340, 38);
            pnlPassBox.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(245, 246, 250);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(12, 8);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(316, 25);
            txtPassword.TabIndex = 0;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Enter += txtPassword_Enter;
            txtPassword.Leave += txtPassword_Leave;
            // 
            // pnlPassLine
            // 
            pnlPassLine.BackColor = Color.FromArgb(210, 212, 220);
            pnlPassLine.Dock = DockStyle.Bottom;
            pnlPassLine.Location = new Point(0, 36);
            pnlPassLine.Name = "pnlPassLine";
            pnlPassLine.Size = new Size(340, 2);
            pnlPassLine.TabIndex = 1;
            // 
            // chkShowPass
            // 
            chkShowPass.AutoSize = true;
            chkShowPass.Cursor = Cursors.Hand;
            chkShowPass.Font = new Font("Segoe UI", 9F);
            chkShowPass.ForeColor = Color.FromArgb(100, 100, 115);
            chkShowPass.Location = new Point(48, 274);
            chkShowPass.Name = "chkShowPass";
            chkShowPass.Size = new Size(127, 24);
            chkShowPass.TabIndex = 6;
            chkShowPass.Text = "Hiện mật khẩu";
            chkShowPass.CheckedChanged += chkShowPass_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(70, 23, 143);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(48, 314);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(340, 44);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblAsk
            // 
            lblAsk.AutoSize = true;
            lblAsk.Font = new Font("Segoe UI", 9.5F);
            lblAsk.ForeColor = Color.FromArgb(110, 110, 125);
            lblAsk.Location = new Point(92, 380);
            lblAsk.Name = "lblAsk";
            lblAsk.Size = new Size(141, 21);
            lblAsk.TabIndex = 8;
            lblAsk.Text = "Chưa có tài khoản?";
            // 
            // lnkRegister
            // 
            lnkRegister.AutoSize = true;
            lnkRegister.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lnkRegister.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkRegister.LinkColor = Color.FromArgb(70, 23, 143);
            lnkRegister.Location = new Point(239, 380);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new Size(115, 21);
            lnkRegister.TabIndex = 9;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "Đăng ký ngay";
            lnkRegister.LinkClicked += lnkRegister_LinkClicked;
            // 
            // FrmLogin
            // 
            ClientSize = new Size(791, 460);
            Controls.Add(pnlMain);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Đăng nhập Host";
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlUserBox.ResumeLayout(false);
            pnlUserBox.PerformLayout();
            pnlPassBox.ResumeLayout(false);
            pnlPassBox.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlBrand;
        private Panel barRed;
        private Panel barBlue;
        private Panel barYellow;
        private Panel barGreen;
        private Label lblBadge;
        private Label lblBrandTitle;
        private Label lblBrandDesc;
        private Label lblVersion;

        private Panel pnlMain;
        private Label lblWelcome;
        private Label lblSub;
        private Label lblUser;
        private Panel pnlUserBox;
        private TextBox txtUsername;
        private Panel pnlUserLine;
        private Label lblPass;
        private Panel pnlPassBox;
        private TextBox txtPassword;
        private Panel pnlPassLine;
        private CheckBox chkShowPass;
        private Button btnLogin;
        private Label lblAsk;
        private LinkLabel lnkRegister;
    }
}