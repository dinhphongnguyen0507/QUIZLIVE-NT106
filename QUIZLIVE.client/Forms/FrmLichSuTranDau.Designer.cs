#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmLichSuTranDau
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
            pnlHeaderTitles = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlHeaderActions = new Panel();
            btnRefresh = new Button();
            pnlBody = new Panel();
            dgvHistory = new DataGridView();
            lblEmpty = new Label();

            layoutRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlHeaderTitles.SuspendLayout();
            pnlHeaderActions.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();

            // layoutRoot
            layoutRoot.BackColor = Color.FromArgb(244, 242, 248);
            layoutRoot.ColumnCount = 1;
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoot.Controls.Add(pnlHeader, 0, 0);
            layoutRoot.Controls.Add(pnlBody, 0, 1);
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Padding = new Padding(18);
            layoutRoot.RowCount = 2;
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(70, 23, 143);
            pnlHeader.Controls.Add(pnlHeaderTitles);
            pnlHeader.Controls.Add(pnlHeaderActions);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Margin = new Padding(0, 0, 0, 14);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(18, 10, 18, 10);

            // pnlHeaderTitles
            pnlHeaderTitles.Dock = DockStyle.Fill;
            pnlHeaderTitles.Name = "pnlHeaderTitles";
            pnlHeaderTitles.Controls.Add(lblSubtitle);
            pnlHeaderTitles.Controls.Add(lblTitle);

            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Height = 32;
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "LỊCH SỬ TRẬN ĐẤU";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.FromArgb(222, 207, 255);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Chọn Xem BXH hoặc nhấp đúp một trận để xem lại bảng xếp hạng chi tiết";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            lblSubtitle.AutoEllipsis = true;

            // pnlHeaderActions
            pnlHeaderActions.Dock = DockStyle.Right;
            pnlHeaderActions.Name = "pnlHeaderActions";
            pnlHeaderActions.Padding = new Padding(12, 10, 0, 10);
            pnlHeaderActions.Width = 136;
            pnlHeaderActions.Controls.Add(btnRefresh);

            btnRefresh.BackColor = Color.FromArgb(107, 56, 196);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Dock = DockStyle.Fill;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(182, 148, 245);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(124, 72, 214);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Name = "btnRefresh";
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Làm mới";
            btnRefresh.Click += btnRefresh_Click;

            // pnlBody
            pnlBody.BackColor = Color.White;
            pnlBody.Controls.Add(lblEmpty);
            pnlBody.Controls.Add(dgvHistory);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Name = "pnlBody";

            // dgvHistory
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AllowUserToResizeRows = false;
            dgvHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 252);
            dgvHistory.AutoGenerateColumns = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(93, 46, 168);
            dgvHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHistory.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(93, 46, 168);
            dgvHistory.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvHistory.ColumnHeadersHeight = 44;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHistory.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
            dgvHistory.DefaultCellStyle.ForeColor = Color.FromArgb(35, 27, 49);
            dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 220, 247);
            dgvHistory.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 27, 49);
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.GridColor = Color.FromArgb(230, 226, 240);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowTemplate.Height = 44;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.TabIndex = 0;
            dgvHistory.CellContentClick += dgvHistory_CellContentClick;
            dgvHistory.CellDoubleClick += dgvHistory_CellDoubleClick;

            // lblEmpty
            lblEmpty.BackColor = Color.White;
            lblEmpty.Dock = DockStyle.Fill;
            lblEmpty.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmpty.ForeColor = Color.FromArgb(115, 102, 138);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.Text = "Chưa có trận đấu nào hoàn thành.";
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            lblEmpty.Visible = false;

            // FrmLichSuTranDau
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 242, 248);
            ClientSize = new Size(980, 560);
            Controls.Add(layoutRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(800, 460);
            Name = "FrmLichSuTranDau";
            StartPosition = FormStartPosition.CenterParent;
            Text = "QuizLive - Lịch sử trận đấu";

            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            pnlBody.ResumeLayout(false);
            pnlHeaderActions.ResumeLayout(false);
            pnlHeaderTitles.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            layoutRoot.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private TableLayoutPanel layoutRoot;
        private Panel pnlHeader;
        private Panel pnlHeaderTitles;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlHeaderActions;
        private Button btnRefresh;
        private Panel pnlBody;
        private DataGridView dgvHistory;
        private Label lblEmpty;
    }
}
