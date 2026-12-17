
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.BoCauHoi;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmHostWaitingRoom : Form
    {
        private string _maPin;
        private readonly string _tenBoCauHoi = "";
        private int _quizSetId;
        private int _roomId;
        private readonly ClientNetworkService? _networkService;
        private readonly List<string> _danhSachPlayer = new();
        private bool _hasLiveLeaderboard;
        private bool _leaderboardShown;

        public FrmHostWaitingRoom()
            : this("Bộ câu hỏi", "------")
        {
        }

        public FrmHostWaitingRoom(
            string tenBoCauHoi,
            string maPin = "------")
        {
            InitializeComponent();

            _tenBoCauHoi = tenBoCauHoi;
            _maPin = maPin;

            lblTenBoCauHoi.Text = tenBoCauHoi;
            lblPin.Text = maPin;

            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;

            KeyPreview = true;

            btnClose.Click += (s, e) => Close();
            btnCopyPin.Click += BtnCopyPin_Click;
            btnStart.Click += BtnStart_Click;

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    Close();
            };
        }
        public FrmHostWaitingRoom(BoCauHoiQuiz boCauHoi) : this(boCauHoi.RoomName, "------")
        {
            _quizSetId = boCauHoi.QuizId;
        }

        public FrmHostWaitingRoom(
            BoCauHoiQuiz boCauHoi,
            ClientNetworkService? networkService,
            int roomId) : this(boCauHoi)
        {
            _networkService = networkService;
            _roomId = roomId;

            if (_networkService != null)
            {
                _networkService.MessageReceived += NetworkService_MessageReceived;
            }
        }

        private void NetworkService_MessageReceived(NetworkMessage message)
        {
            if (message.Type == MessageTypes.RoomPlayersUpdated)
            {
                RoomPlayersUpdatedMessage? data =
                    ProtocolJson.ReadData<RoomPlayersUpdatedMessage>(message.Data);

                if (data == null)
                    return;

                if (_roomId > 0 && data.RoomId != _roomId)
                    return;

                if (_hasLiveLeaderboard)
                    return;

                SetPlayers(data.Players);
                return;
            }

            if (message.Type == MessageTypes.LeaderboardUpdated)
            {
                GameResultsMessage? data =
                    ProtocolJson.ReadData<GameResultsMessage>(message.Data);

                if (data == null)
                    return;

                if (_roomId > 0 && data.RoomId != _roomId)
                    return;

                SetPlayerRankings(data.Results);
                return;
            }

            if (message.Type == MessageTypes.GameResults)
            {
                GameResultsMessage? data =
                    ProtocolJson.ReadData<GameResultsMessage>(message.Data);

                if (data == null)
                    return;

                if (_roomId > 0 && data.RoomId != _roomId)
                    return;

                SetPlayerRankings(data.Results);

                if (!IsDisposed && !Disposing && IsHandleCreated)
                    BeginInvoke(new Action(() => ShowLeaderboardOnUiThread(data)));
            }
        }

        private void ShowLeaderboardOnUiThread(GameResultsMessage data)
        {
            if (IsDisposed || Disposing || _leaderboardShown)
                return;

            _leaderboardShown = true;

            using FrmHostLeaderboard leaderboard =
                new FrmHostLeaderboard(_tenBoCauHoi, _maPin, data.Results);
            leaderboard.ShowDialog(this);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_networkService != null)
            {
                _networkService.MessageReceived -= NetworkService_MessageReceived;
            }

            base.OnFormClosed(e);
        }
        public void SetRoomPin(string maPin)
        {
            _maPin = maPin;
            lblPin.Text = maPin;
        }

        public void SetPlayers(IEnumerable<string> danhSach)
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                List<string> ds = new(danhSach);

                if (IsHandleCreated)
                    BeginInvoke(new Action(() => SetPlayers(ds)));

                return;
            }

            _danhSachPlayer.Clear();
            _danhSachPlayer.AddRange(danhSach);

            flpPlayers.SuspendLayout();
            try
            {
                while (flpPlayers.Controls.Count > 0)
                {
                    Control ctrl = flpPlayers.Controls[0];
                    flpPlayers.Controls.RemoveAt(0);
                    if (!ReferenceEquals(ctrl, lblPlayerEmpty))
                        ctrl.Dispose();
                }

                lblPlayerCount.Text = _danhSachPlayer.Count.ToString();
                lblPlayerTitle.Text =
                    $"NGƯỜI THAM GIA ({_danhSachPlayer.Count})";

                if (_danhSachPlayer.Count == 0)
                {
                    flpPlayers.Controls.Add(lblPlayerEmpty);
                    return;
                }

                foreach (string tenPlayer in _danhSachPlayer)
                {
                    Label lblPlayer = new Label
                    {
                        Text = tenPlayer,
                        ForeColor = Color.White,
                        BackColor = Color.FromArgb(38, 38, 38),
                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleLeft,
                        Size = new Size(
                            Math.Max(150, flpPlayers.ClientSize.Width - 25),
                            48),
                        Margin = new Padding(2, 4, 2, 4),
                        Padding = new Padding(12, 0, 0, 0)
                    };

                    flpPlayers.Controls.Add(lblPlayer);
                }
            }
            finally
            {
                flpPlayers.ResumeLayout();
            }
        }

        public void SetPlayerRankings(IEnumerable<PlayerResult> rankings)
        {
            if (IsDisposed || Disposing)
                return;

            List<PlayerResult> list = new(rankings);

            if (InvokeRequired)
            {
                if (IsHandleCreated)
                    BeginInvoke(new Action(() => SetPlayerRankings(list)));

                return;
            }

            _hasLiveLeaderboard = true;
            _danhSachPlayer.Clear();
            foreach (PlayerResult item in list)
                _danhSachPlayer.Add(item.PlayerName);

            flpPlayers.SuspendLayout();
            try
            {
                while (flpPlayers.Controls.Count > 0)
                {
                    Control ctrl = flpPlayers.Controls[0];
                    flpPlayers.Controls.RemoveAt(0);
                    if (!ReferenceEquals(ctrl, lblPlayerEmpty))
                        ctrl.Dispose();
                }

                lblPlayerCount.Text = list.Count.ToString();
                lblPlayerTitle.Text = $"NGƯỜI THAM GIA ({list.Count})";

                if (list.Count == 0)
                {
                    flpPlayers.Controls.Add(lblPlayerEmpty);
                    return;
                }

                int rowWidth = Math.Max(180, flpPlayers.ClientSize.Width - 25);

                foreach (PlayerResult item in list)
                {
                    Color rowBack = item.Rank == 1
                        ? Color.FromArgb(62, 52, 24)
                        : Color.FromArgb(38, 38, 38);

                    Color rankColor = item.Rank switch
                    {
                        1 => Color.FromArgb(255, 213, 79),
                        2 => Color.FromArgb(207, 216, 220),
                        3 => Color.FromArgb(255, 171, 145),
                        _ => Color.FromArgb(179, 157, 219)
                    };

                    Color scoreColor = item.TotalScore > 0
                        ? Color.FromArgb(105, 240, 174)
                        : Color.FromArgb(204, 204, 204);

                    Panel rowPanel = new Panel
                    {
                        Size = new Size(rowWidth, 48),
                        Margin = new Padding(2, 4, 2, 4),
                        BackColor = rowBack
                    };

                    Label lblRank = new Label
                    {
                        Text = $"#{item.Rank}",
                        Dock = DockStyle.Left,
                        Width = 48,
                        ForeColor = rankColor,
                        Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    Label lblScore = new Label
                    {
                        Text = $"{item.TotalScore:N0} đ",
                        Dock = DockStyle.Right,
                        Width = 92,
                        ForeColor = scoreColor,
                        Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleRight,
                        Padding = new Padding(0, 0, 10, 0)
                    };

                    Label lblName = new Label
                    {
                        Text = item.PlayerName,
                        Dock = DockStyle.Fill,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleLeft,
                        AutoEllipsis = true,
                        Padding = new Padding(4, 0, 4, 0)
                    };

                    // Add Fill first, then Right and Left so Dock layout leaves the center space properly
                    rowPanel.Controls.Add(lblName);
                    rowPanel.Controls.Add(lblScore);
                    rowPanel.Controls.Add(lblRank);

                    flpPlayers.Controls.Add(rowPanel);
                }
            }
            finally
            {
                flpPlayers.ResumeLayout();
            }
        }

        private void BtnCopyPin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_maPin) ||
                _maPin == "------")
            {
                MessageBox.Show("Phòng chưa được cấp mã PIN.");
                return;
            }

            Clipboard.SetText(_maPin);

            MessageBox.Show("Đã sao chép mã PIN.");
        }


        private async void BtnStart_Click(object? sender, EventArgs e)
        {
            if (_danhSachPlayer.Count == 0)
            {
                MessageBox.Show("Chưa có người chơi tham gia phòng.");
                return;
            }

            if (_networkService == null || _roomId <= 0)
            {
                MessageBox.Show("Không tìm thấy kết nối hoặc mã phòng.");
                return;
            }

            btnStart.Enabled = false;

            bool batDauThanhCong = false;

            try
            {
                var request = new NetworkMessage
                {
                    Type = MessageTypes.StartGameRequest,

                    Data = ProtocolJson.ToElement(
                        new StartGameRequest
                        {
                            RoomId = _roomId
                        })
                };
                NetworkMessage response =
                    await _networkService.SendRequestAsync(
                        request,
                        MessageTypes.StartGameResponse
                    );
                StartGameResponse? ketQua =
                    ProtocolJson.ReadData<StartGameResponse>(
                        response.Data
                    );

                if (ketQua == null || !ketQua.Success)
                {
                    MessageBox.Show(
                        ketQua?.Message ?? "Không thể bắt đầu trò chơi."
                    );

                    return;
                }

                batDauThanhCong = true;
                btnStart.Text = "ĐÃ BẮT ĐẦU";

                MessageBox.Show(
                    "Phòng đã chuyển sang trạng thái Playing.\n" +
                    "Các Player đã nhận được thông báo.",
                    "QuizLive"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi bắt đầu trò chơi:\n" + ex.Message
                );
            }
            finally
            {
                if (!batDauThanhCong && !IsDisposed)
                    btnStart.Enabled = true;
            }
        }

    }
}
