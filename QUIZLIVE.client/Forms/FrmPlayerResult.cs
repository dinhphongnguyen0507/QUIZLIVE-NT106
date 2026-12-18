using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmPlayerResult : Form
    {
        public FrmPlayerResult()
            : this("Player", null, new List<PlayerResult>())
        {
        }

        public FrmPlayerResult(
            string playerName,
            PlayerResult? personalResult,
            List<PlayerResult> allResults)
        {
            InitializeComponent();

            string cleanName = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName.Trim();
            lblPlayerName.Text = $"Người chơi: {cleanName}";

            if (personalResult != null)
            {
                lblRank.Text = $"HẠNG #{personalResult.Rank}";
                lblRank.ForeColor = personalResult.Rank == 1
                    ? Color.FromArgb(204, 136, 0)
                    : Color.FromArgb(70, 23, 143);
                lblScore.Text = $"{personalResult.TotalScore:N0} điểm";
            }
            else
            {
                lblRank.Text = "Chưa có hạng";
                lblRank.ForeColor = Color.FromArgb(70, 23, 143);
                lblScore.Text = "0 điểm";
            }

            SetupColumns();
            LoadResults(allResults ?? new List<PlayerResult>(), cleanName);

            Shown += (s, e) =>
            {
                dgvLeaderboard.ClearSelection();
                dgvLeaderboard.CurrentCell = null;
                SoundEffectService.PlayVictoryFanfare();
            };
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
            colRank.DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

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
            colTotalScore.DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            dgvLeaderboard.Columns.Add(colRank);
            dgvLeaderboard.Columns.Add(colPlayerName);
            dgvLeaderboard.Columns.Add(colTotalScore);
        }

        private void LoadResults(List<PlayerResult> results, string currentPlayerName)
        {
            dgvLeaderboard.Rows.Clear();

            foreach (PlayerResult item in results)
            {
                bool isCurrentPlayer = string.Equals(
                    item.PlayerName.Trim(),
                    currentPlayerName,
                    StringComparison.OrdinalIgnoreCase);

                string displayName = isCurrentPlayer
                    ? $"{item.PlayerName} (Bạn)"
                    : item.PlayerName;

                int rowIndex = dgvLeaderboard.Rows.Add(
                    $"#{item.Rank}",
                    displayName,
                    item.TotalScore.ToString("N0"));

                if (isCurrentPlayer)
                {
                    DataGridViewRow row = dgvLeaderboard.Rows[rowIndex];
                    row.DefaultCellStyle.BackColor = Color.FromArgb(236, 228, 255);
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }
            }
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
