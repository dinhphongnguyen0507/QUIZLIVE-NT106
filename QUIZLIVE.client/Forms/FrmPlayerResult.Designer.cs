#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmPlayerResult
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
            layoutRoot = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblBrand = new Label();
            lblHeaderTitle = new Label();
            pnlPersonalCard = new Panel();
            lblPlayerName = new Label();
            lblRank = new Label();
            lblScore = new Label();
            lblLeaderboardCaption = new Label();
            dgvLeaderboard = new DataGridView();
            pnlFooter = new Panel();
            btnExit = new Button();
            layoutRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlPersonalCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // layoutRoot
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.ColumnCount = 1;
            layoutRoot.RowCount = 5;
            layoutRoot.BackColor = Color.FromArgb(244, 242, 248);
            layoutRoot.Padding = new Padding(20);
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 146F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));

            // pnlHeader
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.BackColor = Color.FromArgb(70, 23, 143);
            pnlHeader.Padding = new Padding(16, 0, 16, 0);
            pnlHeader.Margin = new Padding(0, 0, 0, 12);

            // lblBrand
            lblBrand.Name = "lblBrand";
            lblBrand.Dock = DockStyle.Left;
            lblBrand.Width = 170;
            lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Text = "QuizLive!";
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;

            // lblHeaderTitle
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Dock = DockStyle.Fill;
            lblHeaderTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(222, 207, 255);
            lblHeaderTitle.Text = "KẾT QUẢ TRẬN ĐẤU";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleRight;

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblBrand);

            // pnlPersonalCard
            pnlPersonalCard.Name = "pnlPersonalCard";
            pnlPersonalCard.Dock = DockStyle.Fill;
            pnlPersonalCard.BackColor = Color.White;
            pnlPersonalCard.Padding = new Padding(20, 12, 20, 12);
            pnlPersonalCard.Margin = new Padding(0, 0, 0, 10);

            // lblPlayerName
            lblPlayerName.Name = "lblPlayerName";
            lblPlayerName.Dock = DockStyle.Top;
            lblPlayerName.Height = 30;
            lblPlayerName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPlayerName.ForeColor = Color.FromArgb(95, 90, 115);
            lblPlayerName.Text = "Người chơi: Player";
            lblPlayerName.TextAlign = ContentAlignment.MiddleCenter;

            // lblRank
            lblRank.Name = "lblRank";
            lblRank.Dock = DockStyle.Top;
            lblRank.Height = 52;
            lblRank.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblRank.ForeColor = Color.FromArgb(70, 23, 143);
            lblRank.Text = "HẠNG #1";
            lblRank.TextAlign = ContentAlignment.MiddleCenter;

            // lblScore
            lblScore.Name = "lblScore";
            lblScore.Dock = DockStyle.Fill;
            lblScore.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblScore.ForeColor = Color.FromArgb(38, 135, 14);
            lblScore.Text = "0 điểm";
            lblScore.TextAlign = ContentAlignment.MiddleCenter;

            pnlPersonalCard.Controls.Add(lblScore);
            pnlPersonalCard.Controls.Add(lblRank);
            pnlPersonalCard.Controls.Add(lblPlayerName);

            // lblLeaderboardCaption
            lblLeaderboardCaption.Name = "lblLeaderboardCaption";
            lblLeaderboardCaption.Dock = DockStyle.Fill;
            lblLeaderboardCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLeaderboardCaption.ForeColor = Color.FromArgb(70, 23, 143);
            lblLeaderboardCaption.Text = "BẢNG XẾP HẠNG PHÒNG";
            lblLeaderboardCaption.TextAlign = ContentAlignment.MiddleLeft;

            // dgvLeaderboard
            dgvLeaderboard.Name = "dgvLeaderboard";
            dgvLeaderboard.Dock = DockStyle.Fill;
            dgvLeaderboard.BackgroundColor = Color.White;
            dgvLeaderboard.BorderStyle = BorderStyle.None;
            dgvLeaderboard.AllowUserToAddRows = false;
            dgvLeaderboard.AllowUserToDeleteRows = false;
            dgvLeaderboard.AllowUserToResizeRows = false;
            dgvLeaderboard.AutoGenerateColumns = false;
            dgvLeaderboard.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLeaderboard.ColumnHeadersHeight = 40;
            dgvLeaderboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLeaderboard.EnableHeadersVisualStyles = false;
            dgvLeaderboard.ReadOnly = true;
            dgvLeaderboard.RowHeadersVisible = false;
            dgvLeaderboard.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLeaderboard.MultiSelect = false;
            dgvLeaderboard.RowTemplate.Height = 38;
            dgvLeaderboard.GridColor = Color.FromArgb(230, 226, 240);

            dgvLeaderboard.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(93, 46, 168);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(93, 46, 168);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            dgvLeaderboard.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dgvLeaderboard.DefaultCellStyle.ForeColor = Color.FromArgb(35, 27, 49);
            dgvLeaderboard.DefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 220, 247);
            dgvLeaderboard.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 27, 49);

            // pnlFooter
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Margin = new Padding(0, 12, 0, 0);

            // btnExit
            btnExit.Name = "btnExit";
            btnExit.Dock = DockStyle.Right;
            btnExit.Width = 240;
            btnExit.BackColor = Color.FromArgb(70, 23, 143);
            btnExit.ForeColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Text = "Rời kết quả && Quay lại";
            btnExit.Click += btnExit_Click;
            pnlFooter.Controls.Add(btnExit);

            layoutRoot.Controls.Add(pnlHeader, 0, 0);
            layoutRoot.Controls.Add(pnlPersonalCard, 0, 1);
            layoutRoot.Controls.Add(lblLeaderboardCaption, 0, 2);
            layoutRoot.Controls.Add(dgvLeaderboard, 0, 3);
            layoutRoot.Controls.Add(pnlFooter, 0, 4);

            // Form
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 242, 248);
            ClientSize = new Size(920, 660);
            Controls.Add(layoutRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(760, 560);
            Name = "FrmPlayerResult";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Kết quả của bạn";

            pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).EndInit();
            pnlPersonalCard.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            layoutRoot.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private TableLayoutPanel layoutRoot;
        private Panel pnlHeader;
        private Label lblBrand;
        private Label lblHeaderTitle;
        private Panel pnlPersonalCard;
        private Label lblPlayerName;
        private Label lblRank;
        private Label lblScore;
        private Label lblLeaderboardCaption;
        private DataGridView dgvLeaderboard;
        private Panel pnlFooter;
        private Button btnExit;
    }
}
