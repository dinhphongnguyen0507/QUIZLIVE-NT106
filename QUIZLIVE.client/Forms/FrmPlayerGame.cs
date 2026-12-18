using System;
using System.Drawing;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmPlayerGame : Form
    {
        private readonly int _roomId;
        private readonly string _playerName = "Player";
        private readonly ClientNetworkService? _networkService;
        private readonly Button[] _answerButtons;
        private readonly Color[] _answerColors;
        private readonly string[] _symbols = { "A.", "B.", "C.", "D." };

        // Khoa dong bo: cau hoi co the toi tu luong nhan TCP truoc khi form hien len
        private readonly object _sync = new();
        private bool _shown;
        private QuestionMessage? _pendingQuestion;

        private int _currentQuestionId = -1;
        private QuestionMessage? _currentQuestion;      
        private int _remainingSeconds;
        private int _totalDurationMs;
        private int _lastCountdownTickSecond = -1;
        private DateTime _questionEndUtc;
        private double _currentTimeRatio;
        private bool _timeUp;
        private bool _resultsShown;
        private string? _selectedOption;

        public FrmPlayerGame()
            : this("Player", "------", 0, null, null)
        {
        }

        public FrmPlayerGame(
            string playerName,
            string roomCode,
            int roomId,
            ClientNetworkService? networkService = null,
            QuestionMessage? initialQuestion = null)
        {
            InitializeComponent();

            _roomId = roomId;
            _networkService = networkService;
            _pendingQuestion = initialQuestion;

            _answerButtons = new[] { btnAnswerA, btnAnswerB, btnAnswerC, btnAnswerD };
            _answerColors = new[]
            {
                btnAnswerA.BackColor,
                btnAnswerB.BackColor,
                btnAnswerC.BackColor,
                btnAnswerD.BackColor
            };

            string cleanName = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName.Trim();
            _playerName = cleanName;
            string cleanPin = string.IsNullOrWhiteSpace(roomCode) ? "------" : roomCode.Trim();
            lblPlayerInfo.Text = $"{cleanName}  •  PIN: {cleanPin}";

            // Form tu nhan cau hoi tu Server, khong phu thuoc vao FrmLobby
            if (_networkService != null)
                _networkService.MessageReceived += NetworkService_MessageReceived;

            btnSoundToggle.Click += (s, e) => SoundEffectService.ToggleMute();
            SoundEffectService.MuteChanged += UpdateSoundButtonUi;
            UpdateSoundButtonUi();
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
                btnSoundToggle.Text = "Âm: TẮT";
                btnSoundToggle.ForeColor = Color.FromArgb(215, 204, 240);
            }
            else
            {
                btnSoundToggle.Text = "Âm: BẬT";
                btnSoundToggle.ForeColor = Color.White;
            }
        }


        private void NetworkService_MessageReceived(NetworkMessage message)
        {
            if (message.Type == MessageTypes.QuestionData)
            {
                try
                {
                    QuestionMessage? question =
                        ProtocolJson.ReadData<QuestionMessage>(message.Data);
                    if (question != null)
                        DisplayQuestion(question);
                }
                catch
                {
                }

                return;
            }
            if (message.Type == MessageTypes.GameFinished)
            {
                try
                {
                    GameFinishedMessage? data =
                        ProtocolJson.ReadData<GameFinishedMessage>(message.Data);

                    if (data == null || data.RoomId != _roomId)
                        return;

                    if (IsDisposed || Disposing)
                        return;

                    if (InvokeRequired)
                    {
                        BeginInvoke(new Action(ShowGameFinished));
                    }
                    else
                    {
                        ShowGameFinished();
                    }
                }
                catch
                {
                }

                return;
            }

            if (message.Type == MessageTypes.GameResults)
            {
                try
                {
                    GameResultsMessage? data =
                        ProtocolJson.ReadData<GameResultsMessage>(message.Data);

                    if (data == null || (_roomId > 0 && data.RoomId != _roomId))
                        return;

                    if (!IsDisposed && !Disposing && IsHandleCreated)
                        BeginInvoke(new Action(() => ShowGameResultsOnUiThread(data)));
                }
                catch
                {
                }
            }
        }

        private void ShowGameResultsOnUiThread(GameResultsMessage data)
        {
            if (IsDisposed || Disposing || _resultsShown)
                return;

            _resultsShown = true;
            questionTimer.Stop();
            _timeUp = true;

            PlayerResult? personal = data.Results.Find(r =>
                string.Equals(r.PlayerName.Trim(), _playerName, StringComparison.OrdinalIgnoreCase));

            using FrmPlayerResult resultForm = new FrmPlayerResult(
                _playerName,
                personal,
                data.Results);

            try
            {
                resultForm.ShowDialog(this);
            }
            finally
            {
                if (!IsDisposed)
                    Close();
            }
        }
        private void ShowGameFinished()
        {
            questionTimer.Stop();

            _timeUp = true;

            foreach (Button answerButton in _answerButtons)
            {
                answerButton.Enabled = false;
                answerButton.Cursor = Cursors.Default;
            }

            lblQuestionNumber.Text = "HOÀN THÀNH";

            lblQuestion.Text = "Bạn đã hoàn thành bộ câu hỏi!";

            lblTimer.Text = "0";

            lblTimerCaption.Text = "TRÒ CHƠI KẾT THÚC";

            lblStatus.Text = "Cảm ơn bạn đã tham gia QuizLive!";
        }


        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            QuestionMessage? question;

            lock (_sync)
            {
                _shown = true;
                question = _pendingQuestion;
                _pendingQuestion = null;
            }

            if (question != null)
                ShowQuestionOnUi(question);
        }

        // Co the goi tu bat ky luong nao
        public void DisplayQuestion(QuestionMessage question)
        {
            if (IsDisposed || Disposing)
                return;

            if (_roomId > 0 && question.RoomId != _roomId)
                return;

            lock (_sync)
            {
                // Form chua hien len: luu lai, OnShown se hien thi
                if (!_shown)
                {
                    _pendingQuestion = question;
                    return;
                }
            }

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(() => ShowQuestionOnUi(question)));
                }
                catch (InvalidOperationException)
                {
                    // Form da dong
                }
                return;
            }

            ShowQuestionOnUi(question);
        }

        private void ShowQuestionOnUi(QuestionMessage question)
        {
            if (IsDisposed || Disposing)
                return;

            // Bo qua neu cung mot cau hoi toi 2 lan
            if (question.QuestionId == _currentQuestionId)
                return;

            _currentQuestionId = question.QuestionId;
            _currentQuestion = question;

            questionTimer.Stop();

            int totalSeconds = question.TimeLimitSeconds > 0 ? question.TimeLimitSeconds : 10;
            _totalDurationMs = totalSeconds * 1000;
            _questionEndUtc = DateTime.UtcNow.AddMilliseconds(_totalDurationMs);
            _remainingSeconds = totalSeconds;
            _lastCountdownTickSecond = -1;
            _timeUp = false;
            _selectedOption = null;

            if (question.QuestionIndex == 1)
                SoundEffectService.PlayGameStart();

            lblQuestionNumber.Text = question.TotalQuestions > 0
                ? $"Câu {question.QuestionIndex} / {question.TotalQuestions}"
                : $"Câu {question.QuestionIndex}";

            lblQuestion.Text = question.QuestionText;
            lblTimer.Text = _remainingSeconds.ToString();
            Color initialColor = totalSeconds <= 5
                ? Color.FromArgb(226, 27, 60)
                : Color.FromArgb(70, 23, 143);
            lblTimer.BackColor = initialColor;
            pnlTimeBarFill.BackColor = initialColor;
            lblTimerCaption.Text = "GIÂY CÒN LẠI";
            lblTimerCaption.ForeColor = Color.FromArgb(70, 23, 143);
            lblStatus.Text = "Hãy chọn đáp án của bạn";
            lblStatus.ForeColor = Color.FromArgb(70, 23, 143);

            string[] options =
            {
                question.OptionA,
                question.OptionB,
                question.OptionC,
                question.OptionD
            };

            for (int i = 0; i < _answerButtons.Length; i++)
            {
                _answerButtons[i].BackColor = _answerColors[i];
                _answerButtons[i].Text = $"{_symbols[i]}   {options[i]}";
                _answerButtons[i].Enabled = true;
                _answerButtons[i].Cursor = Cursors.Hand;
            }

            UpdateTimeBar(1.0);
            questionTimer.Start();
        }


        private async void btnAnswer_Click(object? sender, EventArgs e)
        {
            if (_timeUp || _selectedOption != null ||
                sender is not Button button)
                return;

            if (_networkService == null || _currentQuestion == null)
            {
                MessageBox.Show("Không có kết nối hoặc câu hỏi hiện tại.");
                return;
            }
            string selectedOption = button.Tag?.ToString() ?? "";
            _selectedOption = selectedOption;
            foreach (Button answerButton in _answerButtons)
            {
                answerButton.Enabled = false;
                answerButton.Cursor = Cursors.Default;
            }

            button.Text += "  (Đã chọn)";
            lblStatus.Text = "Đang gửi đáp án đến Server...";

            try
            {
                var request = new NetworkMessage
                {
                    Type = MessageTypes.SubmitAnswerRequest,

                    Data = ProtocolJson.ToElement(
                        new SubmitAnswerRequest
                        {
                            RoomId = _roomId,
                            QuestionId = _currentQuestion.QuestionId,
                            SelectedOption = selectedOption
                        })
                };
                NetworkMessage response =
                    await _networkService.SendRequestAsync(
                        request,
                        MessageTypes.SubmitAnswerResponse
                    );

                SubmitAnswerResponse? ketQua =
                    ProtocolJson.ReadData<SubmitAnswerResponse>(
                        response.Data
                    );

                if (ketQua == null || !ketQua.Success)
                {
                    lblStatus.Text =
                        ketQua?.Message ?? "Không thể gửi đáp án.";

                    return;
                }

                if (ketQua.IsCorrect)
                {
                    SoundEffectService.PlayAnswerCorrect();
                    lblStatus.Text =
                        $"Chính xác! +{ketQua.PointsAwarded} điểm. " +
                        $"Tổng điểm: {ketQua.TotalScore}";
                }
                else
                {
                    SoundEffectService.PlayAnswerWrong();
                    lblStatus.Text =
                        $"Chưa chính xác. +0 điểm. " +
                        $"Tổng điểm: {ketQua.TotalScore}";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Lỗi gửi đáp án: " + ex.Message;
            }
        }
        private void questionTimer_Tick(object? sender, EventArgs e)
        {
            if (_timeUp || _totalDurationMs <= 0)
                return;

            double remainingMs = (_questionEndUtc - DateTime.UtcNow).TotalMilliseconds;

            if (remainingMs <= 0)
            {
                _remainingSeconds = 0;
                lblTimer.Text = "0";
                UpdateTimeBar(0.0);
                EnterWaitingNextQuestionState();
                return;
            }

            int secondsLeft = (int)Math.Ceiling(remainingMs / 1000.0);
            _remainingSeconds = secondsLeft;
            lblTimer.Text = secondsLeft.ToString();

            if (_selectedOption == null && secondsLeft >= 1 && secondsLeft <= 3 && secondsLeft != _lastCountdownTickSecond)
            {
                _lastCountdownTickSecond = secondsLeft;
                SoundEffectService.PlayCountdownTick();
            }

            Color barColor = remainingMs <= 5000.0
                ? Color.FromArgb(226, 27, 60)
                : Color.FromArgb(70, 23, 143);
            lblTimer.BackColor = barColor;
            pnlTimeBarFill.BackColor = barColor;

            double ratio = Math.Clamp(remainingMs / _totalDurationMs, 0.0, 1.0);
            UpdateTimeBar(ratio);
        }

        private void UpdateTimeBar(double ratio)
        {
            _currentTimeRatio = Math.Clamp(ratio, 0.0, 1.0);
            pnlTimeBarFill.Height = pnlTimeBarTrack.ClientSize.Height;
            pnlTimeBarFill.Width = Math.Max(0, (int)Math.Round(pnlTimeBarTrack.ClientSize.Width * _currentTimeRatio));
        }

        private void pnlTimeBarTrack_SizeChanged(object? sender, EventArgs e)
        {
            UpdateTimeBar(_currentTimeRatio);
        }

        private void EnterWaitingNextQuestionState()
        {
            if (_timeUp)
                return;

            _timeUp = true;
            questionTimer.Stop();
            if (_selectedOption == null)
                SoundEffectService.PlayTimeUp();
            UpdateTimeBar(0.0);
            pnlTimeBarFill.BackColor = Color.FromArgb(103, 106, 115);

            foreach (Button answerButton in _answerButtons)
            {
                answerButton.Enabled = false;
                answerButton.BackColor = Color.FromArgb(103, 106, 115);
                answerButton.Cursor = Cursors.Default;
            }

            lblTimerCaption.Text = "HẾT THỜI GIAN";
            lblTimerCaption.ForeColor = Color.FromArgb(226, 27, 60);
            lblStatus.Text = "Hết thời gian! Đang chờ câu hỏi tiếp theo...";
            lblStatus.ForeColor = Color.FromArgb(226, 27, 60);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SoundEffectService.MuteChanged -= UpdateSoundButtonUi;
            questionTimer.Stop();

            if (_networkService != null)
                _networkService.MessageReceived -= NetworkService_MessageReceived;

            base.OnFormClosed(e);
        }
    }
}
