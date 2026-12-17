#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmDanhSachPhong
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
            layoutRoot = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            dgvDanhSachPhong = new DataGridView();

            layoutRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhong).BeginInit();
            SuspendLayout();

            //
            // layoutRoot
            //
            layoutRoot.BackColor = Color.FromArgb(244, 242, 248);
            layoutRoot.ColumnCount = 1;
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoot.Controls.Add(pnlHeader, 0, 0);
            layoutRoot.Controls.Add(dgvDanhSachPhong, 0, 1);
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Padding = new Padding(18);
            layoutRoot.RowCount = 2;
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.FromArgb(70, 23, 143);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Margin = new Padding(0, 0, 0, 14);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(18, 10, 18, 10);

            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Height = 32;
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "DANH SÁCH BỘ CÂU HỎI";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.FromArgb(222, 207, 255);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Chọn Bắt đầu để tạo phòng nhận mã PIN hoặc Manage để chỉnh sửa câu hỏi";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            lblSubtitle.AutoEllipsis = true;

            //
            // dgvDanhSachPhong
            //
            dgvDanhSachPhong.AllowUserToAddRows = false;
            dgvDanhSachPhong.AllowUserToDeleteRows = false;
            dgvDanhSachPhong.AllowUserToResizeRows = false;
            dgvDanhSachPhong.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 252);
            dgvDanhSachPhong.BackgroundColor = Color.White;
            dgvDanhSachPhong.BorderStyle = BorderStyle.None;
            dgvDanhSachPhong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(93, 46, 168);
            dgvDanhSachPhong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvDanhSachPhong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDanhSachPhong.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(93, 46, 168);
            dgvDanhSachPhong.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvDanhSachPhong.ColumnHeadersHeight = 44;
            dgvDanhSachPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDanhSachPhong.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
            dgvDanhSachPhong.DefaultCellStyle.ForeColor = Color.FromArgb(35, 27, 49);
            dgvDanhSachPhong.DefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 220, 247);
            dgvDanhSachPhong.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 27, 49);
            dgvDanhSachPhong.Dock = DockStyle.Fill;
            dgvDanhSachPhong.EnableHeadersVisualStyles = false;
            dgvDanhSachPhong.GridColor = Color.FromArgb(230, 226, 240);
            dgvDanhSachPhong.Margin = new Padding(0);
            dgvDanhSachPhong.Name = "dgvDanhSachPhong";
            dgvDanhSachPhong.RowTemplate.Height = 44;
            dgvDanhSachPhong.TabIndex = 0;
            dgvDanhSachPhong.CellContentClick += dgvDanhSachPhong_CellContentClick;

            //
            // FrmDanhSachPhong
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 242, 248);
            ClientSize = new Size(940, 560);
            Controls.Add(layoutRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(760, 440);
            Name = "FrmDanhSachPhong";
            StartPosition = FormStartPosition.CenterParent;
            Text = "QuizLive - Danh sách bộ câu hỏi";
            Load += FrmDanhSachPhong_Load;

            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhong).EndInit();
            pnlHeader.ResumeLayout(false);
            layoutRoot.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layoutRoot;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private DataGridView dgvDanhSachPhong;
    }
}
