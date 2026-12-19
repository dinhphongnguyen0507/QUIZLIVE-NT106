
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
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
        private int _questionCount;
        private readonly ClientNetworkService? _networkService;
        private readonly List<string> _danhSachPlayer = new();
        private readonly System.Windows.Forms.Timer _liveTimer;
        private bool _hasLiveLeaderboard;
        private bool _leaderboardShown;
        private bool _isRoomLocked;
        private bool _isMysteryBoxEnabled;
        private bool _isGameStarted;
        private int _liveCurrentQuestionIndex;
        private int _liveMysteryRoundNumber;
        private int _liveQuestionDurationMs = 10000;
        private int _lastCountdownTickSecond = -1;
        private DateTime _liveQuestionEndUtc;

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

            cboTimeLimit.SelectedIndex = 0;
            lblLanAddress.Text = $"{GetLocalLanIp()} : 5000";

            _liveTimer = new System.Windows.Forms.Timer { Interval = 100 };
            _liveTimer.Tick += (s, e) => RefreshLiveCountdownVisuals();
            pnlLiveTimerTrack.Resize += (s, e) => RefreshLiveCountdownVisuals();

            btnClose.Click += (s, e) => Close();
            btnCopyPin.Click += BtnCopyPin_Click;
            btnStart.Click += BtnStart_Click;
            btnLockRoom.Click += BtnLockRoom_Click;
            btnMysteryBox.Click += BtnMysteryBox_Click;
            btnSoundToggle.Click += (s, e) => SoundEffectService.ToggleMute();
            SoundEffectService.MuteChanged += UpdateSoundButtonUi;
            UpdateSoundButtonUi();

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
            int roomId,
            int questionCount = 0) : this(boCauHoi)
        {
            _networkService = networkService;
            _roomId = roomId;
            _questionCount = questionCount > 0 ? questionCount : (boCauHoi?.listCauHoi?.Count ?? 0);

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
                if (data.TotalQuestions > 0)
                    UpdateLiveMatchPanel(data);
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

        private static string GetLocalLanIp()
        {
            try
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up ||
                        ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                        continue;

                    foreach (UnicastIPAddressInformation addr in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily == AddressFamily.InterNetwork &&
                            !IPAddress.IsLoopback(addr.Address))
                        {
                            return addr.Address.ToString();
                        }
                    }
                }
            }
            catch
            {
            }

            return "127.0.0.1";
        }

        private void UpdateSoundButtonUi()
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                if (IsHandleCreated)
                    BeginInvoke(new Action(UpdateSoundButtonUi));
                return;
            }

            if (SoundEffectService.IsMuted)
            {
                btnSoundToggle.Text = "Âm thanh: TẮT";
                btnSoundToggle.ForeColor = Color.Silver;
            }
            else
            {
                btnSoundToggle.Text = "Âm thanh: BẬT";
                btnSoundToggle.ForeColor = Color.FromArgb(105, 240, 174);
            }
        }

        private void SwitchToLiveMode()
        {
            _isGameStarted = true;
            btnLockRoom.Enabled = false;
            btnMysteryBox.Enabled = false;
            pnlWaitingView.Visible = false;
            pnlLiveView.Visible = true;
            lblJoinTitle.Text = "TIẾN ĐỘ TRẬN ĐẤU";
            lblRoomStateBadge.Text = "● ĐANG THI ĐẤU";
            lblRoomStateBadge.ForeColor = Color.FromArgb(255, 92, 168);
            lblRoomStateBadge.BackColor = Color.FromArgb(54, 23, 41);
        }

        private void UpdateMysteryBoxUi()
        {
            if (_isMysteryBoxEnabled)
            {
                btnMysteryBox.Text = "Hộp quà bí ẩn: BẬT";
                btnMysteryBox.BackColor = Color.FromArgb(106, 27, 154);
                btnMysteryBox.ForeColor = Color.White;
                btnMysteryBox.FlatAppearance.BorderColor = Color.FromArgb(255, 213, 79);
            }
            else
            {
                btnMysteryBox.Text = "Hộp quà bí ẩn: TẮT";
                btnMysteryBox.BackColor = Color.FromArgb(46, 46, 46);
                btnMysteryBox.ForeColor = Color.FromArgb(216, 200, 245);
                btnMysteryBox.FlatAppearance.BorderColor = Color.FromArgb(179, 157, 219);
            }
        }

        private void BtnMysteryBox_Click(object? sender, EventArgs e)
        {
            if (_isGameStarted)
                return;

            if (!_isMysteryBoxEnabled && _questionCount < 10)
            {
                MessageBox.Show(
                    this,
                    $"Bộ đề hiện tại chỉ có {_questionCount} câu hỏi.\nCần từ 10 câu hỏi trở lên mới có thể bật chức năng Hộp quà bí ẩn!",
                    "Không đủ câu hỏi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _isMysteryBoxEnabled = !_isMysteryBoxEnabled;
            UpdateMysteryBoxUi();
        }

        private void UpdateLockRoomUi()
        {
            if (_isRoomLocked)
            {
                btnLockRoom.Text = "Mở khóa phòng";
                btnLockRoom.BackColor = Color.FromArgb(183, 28, 28);
                btnLockRoom.ForeColor = Color.White;
                btnLockRoom.FlatAppearance.BorderColor = Color.FromArgb(255, 138, 128);

                if (!_isGameStarted)
                {
                    lblRoomStateBadge.Text = "● PHÒNG ĐANG KHÓA";
                    lblRoomStateBadge.ForeColor = Color.FromArgb(255, 213, 79);
                    lblRoomStateBadge.BackColor = Color.FromArgb(58, 42, 18);
                }
            }
            else
            {
                btnLockRoom.Text = "Khóa phòng";
                btnLockRoom.BackColor = Color.FromArgb(46, 46, 46);
                btnLockRoom.ForeColor = Color.FromArgb(255, 213, 79);
                btnLockRoom.FlatAppearance.BorderColor = Color.FromArgb(255, 213, 79);

                if (!_isGameStarted)
                {
                    lblRoomStateBadge.Text = "● ĐANG CHỜ NGƯỜI CHƠI";
                    lblRoomStateBadge.ForeColor = Color.FromArgb(105, 240, 174);
                    lblRoomStateBadge.BackColor = Color.FromArgb(28, 46, 36);
                }
            }
        }

        private async void BtnLockRoom_Click(object? sender, EventArgs e)
        {
            if (_networkService == null || _roomId <= 0 || _isGameStarted)
                return;

            bool targetLock = !_isRoomLocked;
            btnLockRoom.Enabled = false;

            try
            {
                var request = new NetworkMessage
                {
                    Type = MessageTypes.ToggleLockRoomRequest,
                    Data = ProtocolJson.ToElement(new ToggleLockRoomRequest
                    {
                        RoomId = _roomId,
                        IsLocked = targetLock
                    })
                };

                NetworkMessage response = await _networkService.SendRequestAsync(
                    request,
                    MessageTypes.ToggleLockRoomResponse);

                ToggleLockRoomResponse? res =
                    ProtocolJson.ReadData<ToggleLockRoomResponse>(response.Data);

                if (res == null || !res.Success)
                {
                    MessageBox.Show(
                        res?.Message ?? "Không thể thay đổi trạng thái khóa phòng.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                _isRoomLocked = res.IsLocked;
                UpdateLockRoomUi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khóa/mở phòng:\n" + ex.Message);
            }
            finally
            {
                if (!IsDisposed && !_isGameStarted)
                    btnLockRoom.Enabled = true;
            }
        }

        private async System.Threading.Tasks.Task KickPlayerAsync(string playerName)
        {
            if (_networkService == null || _roomId <= 0 || _isGameStarted)
                return;

            DialogResult confirm = MessageBox.Show(
                this,
                $"Bạn có chắc muốn mời '{playerName}' ra khỏi phòng không?",
                "Xác nhận Kick",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                var request = new NetworkMessage
                {
                    Type = MessageTypes.KickPlayerRequest,
                    Data = ProtocolJson.ToElement(new KickPlayerRequest
                    {
                        RoomId = _roomId,
                        PlayerName = playerName
                    })
                };

                NetworkMessage response = await _networkService.SendRequestAsync(
                    request,
                    MessageTypes.KickPlayerResponse);

                KickPlayerResponse? res =
                    ProtocolJson.ReadData<KickPlayerResponse>(response.Data);

                if (res == null || !res.Success)
                {
                    MessageBox.Show(
                        this,
                        res?.Message ?? "Không thể mời người chơi ra khỏi phòng.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Lỗi khi kick người chơi:\n" + ex.Message);
            }
        }

        private void UpdateLiveMatchPanel(GameResultsMessage data)
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                if (IsHandleCreated)
                    BeginInvoke(new Action(() => UpdateLiveMatchPanel(data)));
                return;
            }

            SwitchToLiveMode();

            if (data.IsMysteryBoxRound)
            {
                lblLiveQuestionProgress.Text = $"HỘP QUÀ BÍ ẨN #{data.MysteryRoundNumber}";
                lblLiveQuestionPreview.Text = string.IsNullOrWhiteSpace(data.CurrentQuestionText)
                    ? "Người chơi đang chọn Hộp quà bí ẩn (10 giây)..."
                    : data.CurrentQuestionText;
                lblLiveAnswered.Text = $"{data.AnsweredCount} / {data.TotalPlayers} đã chọn";

                if (data.MysteryRoundNumber > 0 && data.MysteryRoundNumber != _liveMysteryRoundNumber)
                {
                    _liveMysteryRoundNumber = data.MysteryRoundNumber;
                    _lastCountdownTickSecond = -1;
                    _liveQuestionDurationMs = Math.Max(1000, data.TimeLimitSeconds * 1000);
                    _liveQuestionEndUtc = DateTime.UtcNow.AddSeconds(Math.Max(0, data.RemainingSeconds));
                    RefreshLiveCountdownVisuals();
                    _liveTimer.Start();
                }
                return;
            }

            _liveMysteryRoundNumber = 0;
            lblLiveQuestionProgress.Text = $"Câu {data.QuestionIndex} / {data.TotalQuestions}";
            lblLiveQuestionPreview.Text = string.IsNullOrWhiteSpace(data.CurrentQuestionText)
                ? "Đang phát câu hỏi..."
                : data.CurrentQuestionText;
            lblLiveAnswered.Text = $"{data.AnsweredCount} / {data.TotalPlayers} người";

            if (data.QuestionIndex > 0 && data.QuestionIndex != _liveCurrentQuestionIndex)
            {
                _liveCurrentQuestionIndex = data.QuestionIndex;
                _lastCountdownTickSecond = -1;
                _liveQuestionDurationMs = Math.Max(1000, data.TimeLimitSeconds * 1000);
                _liveQuestionEndUtc = DateTime.UtcNow.AddSeconds(Math.Max(0, data.RemainingSeconds));
                RefreshLiveCountdownVisuals();
                _liveTimer.Start();
            }
        }

        private void RefreshLiveCountdownVisuals()
        {
            if (IsDisposed || Disposing || !pnlLiveView.Visible)
                return;

            double remainingMs = Math.Clamp(
                (_liveQuestionEndUtc - DateTime.UtcNow).TotalMilliseconds,
                0,
                _liveQuestionDurationMs);

            int displaySeconds = (int)Math.Ceiling(remainingMs / 1000.0);
            bool urgent = displaySeconds <= 3 && displaySeconds > 0;

            lblLiveTimer.Text = $"{displaySeconds}s";
            lblLiveTimer.ForeColor = urgent
                ? Color.FromArgb(255, 82, 82)
                : Color.FromArgb(255, 213, 79);
            pnlLiveTimerFill.BackColor = urgent
                ? Color.FromArgb(255, 82, 82)
                : Color.FromArgb(218, 20, 145);

            int trackWidth = pnlLiveTimerTrack.ClientSize.Width;
            double ratio = _liveQuestionDurationMs > 0
                ? remainingMs / _liveQuestionDurationMs
                : 0;
            pnlLiveTimerFill.Width = Math.Clamp(
                (int)Math.Round(trackWidth * ratio),
                0,
                trackWidth);

            if (displaySeconds >= 1 && displaySeconds <= 3 && displaySeconds != _lastCountdownTickSecond)
            {
                _lastCountdownTickSecond = displaySeconds;
                SoundEffectService.PlayCountdownTick();
            }

            if (remainingMs <= 0)
            {
                if (_lastCountdownTickSecond != 0)
                {
                    _lastCountdownTickSecond = 0;
                    SoundEffectService.PlayTimeUp();
                }

                _liveTimer.Stop();
            }
        }

        private void ShowLeaderboardOnUiThread(GameResultsMessage data)
        {
            if (IsDisposed || Disposing || _leaderboardShown)
                return;

            _leaderboardShown = true;
            _liveTimer.Stop();

            lblJoinTitle.Text = "TRẬN ĐẤU KẾT THÚC";
            lblRoomStateBadge.Text = "✓ ĐÃ HOÀN THÀNH";
            lblRoomStateBadge.ForeColor = Color.FromArgb(255, 213, 79);
            lblRoomStateBadge.BackColor = Color.FromArgb(51, 43, 20);
            lblLiveTimer.Text = "0s";
            pnlLiveTimerFill.Width = 0;

            using FrmHostLeaderboard leaderboard =
                new FrmHostLeaderboard(_tenBoCauHoi, _maPin, data.Results);
            leaderboard.ShowDialog(this);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SoundEffectService.MuteChanged -= UpdateSoundButtonUi;
            _liveTimer.Stop();
            _liveTimer.Dispose();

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

        private void ClearPlayerListControls()
        {
            while (flpPlayers.Controls.Count > 0)
            {
                Control ctrl = flpPlayers.Controls[0];
                flpPlayers.Controls.RemoveAt(0);
                if (!ReferenceEquals(ctrl, lblPlayerEmpty))
                {
                    ctrl.ContextMenuStrip?.Dispose();
                    ctrl.Dispose();
                }
            }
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

            int previousCount = _danhSachPlayer.Count;
            _danhSachPlayer.Clear();
            _danhSachPlayer.AddRange(danhSach);

            if (!_hasLiveLeaderboard && _danhSachPlayer.Count > previousCount)
                SoundEffectService.PlayPlayerJoin();

            flpPlayers.SuspendLayout();
            try
            {
                ClearPlayerListControls();

                lblPlayerCount.Text = _danhSachPlayer.Count.ToString();
                lblPlayerTitle.Text =
                    $"NGƯỜI THAM GIA ({_danhSachPlayer.Count})";

                if (_danhSachPlayer.Count == 0)
                {
                    flpPlayers.Controls.Add(lblPlayerEmpty);
                    return;
                }

                int rowWidth = Math.Max(180, flpPlayers.ClientSize.Width - 25);

                foreach (string tenPlayer in _danhSachPlayer)
                {
                    string cleanName = tenPlayer;

                    Panel rowPanel = new Panel
                    {
                        Size = new Size(rowWidth, 48),
                        Margin = new Padding(2, 4, 2, 4),
                        BackColor = Color.FromArgb(38, 38, 38)
                    };

                    Label lblPlayer = new Label
                    {
                        Text = cleanName,
                        Dock = DockStyle.Fill,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleLeft,
                        AutoEllipsis = true,
                        Padding = new Padding(12, 0, 4, 0)
                    };

                    Button btnKick = new Button
                    {
                        Text = "Kick",
                        Dock = DockStyle.Right,
                        Width = 60,
                        BackColor = Color.FromArgb(38, 38, 38),
                        ForeColor = Color.FromArgb(255, 120, 120),
                        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand,
                        UseVisualStyleBackColor = false
                    };
                    btnKick.FlatAppearance.BorderColor = Color.FromArgb(160, 62, 62);
                    btnKick.FlatAppearance.BorderSize = 1;
                    btnKick.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 34, 34);
                    btnKick.FlatAppearance.MouseDownBackColor = Color.FromArgb(198, 40, 40);
                    btnKick.Click += async (s, e) => await KickPlayerAsync(cleanName);

                    ContextMenuStrip menu = new ContextMenuStrip();
                    ToolStripMenuItem kickMenuItem = new ToolStripMenuItem($"Kick '{cleanName}' khỏi phòng");
                    kickMenuItem.Click += async (s, e) => await KickPlayerAsync(cleanName);
                    menu.Items.Add(kickMenuItem);

                    rowPanel.ContextMenuStrip = menu;
                    lblPlayer.ContextMenuStrip = menu;

                    rowPanel.Controls.Add(lblPlayer);
                    rowPanel.Controls.Add(btnKick);

                    flpPlayers.Controls.Add(rowPanel);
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
                ClearPlayerListControls();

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
                int selectedSeconds = cboTimeLimit.SelectedIndex switch
                {
                    1 => 15,
                    2 => 20,
                    3 => 30,
                    _ => 10
                };

                var request = new NetworkMessage
                {
                    Type = MessageTypes.StartGameRequest,

                    Data = ProtocolJson.ToElement(
                        new StartGameRequest
                        {
                            RoomId = _roomId,
                            TimeLimitSeconds = selectedSeconds,
                            ShuffleQuestions = chkShuffleQuestions.Checked,
                            EnableMysteryBox = _isMysteryBoxEnabled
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
                cboTimeLimit.Enabled = false;
                chkShuffleQuestions.Enabled = false;
                btnMysteryBox.Enabled = false;
                SwitchToLiveMode();
                SoundEffectService.PlayGameStart();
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
