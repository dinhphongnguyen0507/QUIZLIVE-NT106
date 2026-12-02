using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmRegister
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
            pnlCard = new Panel();
            lblTitle = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPass = new Label();
            txtConfirmPass = new TextBox();
            btnRegister = new Button();
            btnBack = new Button();

            pnlCard.SuspendLayout();
            SuspendLayout();

            
            pnlCard.BackColor = Color.White;
            pnlCard.Location = new Point(40, 30);
            pnlCard.Size = new Size(380, 510);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblFullName);
            pnlCard.Controls.Add(txtFullName);
            pnlCard.Controls.Add(lblUsername);
            pnlCard.Controls.Add(txtUsername);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(lblConfirmPass);
            pnlCard.Controls.Add(txtConfirmPass);
            pnlCard.Controls.Add(btnRegister);
            pnlCard.Controls.Add(btnBack);

            
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(46, 23, 96);
            lblTitle.Location = new Point(30, 22);
            lblTitle.Size = new Size(320, 40);
            lblTitle.Text = "ĐĂNG KÝ TÀI KHOẢN";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 10F);
            lblFullName.ForeColor = Color.FromArgb(90, 90, 105);
            lblFullName.Location = new Point(30, 78);
            lblFullName.Text = "Họ và tên hiển thị";

            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 12F);
            txtFullName.Location = new Point(30, 102);
            txtFullName.Size = new Size(320, 34);

            
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.ForeColor = Color.FromArgb(90, 90, 105);
            lblUsername.Location = new Point(30, 148);
            lblUsername.Text = "Tên đăng nhập";

            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.Location = new Point(30, 172);
            txtUsername.Size = new Size(320, 34);

            
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.FromArgb(90, 90, 105);
            lblPassword.Location = new Point(30, 218);
            lblPassword.Text = "Mật khẩu";

            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(30, 242);
            txtPassword.Size = new Size(320, 34);
            txtPassword.UseSystemPasswordChar = true;

            
            lblConfirmPass.AutoSize = true;
            lblConfirmPass.Font = new Font("Segoe UI", 10F);
            lblConfirmPass.ForeColor = Color.FromArgb(90, 90, 105);
            lblConfirmPass.Location = new Point(30, 288);
            lblConfirmPass.Text = "Nhập lại mật khẩu";

            txtConfirmPass.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPass.Font = new Font("Segoe UI", 12F);
            txtConfirmPass.Location = new Point(30, 312);
            txtConfirmPass.Size = new Size(320, 34);
            txtConfirmPass.UseSystemPasswordChar = true;

            
            btnRegister.BackColor = Color.FromArgb(38, 137, 12);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(30, 370);
            btnRegister.Size = new Size(320, 44);
            btnRegister.Text = "TẠO TÀI KHOẢN";
            btnRegister.Click += btnRegister_Click; 

            
            btnBack.BackColor = Color.FromArgb(240, 240, 245);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F);
            btnBack.ForeColor = Color.FromArgb(70, 70, 85);
            btnBack.Location = new Point(30, 426);
            btnBack.Size = new Size(320, 38);
            btnBack.Text = "Quay lại đăng nhập";
            btnBack.Click += btnBack_Click; 

            
            BackColor = Color.FromArgb(46, 23, 96);
            ClientSize = new Size(460, 570);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Đăng ký Host";

            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        
        private Panel pnlCard;
        private Label lblTitle;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirmPass;
        private TextBox txtConfirmPass;
        private Button btnRegister;
        private Button btnBack;
    }
}