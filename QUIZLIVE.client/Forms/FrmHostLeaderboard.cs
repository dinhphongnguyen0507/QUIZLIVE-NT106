using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmHostLeaderboard : Form
    {
        public FrmHostLeaderboard()
            : this("Bộ câu hỏi", "------", new List<PlayerResult>())
        {
        }

        public FrmHostLeaderboard(
            string quizTitle,
            string roomPin,
            List<PlayerResult> results)
        {
            InitializeComponent();

            List<PlayerResult> list = results ?? new List<PlayerResult>();
            string title = string.IsNullOrWhiteSpace(quizTitle) ? "Bộ câu hỏi" : quizTitle.Trim();
            string pin = string.IsNullOrWhiteSpace(roomPin) ? "------" : roomPin.Trim();

            lblSubtitle.Text = $"{title}  •  PIN: {pin}  •  {list.Count} người chơi";

            SetupColumns();
            LoadResults(list);
        }

        private void SetupColumns()
        {
            dgvLeaderboard.Columns.Clear();

            var colRank = new DataGridViewTextBoxColumn
            {
                Name = "colRank",
                HeaderText = "Hạng",
                FillWeight = 22
            };
            colRank.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colRank.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            var colPlayerName = new DataGridViewTextBoxColumn
            {
                Name = "colPlayerName",
                HeaderText = "Người chơi",
                FillWeight = 50
            };
            colPlayerName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colPlayerName.DefaultCellStyle.Padding = new Padding(12, 0, 0, 0);

            var colTotalScore = new DataGridViewTextBoxColumn
            {
                Name = "colTotalScore",
                HeaderText = "Tổng điểm",
                FillWeight = 28
            };
            colTotalScore.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTotalScore.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            dgvLeaderboard.Columns.Add(colRank);
            dgvLeaderboard.Columns.Add(colPlayerName);
            dgvLeaderboard.Columns.Add(colTotalScore);
        }

        private void LoadResults(List<PlayerResult> results)
        {
            dgvLeaderboard.Rows.Clear();

            foreach (PlayerResult item in results)
            {
                int rowIndex = dgvLeaderboard.Rows.Add(
                    $"#{item.Rank}",
                    item.PlayerName,
                    item.TotalScore.ToString("N0"));

                DataGridViewRow row = dgvLeaderboard.Rows[rowIndex];
                if (item.Rank == 1)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 246, 214);
                }
                else if (item.Rank == 2)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(238, 242, 247);
                }
                else if (item.Rank == 3)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(252, 238, 227);
                }
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
