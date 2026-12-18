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
            dgvLeaderboard = new DataGridView();
            btnSoundToggle = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).BeginInit();
            SuspendLayout();

            // dgvLeaderboard
            dgvLeaderboard.Name = "dgvLeaderboard";
            dgvLeaderboard.Dock = DockStyle.None;
            dgvLeaderboard.Anchor = AnchorStyles.None;
            dgvLeaderboard.Location = new Point(78, 263);
            dgvLeaderboard.Size = new Size(868, 224);
            dgvLeaderboard.BackgroundColor = Color.FromArgb(70, 17, 161);
            dgvLeaderboard.BorderStyle = BorderStyle.None;
            dgvLeaderboard.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLeaderboard.GridColor = Color.FromArgb(98, 30, 198);
            dgvLeaderboard.AllowUserToAddRows = false;
            dgvLeaderboard.AllowUserToDeleteRows = false;
            dgvLeaderboard.AllowUserToResizeRows = false;
            dgvLeaderboard.AllowUserToResizeColumns = false;
            dgvLeaderboard.AutoGenerateColumns = false;
            dgvLeaderboard.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLeaderboard.ReadOnly = true;
            dgvLeaderboard.RowHeadersVisible = false;
            dgvLeaderboard.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLeaderboard.MultiSelect = false;
            dgvLeaderboard.EnableHeadersVisualStyles = false;
            dgvLeaderboard.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvLeaderboard.ColumnHeadersHeight = 36;
            dgvLeaderboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvLeaderboard.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(54, 12, 130);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(255, 224, 102);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(54, 12, 130);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(255, 224, 102);

            dgvLeaderboard.DefaultCellStyle.BackColor = Color.FromArgb(70, 17, 161);
            dgvLeaderboard.DefaultCellStyle.ForeColor = Color.White;
            dgvLeaderboard.DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvLeaderboard.DefaultCellStyle.SelectionBackColor = Color.FromArgb(108, 40, 212);
            dgvLeaderboard.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvLeaderboard.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(79, 21, 176);
            dgvLeaderboard.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
            dgvLeaderboard.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(108, 40, 212);
            dgvLeaderboard.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            dgvLeaderboard.RowTemplate.Height = 36;

            // btnSoundToggle
            btnSoundToggle.Name = "btnSoundToggle";
            btnSoundToggle.Text = "Âm thanh: BẬT";
            btnSoundToggle.Location = new Point(676, 518);
            btnSoundToggle.Size = new Size(138, 38);
            btnSoundToggle.BackColor = Color.FromArgb(68, 18, 148);
            btnSoundToggle.ForeColor = Color.White;
            btnSoundToggle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSoundToggle.FlatStyle = FlatStyle.Flat;
            btnSoundToggle.FlatAppearance.BorderColor = Color.FromArgb(198, 152, 255);
            btnSoundToggle.FlatAppearance.BorderSize = 1;
            btnSoundToggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 42, 198);
            btnSoundToggle.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 12, 130);
            btnSoundToggle.Cursor = Cursors.Hand;

            // btnClose
            btnClose.Name = "btnClose";
            btnClose.Text = "Đóng";
            btnClose.Location = new Point(824, 518);
            btnClose.Size = new Size(124, 38);
            btnClose.BackColor = Color.FromArgb(88, 24, 178);
            btnClose.ForeColor = Color.White;
            btnClose.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(255, 212, 59);
            btnClose.FlatAppearance.BorderSize = 2;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(124, 52, 218);
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(68, 16, 146);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += btnClose_Click;

            // FrmHostLeaderboard
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(46, 12, 118);
            ClientSize = new Size(1024, 576);
            MinimumSize = new Size(880, 520);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FrmHostLeaderboard";
            Text = "QuizLive - Bảng xếp hạng (Host)";
            Controls.Add(dgvLeaderboard);
            Controls.Add(btnSoundToggle);
            Controls.Add(btnClose);

            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).EndInit();
            ResumeLayout(false);
        }
        #endregion

        private DataGridView dgvLeaderboard;
        private Button btnSoundToggle;
        private Button btnClose;
    }
}
