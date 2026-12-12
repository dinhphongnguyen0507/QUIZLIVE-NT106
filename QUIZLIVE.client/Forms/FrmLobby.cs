using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmLobby : Form
    {
        private string _roomCode = "------";
        private string _playerName = "";

        public FrmLobby() : this("Player", "------")
        {
        }

        public FrmLobby(string playerName, string roomCode)
        {
            InitializeComponent();

            _playerName = playerName.Trim();

            SetRoomCode(roomCode);
            SetPlayers(Array.Empty<string>());
            lblLobbyTitle.Text = "THÔNG TIN PHÒNG";
            lblLobbyHint.Text = $"Xin chào {_playerName}!";
            lblWaiting.Text = "Chưa xác nhận phòng với Server.";
        }
        public void SetRoomCode(string roomCode)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(roomCode);
            _roomCode = roomCode.Trim();
            lblRoomCode.Text = _roomCode.Length == 6
                ? _roomCode.Insert(3, " ")
                : _roomCode;
        }
        public void SetPlayers(IEnumerable<string> players)
        {
            ArgumentNullException.ThrowIfNull(players);
            flpPlayers.SuspendLayout();
            try
            {
                
                while (flpPlayers.Controls.Count > 0)
                    flpPlayers.Controls[0].Dispose();

                int count = 0;
                foreach (string player in players)
                {
                    if (string.IsNullOrWhiteSpace(player))
                        continue;

                    count++;
                   
                    Label card = new Label
                    {
                        Text = $"{count:00}   {player.Trim()}",
                        TextAlign = ContentAlignment.MiddleLeft,
                        Padding = new Padding(LogicalToDeviceUnits(12), 0, 0, 0),
                        Size = new Size(LogicalToDeviceUnits(182), LogicalToDeviceUnits(58)),
                        Margin = new Padding(LogicalToDeviceUnits(6)),
                        BackColor = Color.FromArgb(83, 38, 153),
                        ForeColor = Color.White,
                        AutoEllipsis = true,
                        AccessibleName = player.Trim()
                    };
                    flpPlayers.Controls.Add(card);
                }

                lblPlayerCount.Text = $"{count} người chơi";

                lblWaiting.Text = count == 0
                    ? "Đang chờ những người chơi khác..."
                    : "Bạn đã ở trong phòng. Vui lòng chờ Host!";
            }
            finally
            {
                flpPlayers.ResumeLayout();
            }
        }

        private void btnCopyPin_Click(object? sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(_roomCode);
                MessageBox.Show(this, "Đã sao chép mã phòng!", "QuizLive");
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(this, "Không thể sao chép. Vui lòng thử lại.", "QuizLive");
            }
        }

        

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
