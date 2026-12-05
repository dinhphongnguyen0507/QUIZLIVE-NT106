#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmLobby
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            layoutRoot = new TableLayoutPanel();
            layoutHeader = new TableLayoutPanel();
            lblBrand = new Label();
            layoutPin = new TableLayoutPanel();
            lblPinCaption = new Label();
            lblRoomCode = new Label();
            lblJoinHint = new Label();
            btnCopyPin = new Button();
            layoutActions = new TableLayoutPanel();
            btnStart = new Button();
            btnExit = new Button();
            layoutBody = new TableLayoutPanel();
            lblLobbyTitle = new Label();
            lblWaiting = new Label();
            layoutRoster = new TableLayoutPanel();
            lblRosterTitle = new Label();
            flpPlayers = new FlowLayoutPanel();
            lblLobbyHint = new Label();
            layoutFooter = new TableLayoutPanel();
            lblPlayerCount = new Label();
            lblDemo = new Label();
            lblRoomStatus = new Label();
            layoutRoot.SuspendLayout();
            layoutHeader.SuspendLayout();
            layoutPin.SuspendLayout();
            layoutActions.SuspendLayout();
            layoutBody.SuspendLayout();
            layoutRoster.SuspendLayout();
            layoutFooter.SuspendLayout();
            SuspendLayout();

            // layoutRoot
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Margin = new Padding(0);
            layoutRoot.ColumnCount = 1;
            layoutRoot.RowCount = 3;
            layoutRoot.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutRoot.BackColor = Color.FromArgb(70, 23, 143);
            layoutRoot.Padding = new Padding(24, 18, 24, 18);
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            // layoutHeader
            layoutHeader.Name = "layoutHeader";
            layoutHeader.Dock = DockStyle.Fill;
            layoutHeader.Margin = new Padding(0);
            layoutHeader.ColumnCount = 3;
            layoutHeader.RowCount = 1;
            layoutHeader.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutHeader.BackColor = Color.FromArgb(54, 20, 113);
            layoutHeader.Padding = new Padding(12);
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            layoutHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // lblBrand
            lblBrand.Name = "lblBrand";
            lblBrand.Dock = DockStyle.Fill;
            lblBrand.Margin = new Padding(0);
            lblBrand.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Text = "QuizLive!";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            lblBrand.AutoEllipsis = true;
            // layoutPin
            layoutPin.Name = "layoutPin";
            layoutPin.Dock = DockStyle.Fill;
            layoutPin.Margin = new Padding(0);
            layoutPin.ColumnCount = 2;
            layoutPin.RowCount = 3;
            layoutPin.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutPin.BackColor = Color.White;
            layoutPin.Padding = new Padding(10, 3, 10, 3);
            layoutPin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76F));
            layoutPin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            layoutPin.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            layoutPin.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPin.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            // lblPinCaption
            lblPinCaption.Name = "lblPinCaption";
            lblPinCaption.Dock = DockStyle.Fill;
            lblPinCaption.Margin = new Padding(0);
            lblPinCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPinCaption.ForeColor = Color.FromArgb(70, 23, 143);
            lblPinCaption.Text = "GAME PIN  /  MÃ PHÒNG";
            lblPinCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblPinCaption.AutoEllipsis = true;
            // lblRoomCode
            lblRoomCode.Name = "lblRoomCode";
            lblRoomCode.Dock = DockStyle.Fill;
            lblRoomCode.Margin = new Padding(0);
            lblRoomCode.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblRoomCode.ForeColor = Color.FromArgb(35, 27, 49);
            lblRoomCode.Text = "815 493";
            lblRoomCode.TextAlign = ContentAlignment.MiddleLeft;
            lblRoomCode.AutoEllipsis = true;
            // lblJoinHint
            lblJoinHint.Name = "lblJoinHint";
            lblJoinHint.Dock = DockStyle.Fill;
            lblJoinHint.Margin = new Padding(0);
            lblJoinHint.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblJoinHint.ForeColor = Color.FromArgb(35, 27, 49);
            lblJoinHint.Text = "Nhập mã phòng trong QuizLive Client";
            lblJoinHint.TextAlign = ContentAlignment.MiddleLeft;
            lblJoinHint.AutoEllipsis = true;
            // btnCopyPin
            btnCopyPin.Name = "btnCopyPin";
            btnCopyPin.Dock = DockStyle.Fill;
            btnCopyPin.Margin = new Padding(4);
            btnCopyPin.BackColor = Color.FromArgb(244, 242, 248);
            btnCopyPin.ForeColor = Color.FromArgb(70, 23, 143);
            btnCopyPin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCopyPin.FlatStyle = FlatStyle.Flat;
            btnCopyPin.FlatAppearance.BorderSize = 0;
            btnCopyPin.UseVisualStyleBackColor = false;
            btnCopyPin.Cursor = Cursors.Hand;
            btnCopyPin.Text = "Sao chép";
            btnCopyPin.Click += btnCopyPin_Click;
            layoutPin.Controls.Add(lblPinCaption, 0, 0);
            layoutPin.SetColumnSpan(lblPinCaption, 2);
            layoutPin.Controls.Add(lblRoomCode, 0, 1);
            layoutPin.Controls.Add(btnCopyPin, 1, 1);
            layoutPin.Controls.Add(lblJoinHint, 0, 2);
            layoutPin.SetColumnSpan(lblJoinHint, 2);
            // layoutActions
            layoutActions.Name = "layoutActions";
            layoutActions.Dock = DockStyle.Fill;
            layoutActions.Margin = new Padding(0);
            layoutActions.ColumnCount = 1;
            layoutActions.RowCount = 2;
            layoutActions.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutActions.Padding = new Padding(12, 0, 0, 0);
            layoutActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            // btnStart
            btnStart.Name = "btnStart";
            btnStart.Dock = DockStyle.Fill;
            btnStart.Margin = new Padding(4);
            btnStart.BackColor = Color.FromArgb(38, 146, 74);
            btnStart.ForeColor = Color.White;
            btnStart.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Cursor = Cursors.Hand;
            btnStart.Text = "Bắt đầu  ▶";
            btnStart.Click += btnStart_Click;
            // btnExit
            btnExit.Name = "btnExit";
            btnExit.Dock = DockStyle.Fill;
            btnExit.Margin = new Padding(4);
            btnExit.BackColor = Color.FromArgb(42, 17, 88);
            btnExit.ForeColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Text = "Rời phòng";
            btnExit.Click += btnExit_Click;
            layoutActions.Controls.Add(btnStart, 0, 0);
            layoutActions.Controls.Add(btnExit, 0, 1);
            layoutHeader.Controls.Add(lblBrand, 0, 0);
            layoutHeader.Controls.Add(layoutPin, 1, 0);
            layoutHeader.Controls.Add(layoutActions, 2, 0);
            // layoutBody
            layoutBody.Name = "layoutBody";
            layoutBody.Dock = DockStyle.Fill;
            layoutBody.Margin = new Padding(0);
            layoutBody.ColumnCount = 1;
            layoutBody.RowCount = 4;
            layoutBody.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutBody.BackColor = Color.FromArgb(70, 23, 143);
            layoutBody.Padding = new Padding(18, 12, 18, 8);
            layoutBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            layoutBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layoutBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            // lblLobbyTitle
            lblLobbyTitle.Name = "lblLobbyTitle";
            lblLobbyTitle.Dock = DockStyle.Fill;
            lblLobbyTitle.Margin = new Padding(0);
            lblLobbyTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblLobbyTitle.ForeColor = Color.White;
            lblLobbyTitle.Text = "Sẵn sàng chơi chưa?";
            lblLobbyTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblLobbyTitle.AutoEllipsis = true;
            // lblWaiting
            lblWaiting.Name = "lblWaiting";
            lblWaiting.Dock = DockStyle.Fill;
            lblWaiting.Margin = new Padding(0);
            lblWaiting.Font = new Font("Segoe UI", 14F, FontStyle.Regular);
            lblWaiting.ForeColor = Color.FromArgb(222, 207, 255);
            lblWaiting.Text = "Đang chờ người chơi tham gia phòng...";
            lblWaiting.TextAlign = ContentAlignment.MiddleCenter;
            lblWaiting.AutoEllipsis = true;
            // layoutRoster
            layoutRoster.Name = "layoutRoster";
            layoutRoster.Dock = DockStyle.Fill;
            layoutRoster.Margin = new Padding(0);
            layoutRoster.ColumnCount = 1;
            layoutRoster.RowCount = 2;
            layoutRoster.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutRoster.BackColor = Color.FromArgb(54, 20, 113);
            layoutRoster.Padding = new Padding(18, 8, 18, 12);
            layoutRoster.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoster.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutRoster.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // lblRosterTitle
            lblRosterTitle.Name = "lblRosterTitle";
            lblRosterTitle.Dock = DockStyle.Fill;
            lblRosterTitle.Margin = new Padding(0);
            lblRosterTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRosterTitle.ForeColor = Color.FromArgb(222, 207, 255);
            lblRosterTitle.Text = "NGƯỜI CHƠI TRONG PHÒNG";
            lblRosterTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblRosterTitle.AutoEllipsis = true;
            // flpPlayers
            flpPlayers.Name = "flpPlayers";
            flpPlayers.Dock = DockStyle.Fill;
            flpPlayers.BackColor = Color.FromArgb(42, 17, 88);
            flpPlayers.AutoScroll = true;
            flpPlayers.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            flpPlayers.WrapContents = true;
            flpPlayers.FlowDirection = FlowDirection.LeftToRight;
            flpPlayers.Padding = new Padding(12);
            flpPlayers.Margin = new Padding(0);
            layoutRoster.Controls.Add(lblRosterTitle, 0, 0);
            layoutRoster.Controls.Add(flpPlayers, 0, 1);
            // lblLobbyHint
            lblLobbyHint.Name = "lblLobbyHint";
            lblLobbyHint.Dock = DockStyle.Fill;
            lblLobbyHint.Margin = new Padding(0);
            lblLobbyHint.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblLobbyHint.ForeColor = Color.FromArgb(222, 207, 255);
            lblLobbyHint.Text = "Chia sẻ mã PIN để bạn bè có thể tham gia.";
            lblLobbyHint.TextAlign = ContentAlignment.MiddleCenter;
            lblLobbyHint.AutoEllipsis = true;
            layoutBody.Controls.Add(lblLobbyTitle, 0, 0);
            layoutBody.Controls.Add(lblWaiting, 0, 1);
            layoutBody.Controls.Add(layoutRoster, 0, 2);
            layoutBody.Controls.Add(lblLobbyHint, 0, 3);
            // layoutFooter
            layoutFooter.Name = "layoutFooter";
            layoutFooter.Dock = DockStyle.Fill;
            layoutFooter.Margin = new Padding(0);
            layoutFooter.ColumnCount = 3;
            layoutFooter.RowCount = 1;
            layoutFooter.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutFooter.BackColor = Color.FromArgb(42, 17, 88);
            layoutFooter.Padding = new Padding(16, 0, 16, 0);
            layoutFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layoutFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            layoutFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // lblPlayerCount
            lblPlayerCount.Name = "lblPlayerCount";
            lblPlayerCount.Dock = DockStyle.Fill;
            lblPlayerCount.Margin = new Padding(0);
            lblPlayerCount.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblPlayerCount.ForeColor = Color.White;
            lblPlayerCount.Text = "0 người chơi";
            lblPlayerCount.TextAlign = ContentAlignment.MiddleLeft;
            lblPlayerCount.AutoEllipsis = true;
            // lblDemo
            lblDemo.Name = "lblDemo";
            lblDemo.Dock = DockStyle.Fill;
            lblDemo.Margin = new Padding(0);
            lblDemo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDemo.ForeColor = Color.FromArgb(222, 207, 255);
            lblDemo.Text = "DEMO OFFLINE  •  HOST";
            lblDemo.TextAlign = ContentAlignment.MiddleCenter;
            lblDemo.AutoEllipsis = true;
            // lblRoomStatus
            lblRoomStatus.Name = "lblRoomStatus";
            lblRoomStatus.Dock = DockStyle.Fill;
            lblRoomStatus.Margin = new Padding(0);
            lblRoomStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRoomStatus.ForeColor = Color.FromArgb(137, 235, 165);
            lblRoomStatus.Text = "●  Đang mở phòng";
            lblRoomStatus.TextAlign = ContentAlignment.MiddleRight;
            lblRoomStatus.AutoEllipsis = true;
            layoutFooter.Controls.Add(lblPlayerCount, 0, 0);
            layoutFooter.Controls.Add(lblDemo, 1, 0);
            layoutFooter.Controls.Add(lblRoomStatus, 2, 0);
            layoutRoot.Controls.Add(layoutHeader, 0, 0);
            layoutRoot.Controls.Add(layoutBody, 0, 1);
            layoutRoot.Controls.Add(layoutFooter, 0, 2);

            // Form
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(70, 23, 143);
            ClientSize = new Size(1200, 720);
            Controls.Add(layoutRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(960, 640);
            Name = "FrmLobby";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Lobby";
            layoutFooter.ResumeLayout(false);
            layoutRoster.ResumeLayout(false);
            layoutBody.ResumeLayout(false);
            layoutActions.ResumeLayout(false);
            layoutPin.ResumeLayout(false);
            layoutHeader.ResumeLayout(false);
            layoutRoot.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private TableLayoutPanel layoutRoot;
        private TableLayoutPanel layoutHeader;
        private Label lblBrand;
        private TableLayoutPanel layoutPin;
        private Label lblPinCaption;
        private Label lblRoomCode;
        private Label lblJoinHint;
        private Button btnCopyPin;
        private TableLayoutPanel layoutActions;
        private Button btnStart;
        private Button btnExit;
        private TableLayoutPanel layoutBody;
        private Label lblLobbyTitle;
        private Label lblWaiting;
        private TableLayoutPanel layoutRoster;
        private Label lblRosterTitle;
        private FlowLayoutPanel flpPlayers;
        private Label lblLobbyHint;
        private TableLayoutPanel layoutFooter;
        private Label lblPlayerCount;
        private Label lblDemo;
        private Label lblRoomStatus;
    }
}
