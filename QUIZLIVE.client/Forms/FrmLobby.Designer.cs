
#nullable disable

using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmLobby
    {
        private TableLayoutPanel layoutRoot;
        private TableLayoutPanel layoutHeader;
        private TableLayoutPanel layoutPin;
        private TableLayoutPanel layoutActions;
        private TableLayoutPanel layoutBody;
        private TableLayoutPanel layoutRoster;
        private TableLayoutPanel layoutFooter;

        private Label lblBrand;
        private Label lblPinCaption;
        private Label lblRoomCode;
        private Label lblJoinHint;
        private Label lblLobbyTitle;
        private Label lblWaiting;
        private Label lblRosterTitle;
        private Label lblLobbyHint;
        private Label lblPlayerCount;
        private Label lblDemo;
        private Label lblRoomStatus;

        private FlowLayoutPanel flpPlayers;

        private Button btnCopyPin;
        private Button btnExit;

        private void InitializeComponent()
        {
            // Khởi tạo các khu vực giao diện
            layoutRoot = new TableLayoutPanel();
            layoutHeader = new TableLayoutPanel();
            layoutPin = new TableLayoutPanel();
            layoutActions = new TableLayoutPanel();
            layoutBody = new TableLayoutPanel();
            layoutRoster = new TableLayoutPanel();
            layoutFooter = new TableLayoutPanel();

            // Khởi tạo Label
            lblBrand = new Label();
            lblPinCaption = new Label();
            lblRoomCode = new Label();
            lblJoinHint = new Label();
            lblLobbyTitle = new Label();
            lblWaiting = new Label();
            lblRosterTitle = new Label();
            lblLobbyHint = new Label();
            lblPlayerCount = new Label();
            lblDemo = new Label();
            lblRoomStatus = new Label();

            // Khởi tạo danh sách người chơi và Button
            flpPlayers = new FlowLayoutPanel();
            btnCopyPin = new Button();
            btnExit = new Button();

            SuspendLayout();

            // =========================
            // GIAO DIỆN TỔNG
            // =========================

            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Margin = new Padding(0);
            layoutRoot.Padding = new Padding(24, 18, 24, 18);
            layoutRoot.BackColor = Color.FromArgb(70, 23, 143);
            layoutRoot.ColumnCount = 1;
            layoutRoot.RowCount = 3;

            layoutRoot.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            layoutRoot.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 120F));

            layoutRoot.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            layoutRoot.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 70F));

            // =========================
            // HEADER
            // =========================

            layoutHeader.Dock = DockStyle.Fill;
            layoutHeader.Margin = new Padding(0);
            layoutHeader.Padding = new Padding(12);
            layoutHeader.BackColor = Color.FromArgb(54, 20, 113);
            layoutHeader.ColumnCount = 3;
            layoutHeader.RowCount = 1;

            layoutHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 22F));

            layoutHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 56F));

            layoutHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 22F));

            layoutHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            // Logo QuizLive
            lblBrand.Dock = DockStyle.Fill;
            lblBrand.Margin = new Padding(0);
            lblBrand.Text = "QuizLive!";
            lblBrand.Font = new Font(
                "Segoe UI", 28F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;

            // =========================
            // KHU VỰC PIN
            // =========================

            layoutPin.Dock = DockStyle.Fill;
            layoutPin.Margin = new Padding(0);
            layoutPin.Padding = new Padding(12, 4, 12, 4);
            layoutPin.BackColor = Color.White;
            layoutPin.ColumnCount = 2;
            layoutPin.RowCount = 3;

            layoutPin.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 76F));

            layoutPin.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 24F));

            layoutPin.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            layoutPin.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            layoutPin.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 22F));

            lblPinCaption.Dock = DockStyle.Fill;
            lblPinCaption.Margin = new Padding(0);
            lblPinCaption.Text = "GAME PIN / MÃ PHÒNG";
            lblPinCaption.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);
            lblPinCaption.ForeColor = Color.FromArgb(70, 23, 143);
            lblPinCaption.TextAlign = ContentAlignment.MiddleLeft;

            lblRoomCode.Dock = DockStyle.Fill;
            lblRoomCode.Margin = new Padding(0);
            lblRoomCode.Text = "000 000";
            lblRoomCode.Font = new Font(
                "Segoe UI", 26F, FontStyle.Bold);
            lblRoomCode.ForeColor = Color.FromArgb(35, 27, 49);
            lblRoomCode.TextAlign = ContentAlignment.MiddleLeft;

            btnCopyPin.Dock = DockStyle.Fill;
            btnCopyPin.Margin = new Padding(4);
            btnCopyPin.Text = "COPY";
            btnCopyPin.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);
            btnCopyPin.BackColor = Color.FromArgb(237, 230, 250);
            btnCopyPin.ForeColor = Color.FromArgb(70, 23, 143);
            btnCopyPin.FlatStyle = FlatStyle.Flat;
            btnCopyPin.FlatAppearance.BorderSize = 0;
            btnCopyPin.UseVisualStyleBackColor = false;
            btnCopyPin.Cursor = Cursors.Hand;
            btnCopyPin.Click += btnCopyPin_Click;

            lblJoinHint.Dock = DockStyle.Fill;
            lblJoinHint.Margin = new Padding(0);
            lblJoinHint.Text = "Mã phòng của bạn";
            lblJoinHint.Font = new Font(
                "Segoe UI", 9F, FontStyle.Regular);
            lblJoinHint.ForeColor = Color.Gray;
            lblJoinHint.TextAlign = ContentAlignment.MiddleLeft;

            layoutPin.Controls.Add(lblPinCaption, 0, 0);
            layoutPin.SetColumnSpan(lblPinCaption, 2);

            layoutPin.Controls.Add(lblRoomCode, 0, 1);
            layoutPin.Controls.Add(btnCopyPin, 1, 1);

            layoutPin.Controls.Add(lblJoinHint, 0, 2);
            layoutPin.SetColumnSpan(lblJoinHint, 2);

            // =========================
            // NÚT RỜI PHÒNG
            // =========================

            layoutActions.Dock = DockStyle.Fill;
            layoutActions.Margin = new Padding(0);
            layoutActions.ColumnCount = 1;
            layoutActions.RowCount = 1;

            layoutActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            layoutActions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            btnExit.Dock = DockStyle.Fill;
            btnExit.Margin = new Padding(8);
            btnExit.Text = "RỜI PHÒNG";
            btnExit.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);
            btnExit.BackColor = Color.FromArgb(42, 17, 88);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Click += btnExit_Click;

            layoutActions.Controls.Add(btnExit, 0, 0);

            layoutHeader.Controls.Add(lblBrand, 0, 0);
            layoutHeader.Controls.Add(layoutPin, 1, 0);
            layoutHeader.Controls.Add(layoutActions, 2, 0);

            // =========================
            // NỘI DUNG CHÍNH
            // =========================

            layoutBody.Dock = DockStyle.Fill;
            layoutBody.Margin = new Padding(0);
            layoutBody.Padding = new Padding(18, 12, 18, 8);
            layoutBody.BackColor = Color.FromArgb(70, 23, 143);
            layoutBody.ColumnCount = 1;
            layoutBody.RowCount = 4;

            layoutBody.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            layoutBody.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 76F));

            layoutBody.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42F));

            layoutBody.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            layoutBody.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42F));

            // Tiêu đề Lobby
            lblLobbyTitle.Dock = DockStyle.Fill;
            lblLobbyTitle.Margin = new Padding(0);
            lblLobbyTitle.Text = "BẠN ĐÃ VÀO PHÒNG!";
            lblLobbyTitle.Font = new Font(
                "Segoe UI", 30F, FontStyle.Bold);
            lblLobbyTitle.ForeColor = Color.White;
            lblLobbyTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Thông báo chờ
            lblWaiting.Dock = DockStyle.Fill;
            lblWaiting.Margin = new Padding(0);
            lblWaiting.Text = "Đang chờ Host bắt đầu trò chơi...";
            lblWaiting.Font = new Font(
                "Segoe UI", 14F, FontStyle.Regular);
            lblWaiting.ForeColor = Color.FromArgb(222, 207, 255);
            lblWaiting.TextAlign = ContentAlignment.MiddleCenter;

            // =========================
            // DANH SÁCH NGƯỜI CHƠI
            // =========================

            layoutRoster.Dock = DockStyle.Fill;
            layoutRoster.Margin = new Padding(0);
            layoutRoster.Padding = new Padding(18, 8, 18, 12);
            layoutRoster.BackColor = Color.FromArgb(54, 20, 113);
            layoutRoster.ColumnCount = 1;
            layoutRoster.RowCount = 2;

            layoutRoster.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            layoutRoster.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            layoutRoster.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            lblRosterTitle.Dock = DockStyle.Fill;
            lblRosterTitle.Margin = new Padding(0);
            lblRosterTitle.Text = "NGƯỜI CHƠI TRONG PHÒNG";
            lblRosterTitle.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);
            lblRosterTitle.ForeColor = Color.FromArgb(222, 207, 255);
            lblRosterTitle.TextAlign = ContentAlignment.MiddleLeft;

            flpPlayers.Dock = DockStyle.Fill;
            flpPlayers.Margin = new Padding(0);
            flpPlayers.Padding = new Padding(12);
            flpPlayers.BackColor = Color.FromArgb(42, 17, 88);
            flpPlayers.AutoScroll = true;
            flpPlayers.WrapContents = true;
            flpPlayers.FlowDirection = FlowDirection.LeftToRight;

            layoutRoster.Controls.Add(lblRosterTitle, 0, 0);
            layoutRoster.Controls.Add(flpPlayers, 0, 1);

            // Gợi ý phía dưới
            lblLobbyHint.Dock = DockStyle.Fill;
            lblLobbyHint.Margin = new Padding(0);
            lblLobbyHint.Text = "Vui lòng giữ kết nối và chờ Host bắt đầu.";
            lblLobbyHint.Font = new Font(
                "Segoe UI", 12F, FontStyle.Regular);
            lblLobbyHint.ForeColor = Color.FromArgb(222, 207, 255);
            lblLobbyHint.TextAlign = ContentAlignment.MiddleCenter;

            layoutBody.Controls.Add(lblLobbyTitle, 0, 0);
            layoutBody.Controls.Add(lblWaiting, 0, 1);
            layoutBody.Controls.Add(layoutRoster, 0, 2);
            layoutBody.Controls.Add(lblLobbyHint, 0, 3);

            // =========================
            // FOOTER
            // =========================

            layoutFooter.Dock = DockStyle.Fill;
            layoutFooter.Margin = new Padding(0);
            layoutFooter.Padding = new Padding(16, 0, 16, 0);
            layoutFooter.BackColor = Color.FromArgb(42, 17, 88);
            layoutFooter.ColumnCount = 3;
            layoutFooter.RowCount = 1;

            layoutFooter.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 35F));

            layoutFooter.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 40F));

            layoutFooter.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));

            layoutFooter.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            lblPlayerCount.Dock = DockStyle.Fill;
            lblPlayerCount.Margin = new Padding(0);
            lblPlayerCount.Text = "0 người chơi";
            lblPlayerCount.Font = new Font(
                "Segoe UI", 15F, FontStyle.Bold);
            lblPlayerCount.ForeColor = Color.White;
            lblPlayerCount.TextAlign = ContentAlignment.MiddleLeft;

            lblDemo.Dock = DockStyle.Fill;
            lblDemo.Margin = new Padding(0);
            lblDemo.Text = "PLAYER WAITING ROOM";
            lblDemo.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);
            lblDemo.ForeColor = Color.FromArgb(222, 207, 255);
            lblDemo.TextAlign = ContentAlignment.MiddleCenter;

            lblRoomStatus.Dock = DockStyle.Fill;
            lblRoomStatus.Margin = new Padding(0);
            lblRoomStatus.Text = "● Đang chờ";
            lblRoomStatus.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);
            lblRoomStatus.ForeColor = Color.FromArgb(137, 235, 165);
            lblRoomStatus.TextAlign = ContentAlignment.MiddleRight;

            layoutFooter.Controls.Add(lblPlayerCount, 0, 0);
            layoutFooter.Controls.Add(lblDemo, 1, 0);
            layoutFooter.Controls.Add(lblRoomStatus, 2, 0);

            // =========================
            // GHÉP CÁC KHU VỰC
            // =========================

            layoutRoot.Controls.Add(layoutHeader, 0, 0);
            layoutRoot.Controls.Add(layoutBody, 0, 1);
            layoutRoot.Controls.Add(layoutFooter, 0, 2);

            // =========================
            // FORM
            // =========================

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;

            BackColor = Color.FromArgb(70, 23, 143);
            ClientSize = new Size(1200, 720);
            MinimumSize = new Size(960, 640);

            Controls.Add(layoutRoot);

            Font = new Font("Segoe UI", 10F);
            Name = "FrmLobby";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Player Lobby";

            ResumeLayout(false);
        }
    }
}
