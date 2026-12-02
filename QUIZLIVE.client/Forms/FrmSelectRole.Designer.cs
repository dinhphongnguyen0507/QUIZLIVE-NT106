using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmSelectRole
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
            lblBrand = new Label();
            lblSub = new Label();
            btnPlayer = new Button();
            btnHost = new Button();
            lblFooter = new Label();
            lblServer = new Label();
            txtServerIP = new TextBox();

            pnlCard.SuspendLayout();
            SuspendLayout();

            // 1. Thẻ trắng trung tâm
            pnlCard.BackColor = Color.White;
            pnlCard.Location = new Point(45, 30);
            pnlCard.Size = new Size(430, 375);
            pnlCard.Controls.Add(lblBrand);
            pnlCard.Controls.Add(lblSub);
            pnlCard.Controls.Add(btnPlayer);
            pnlCard.Controls.Add(btnHost);
            pnlCard.Controls.Add(lblFooter);

            // 2. Tiêu đề QuizLive
            lblBrand.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(46, 23, 96);
            lblBrand.Location = new Point(30, 24);
            lblBrand.Size = new Size(370, 45);
            lblBrand.Text = "QuizLive";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;

            lblSub.Font = new Font("Segoe UI", 10F);
            lblSub.ForeColor = Color.FromArgb(115, 115, 130);
            lblSub.Location = new Point(30, 72);
            lblSub.Size = new Size(370, 25);
            lblSub.Text = "Chọn vai trò của bạn để tiếp tục";
            lblSub.TextAlign = ContentAlignment.MiddleCenter;

            // 3. Nút chọn vai trò PLAYER (Màu xanh dương)
            btnPlayer.BackColor = Color.FromArgb(19, 104, 206);
            btnPlayer.Cursor = Cursors.Hand;
            btnPlayer.FlatAppearance.BorderSize = 0;
            btnPlayer.FlatStyle = FlatStyle.Flat;
            btnPlayer.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPlayer.ForeColor = Color.White;
            btnPlayer.Location = new Point(40, 118);
            btnPlayer.Size = new Size(350, 82);
            btnPlayer.Text = "TÔI LÀ NGƯỜI CHƠI (PLAYER)\nNhập mã phòng để tham gia ngay";
            btnPlayer.Click += btnPlayer_Click;

            // 4. Nút chọn vai trò HOST (Màu tím đậm)
            btnHost.BackColor = Color.FromArgb(70, 23, 143);
            btnHost.Cursor = Cursors.Hand;
            btnHost.FlatAppearance.BorderSize = 0;
            btnHost.FlatStyle = FlatStyle.Flat;
            btnHost.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnHost.ForeColor = Color.White;
            btnHost.Location = new Point(40, 218);
            btnHost.Size = new Size(350, 82);
            btnHost.Text = "TÔI LÀ NGƯỜI TỔ CHỨC (HOST)\nĐăng nhập để tạo đề và mở phòng";
            btnHost.Click += btnHost_Click;

            // 5. Ghi chú phía dưới thẻ
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.FromArgb(150, 150, 165);
            lblFooter.Location = new Point(30, 326);
            lblFooter.Size = new Size(370, 22);
            lblFooter.Text = "QuizLive v1.0 • Đồ án NT106";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;

            // 6. Thanh cấu hình IP Server nhỏ ở mép dưới (mặc định 127.0.0.1)
            lblServer.AutoSize = true;
            lblServer.Font = new Font("Segoe UI", 9F);
            lblServer.ForeColor = Color.FromArgb(200, 190, 230);
            lblServer.Location = new Point(125, 428);
            lblServer.Text = "● Server IP:";

            txtServerIP.BackColor = Color.FromArgb(65, 35, 125);
            txtServerIP.BorderStyle = BorderStyle.FixedSingle;
            txtServerIP.Font = new Font("Segoe UI", 9.5F);
            txtServerIP.ForeColor = Color.White;
            txtServerIP.Location = new Point(210, 425);
            txtServerIP.Size = new Size(165, 25);
            txtServerIP.Text = "127.0.0.1";
            txtServerIP.TextAlign = HorizontalAlignment.Center;

            // 7. Cấu hình cửa sổ Form chính
            BackColor = Color.FromArgb(46, 23, 96);
            ClientSize = new Size(520, 475);
            Controls.Add(pnlCard);
            Controls.Add(lblServer);
            Controls.Add(txtServerIP);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmSelectRole";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Chọn vai trò";

            pnlCard.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel pnlCard;
        private Label lblBrand;
        private Label lblSub;
        private Button btnPlayer;
        private Button btnHost;
        private Label lblFooter;
        private Label lblServer;
        private TextBox txtServerIP;
    }
}