#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmHostLeaderboard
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            dgvLeaderboard = new DataGridView();
            pnlFooter = new Panel();
            btnClose = new Button();
            layoutRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // layoutRoot
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.ColumnCount = 1;
            layoutRoot.RowCount = 3;
            layoutRoot.BackColor = Color.FromArgb(244, 242, 248);
            layoutRoot.Padding = new Padding(20);
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));

            // pnlHeader
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.BackColor = Color.FromArgb(70, 23, 143);
            pnlHeader.Padding = new Padding(20, 12, 20, 12);
            pnlHeader.Margin = new Padding(0, 0, 0, 14);

            // lblTitle
            lblTitle.Name = "lblTitle";
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 42;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Text = "BẢNG XẾP HẠNG TRẬN ĐẤU";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // lblSubtitle
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.FromArgb(222, 207, 255);
            lblSubtitle.Text = "QuizLive";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            lblSubtitle.AutoEllipsis = true;

            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);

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
            dgvLeaderboard.ColumnHeadersHeight = 46;
            dgvLeaderboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLeaderboard.EnableHeadersVisualStyles = false;
            dgvLeaderboard.ReadOnly = true;
            dgvLeaderboard.RowHeadersVisible = false;
            dgvLeaderboard.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLeaderboard.MultiSelect = false;
            dgvLeaderboard.RowTemplate.Height = 44;
            dgvLeaderboard.GridColor = Color.FromArgb(230, 226, 240);

            dgvLeaderboard.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(93, 46, 168);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvLeaderboard.DefaultCellStyle.Font = new Font("Segoe UI", 11.5F);
            dgvLeaderboard.DefaultCellStyle.ForeColor = Color.FromArgb(35, 27, 49);
            dgvLeaderboard.DefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 220, 247);
            dgvLeaderboard.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 27, 49);

            // pnlFooter
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Margin = new Padding(0, 12, 0, 0);

            // btnClose
            btnClose.Name = "btnClose";
            btnClose.Dock = DockStyle.Right;
            btnClose.Width = 170;
            btnClose.BackColor = Color.FromArgb(70, 23, 143);
            btnClose.ForeColor = Color.White;
            btnClose.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Text = "Đóng";
            btnClose.Click += btnClose_Click;
            pnlFooter.Controls.Add(btnClose);

            layoutRoot.Controls.Add(pnlHeader, 0, 0);
            layoutRoot.Controls.Add(dgvLeaderboard, 0, 1);
            layoutRoot.Controls.Add(pnlFooter, 0, 2);

            // Form
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 242, 248);
            ClientSize = new Size(920, 620);
            Controls.Add(layoutRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(760, 520);
            Name = "FrmHostLeaderboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Bảng xếp hạng (Host)";

            pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).EndInit();
            pnlHeader.ResumeLayout(false);
            layoutRoot.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private TableLayoutPanel layoutRoot;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private DataGridView dgvLeaderboard;
        private Panel pnlFooter;
        private Button btnClose;
    }
}
