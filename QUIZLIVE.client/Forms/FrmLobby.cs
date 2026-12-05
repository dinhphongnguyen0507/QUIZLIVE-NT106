using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmLobby : Form
    {
        private string _roomCode = "815493";

        public FrmLobby()
        {
            InitializeComponent();
            SetRoomCode(_roomCode);

            // Dữ liệu giả để xem giao diện, chưa kết nối Server.
            SetPlayers(new[]
            {
                "Terry", "Luke", "Lilly", "Aylin", "Alaiya",
                "Alexa", "Darwin", "Freya", "Keira"
            });
        }

        // Sau này thay PIN demo bằng mã phòng do Server trả về.
        public void SetRoomCode(string roomCode)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(roomCode);
            _roomCode = roomCode.Trim();
            lblRoomCode.Text = _roomCode.Length == 6
                ? _roomCode.Insert(3, " ")
                : _roomCode;
        }

        // Gọi trên UI thread khi Server gửi danh sách người chơi mới.
        public void SetPlayers(IEnumerable<string> players)
        {
            ArgumentNullException.ThrowIfNull(players);
            flpPlayers.SuspendLayout();
            try
            {
                // Dispose các control cũ để tránh tích lũy tài nguyên GDI.
                while (flpPlayers.Controls.Count > 0)
                    flpPlayers.Controls[0].Dispose();

                int count = 0;
                foreach (string player in players)
                {
                    if (string.IsNullOrWhiteSpace(player))
                        continue;

                    count++;
                    // Kích thước card được scale theo DPI của màn hình.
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
                    ? "Đang chờ người chơi tham gia phòng..."
                    : "Người chơi đã tham gia. Host có thể bắt đầu!";
                btnStart.Enabled = count > 0;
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

        private void btnStart_Click(object? sender, EventArgs e)
        {
            // Demo: Host mở form trình chiếu câu hỏi ngay trên máy này.
            using FrmPlayGame game = new FrmPlayGame();
            Hide();
            try
            {
                game.ShowDialog();
            }
            finally
            {
                if (!IsDisposed)
                    Show();
            }
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
