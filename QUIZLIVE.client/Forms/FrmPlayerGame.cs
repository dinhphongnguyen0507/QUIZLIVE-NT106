using System;
using System.Drawing;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmPlayerGame : Form
    {
        private static readonly float[] QuestionFontSizes = { 24F, 22F, 20F, 18F, 16F, 14.5F, 13F, 11.5F, 10F };
        private static readonly float[] AnswerFontSizes = { 20F, 18F, 16.5F, 15F, 13.5F, 12F, 10.5F };
        private static readonly Color CanvasBg = Color.FromArgb(244, 242, 248);

        private readonly int _roomId;
        private readonly string _playerName = "Player";
        private readonly ClientNetworkService? _networkService;
        private readonly Button[] _answerButtons;
        private readonly Color[] _answerColors;
        private readonly Font[] _questionFonts;
        private readonly Font[] _answerFonts;
        private readonly string[] _symbols = { "A.", "B.", "C.", "D." };
        private string[] _currentOptions = { "...", "...", "...", "..." };

        // Khoa dong bo: cau hoi co the toi tu luong nhan TCP truoc khi form hien len
        private readonly object _sync = new();
        private bool _shown;
        private bool _adjustingFonts;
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
        private bool _answerRevealed;
        private string? _selectedOption;

        private bool _mysteryBoxEnabled;
        private bool _mysteryPlanInitialized;
        private readonly string[] _mysterySlots =
        {
            PowerUpTypes.FiftyFifty,
            PowerUpTypes.DoublePoints,
            PowerUpTypes.RandomBonus,
            PowerUpTypes.RandomPenalty
        };
        private readonly HashSet<int> _mysteryTriggerQuestions = new();
        private readonly HashSet<string> _eliminatedOptions = new(StringComparer.OrdinalIgnoreCase);
        private bool _doublePointsActiveForQuestion;
        private FrmMysteryBox? _activeMysteryBox;

        public FrmPlayerGame()
            : this("Player", "------", 0, null, null, false)
        {
        }

        public FrmPlayerGame(
            string playerName,
            string roomCode,
            int roomId,
            ClientNetworkService? networkService = null,
            QuestionMessage? initialQuestion = null,
            bool enableMysteryBox = false)
        {
            InitializeComponent();

            _roomId = roomId;
            _networkService = networkService;
            _pendingQuestion = initialQuestion;
            _mysteryBoxEnabled = enableMysteryBox || (initialQuestion?.EnableMysteryBox ?? false);

            _answerButtons = new[] { btnAnswerA, btnAnswerB, btnAnswerC, btnAnswerD };
            _answerColors = new[]
            {
                btnAnswerA.BackColor,
                btnAnswerB.BackColor,
                btnAnswerC.BackColor,
                btnAnswerD.BackColor
            };
            _questionFonts = Array.ConvertAll(QuestionFontSizes, s => new Font("Segoe UI", s, FontStyle.Bold));
            _answerFonts = Array.ConvertAll(AnswerFontSizes, s => new Font("Segoe UI", s, FontStyle.Bold));

            lblQuestion.SizeChanged += (s, e) => AdjustQuestionFont();
            layoutAnswers.SizeChanged += (s, e) => AdjustAnswerFonts();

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
            _activeMysteryBox?.ForceClose();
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
            _activeMysteryBox?.ForceClose();
            questionTimer.Stop();

            _timeUp = true;

            foreach (Button answerButton in _answerButtons)
            {
                LockButtonVisual(
                    answerButton,
                    Color.FromArgb(196, 193, 208),
                    Color.FromArgb(92, 86, 108),
                    0,
                    Color.Empty);
                answerButton.Enabled = false;
            }

            lblQuestionNumber.Text = "HOÀN THÀNH";

            lblQuestion.Text = "Bạn đã hoàn thành bộ câu hỏi!";
            AdjustQuestionFont();

            lblTimer.Text = "0";

            lblTimerCaption.Text = "TRÒ CHƠI KẾT THÚC";

            lblStatus.Text = "Cảm ơn bạn đã tham gia QuizLive!";
        }


        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            PerformLayout();

            QuestionMessage? question;

            lock (_sync)
            {
                _shown = true;
                question = _pendingQuestion;
                _pendingQuestion = null;
            }

            if (question != null)
            {
                ShowQuestionOnUi(question);
            }
            else
            {
                AdjustQuestionFont();
                AdjustAnswerFonts();
            }

            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action(() =>
                {
                    if (!IsDisposed && !Disposing)
                    {
                        AdjustQuestionFont();
                        AdjustAnswerFonts();
                    }
                }));
            }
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

            _activeMysteryBox?.ForceClose();
            _eliminatedOptions.Clear();
            _doublePointsActiveForQuestion = false;
            _mysteryBoxEnabled |= question.EnableMysteryBox;
            InitializeMysteryPlanIfNeeded(question.TotalQuestions);

            questionTimer.Stop();

            int totalSeconds = question.TimeLimitSeconds > 0 ? question.TimeLimitSeconds : 10;
            _totalDurationMs = totalSeconds * 1000;
            _questionEndUtc = DateTime.UtcNow.AddMilliseconds(_totalDurationMs);
            _remainingSeconds = totalSeconds;
            _lastCountdownTickSecond = -1;
            _timeUp = false;
            _answerRevealed = false;
            _selectedOption = null;

            if (question.QuestionIndex == 1)
                SoundEffectService.PlayGameStart();

            lblQuestionNumber.Text = question.TotalQuestions > 0
                ? $"Câu {question.QuestionIndex} / {question.TotalQuestions}"
                : $"Câu {question.QuestionIndex}";

            lblQuestion.Text = question.QuestionText;
            AdjustQuestionFont();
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

            _currentOptions = new[]
            {
                question.OptionA,
                question.OptionB,
                question.OptionC,
                question.OptionD
            };

            for (int i = 0; i < _answerButtons.Length; i++)
            {
                Color baseColor = _answerColors[i];
                Button btn = _answerButtons[i];
                btn.Enabled = true;
                btn.TabStop = true;
                btn.Cursor = Cursors.Hand;
                btn.BackColor = baseColor;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = DarkenColor(baseColor, 0.14);
                btn.FlatAppearance.MouseDownBackColor = DarkenColor(baseColor, 0.24);
                btn.Text = $"{_symbols[i]}   {_currentOptions[i]}";
            }

            AdjustAnswerFonts();
            UpdateTimeBar(1.0);
            questionTimer.Start();

            if (_mysteryBoxEnabled &&
                _mysteryTriggerQuestions.Contains(question.QuestionIndex) &&
                _networkService != null)
            {
                ScheduleMysteryBoxPopup(question.QuestionId);
            }
        }

        private void InitializeMysteryPlanIfNeeded(int totalQuestions)
        {
            if (!_mysteryBoxEnabled || _mysteryPlanInitialized || totalQuestions < 10)
                return;

            _mysteryPlanInitialized = true;

            int triggerCount = Math.Max(2, totalQuestions / 5);
            _mysteryTriggerQuestions.Clear();

            for (int seg = 0; seg < triggerCount; seg++)
            {
                int start = (seg * totalQuestions) / triggerCount + 1;
                int end = ((seg + 1) * totalQuestions) / triggerCount;
                if (end < start)
                    end = start;
                _mysteryTriggerQuestions.Add(Random.Shared.Next(start, end + 1));
            }
        }

        private async void ScheduleMysteryBoxPopup(int questionId)
        {
            try
            {
                await System.Threading.Tasks.Task.Delay(200);
            }
            catch
            {
                return;
            }

            if (IsDisposed || Disposing || !IsHandleCreated)
                return;

            BeginInvoke(new Action(() => OpenMysteryBoxDialog(questionId)));
        }

        private void OpenMysteryBoxDialog(int questionId)
        {
            if (IsDisposed ||
                Disposing ||
                _resultsShown ||
                _timeUp ||
                _selectedOption != null ||
                _currentQuestionId != questionId ||
                _networkService == null ||
                _activeMysteryBox != null)
            {
                return;
            }

            if ((_questionEndUtc - DateTime.UtcNow).TotalSeconds <= 1.5)
                return;

            for (int i = _mysterySlots.Length - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (_mysterySlots[i], _mysterySlots[j]) = (_mysterySlots[j], _mysterySlots[i]);
            }

            using FrmMysteryBox box = new FrmMysteryBox(
                _mysterySlots,
                new HashSet<string>(StringComparer.OrdinalIgnoreCase),
                _questionEndUtc,
                powerUpType => SendUsePowerUpAsync(questionId, powerUpType));

            _activeMysteryBox = box;
            try
            {
                box.ShowDialog(this);
            }
            finally
            {
                _activeMysteryBox = null;
            }

            if (IsDisposed || Disposing)
                return;

            UsePowerUpResponse? result = box.OpenedResult;
            if (result != null && result.Success && _currentQuestionId == questionId)
            {
                ApplyPowerUpEffect(result);
            }
        }

        private async System.Threading.Tasks.Task<UsePowerUpResponse?> SendUsePowerUpAsync(
            int questionId,
            string powerUpType)
        {
            if (_networkService == null)
                return new UsePowerUpResponse
                {
                    Success = false,
                    PowerUpType = powerUpType,
                    Message = "Không có kết nối tới Server."
                };

            var request = new NetworkMessage
            {
                Type = MessageTypes.UsePowerUpRequest,
                Data = ProtocolJson.ToElement(new UsePowerUpRequest
                {
                    RoomId = _roomId,
                    QuestionId = questionId,
                    PowerUpType = powerUpType
                })
            };

            NetworkMessage response = await _networkService.SendRequestAsync(
                request,
                MessageTypes.UsePowerUpResponse);

            return ProtocolJson.ReadData<UsePowerUpResponse>(response.Data);
        }

        private void ApplyPowerUpEffect(UsePowerUpResponse result)
        {
            string type = (result.PowerUpType ?? "").Trim().ToUpperInvariant();

            switch (type)
            {
                case PowerUpTypes.FiftyFifty:
                    foreach (string opt in result.EliminatedOptions)
                        _eliminatedOptions.Add(opt.Trim().ToUpperInvariant());

                    for (int i = 0; i < _answerButtons.Length; i++)
                    {
                        Button btn = _answerButtons[i];
                        string tag = btn.Tag?.ToString() ?? "";
                        if (_eliminatedOptions.Contains(tag))
                        {
                            LockButtonVisual(
                                btn,
                                FadeColor(_answerColors[i], 0.80),
                                Color.FromArgb(140, 134, 156),
                                0,
                                Color.Empty);
                            btn.Enabled = false;
                            btn.Text = $"{_symbols[i]}   (Đã loại)";
                        }
                    }

                    AdjustAnswerFonts();
                    lblStatus.ForeColor = Color.FromArgb(19, 104, 206);
                    lblStatus.Text = "50:50 đã loại 2 đáp án sai! Hãy chọn đáp án còn lại.";
                    break;

                case PowerUpTypes.DoublePoints:
                    _doublePointsActiveForQuestion = true;
                    lblStatus.ForeColor = Color.FromArgb(184, 115, 0);
                    lblStatus.Text = "ĐANG BẬT x2 ĐIỂM cho câu này! Hãy chọn đáp án của bạn.";
                    break;

                case PowerUpTypes.RandomBonus:
                    lblStatus.ForeColor = Color.FromArgb(24, 118, 18);
                    lblStatus.Text = $"Hộp quà: +{result.ScoreDelta:N0} điểm!  •  Tổng điểm: {result.TotalScore:N0} — Hãy chọn đáp án";
                    break;

                case PowerUpTypes.RandomPenalty:
                    lblStatus.ForeColor = Color.FromArgb(198, 28, 52);
                    lblStatus.Text = $"{result.Message}  •  Tổng điểm: {result.TotalScore:N0} — Hãy chọn đáp án";
                    break;
            }
        }

        private void AdjustQuestionFont()
        {
            if (IsDisposed || Disposing || !IsHandleCreated || !_shown || _adjustingFonts || _questionFonts.Length == 0)
                return;

            _adjustingFonts = true;
            try
            {
                layoutRoot.PerformLayout();

                int availW = lblQuestion.ClientSize.Width - lblQuestion.Padding.Horizontal - 8;
                int availH = lblQuestion.ClientSize.Height - lblQuestion.Padding.Vertical - 6;
                if (availW <= 40 || availH <= 20)
                    return;

                string text = lblQuestion.Text ?? "";
                Font chosen = _questionFonts[_questionFonts.Length - 1];
                const TextFormatFlags flags =
                    TextFormatFlags.WordBreak |
                    TextFormatFlags.TextBoxControl |
                    TextFormatFlags.NoPrefix;

                using (Graphics g = lblQuestion.CreateGraphics())
                {
                    foreach (Font f in _questionFonts)
                    {
                        Size measured = TextRenderer.MeasureText(
                            g,
                            text,
                            f,
                            new Size(availW, 10000),
                            flags);

                        if (measured.Height <= availH && measured.Width <= availW + 4)
                        {
                            chosen = f;
                            break;
                        }
                    }
                }

                if (!ReferenceEquals(lblQuestion.Font, chosen))
                {
                    Size targetSize = lblQuestion.Size;
                    layoutRoot.SuspendLayout();
                    try
                    {
                        lblQuestion.Font = chosen;
                        if (lblQuestion.Size != targetSize)
                            lblQuestion.Size = targetSize;
                    }
                    finally
                    {
                        layoutRoot.ResumeLayout(true);
                    }
                }
            }
            finally
            {
                _adjustingFonts = false;
            }
        }

        private void AdjustAnswerFonts()
        {
            if (IsDisposed || Disposing || !IsHandleCreated || !_shown || _adjustingFonts || _answerFonts.Length == 0)
                return;

            foreach (Button btn in _answerButtons)
            {
                int w = btn.ClientSize.Width - btn.Padding.Horizontal - 12;
                int h = btn.ClientSize.Height - btn.Padding.Vertical - 8;
                if (w <= 40 || h <= 20)
                    return;
            }

            Font chosen = _answerFonts[_answerFonts.Length - 1];
            const TextFormatFlags flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;

            foreach (Font f in _answerFonts)
            {
                bool allFit = true;
                foreach (Button btn in _answerButtons)
                {
                    int availW = btn.ClientSize.Width - btn.Padding.Horizontal - 12;
                    int availH = btn.ClientSize.Height - btn.Padding.Vertical - 8;

                    Size measured;
                    using (Graphics g = btn.CreateGraphics())
                    {
                        measured = TextRenderer.MeasureText(
                            g,
                            btn.Text ?? "",
                            f,
                            new Size(availW, 10000),
                            flags);
                    }

                    if (measured.Height > availH || measured.Width > availW + 4)
                    {
                        allFit = false;
                        break;
                    }
                }

                if (allFit)
                {
                    chosen = f;
                    break;
                }
            }

            _adjustingFonts = true;
            try
            {
                foreach (Button btn in _answerButtons)
                {
                    if (!ReferenceEquals(btn.Font, chosen))
                        btn.Font = chosen;
                }
            }
            finally
            {
                _adjustingFonts = false;
            }
        }

        private static Color DarkenColor(Color baseColor, double ratio)
        {
            double factor = Math.Clamp(1.0 - ratio, 0.0, 1.0);
            return Color.FromArgb(
                (int)Math.Round(baseColor.R * factor),
                (int)Math.Round(baseColor.G * factor),
                (int)Math.Round(baseColor.B * factor));
        }

        private static Color FadeColor(Color baseColor, double ratio)
        {
            double t = Math.Clamp(ratio, 0.0, 1.0);
            return Color.FromArgb(
                (int)Math.Round(baseColor.R + (CanvasBg.R - baseColor.R) * t),
                (int)Math.Round(baseColor.G + (CanvasBg.G - baseColor.G) * t),
                (int)Math.Round(baseColor.B + (CanvasBg.B - baseColor.B) * t));
        }

        private static void LockButtonVisual(
            Button btn,
            Color bg,
            Color fg,
            int borderSize,
            Color borderColor)
        {
            btn.Enabled = true;
            btn.TabStop = false;
            btn.Cursor = Cursors.Default;
            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.FlatAppearance.MouseOverBackColor = bg;
            btn.FlatAppearance.MouseDownBackColor = bg;
            btn.FlatAppearance.BorderSize = borderSize;
            if (borderSize > 0)
                btn.FlatAppearance.BorderColor = borderColor;
        }

        private void ApplyAnswerResultColors(string selectedOption, bool isCorrect, string correctOption)
        {
            Color borderHighlight = Color.FromArgb(35, 27, 49);

            for (int i = 0; i < _answerButtons.Length; i++)
            {
                Button btn = _answerButtons[i];
                string tag = btn.Tag?.ToString() ?? "";
                Color baseColor = _answerColors[i];

                if (isCorrect)
                {
                    if (string.Equals(tag, selectedOption, StringComparison.OrdinalIgnoreCase))
                    {
                        LockButtonVisual(
                            btn,
                            DarkenColor(baseColor, 0.26),
                            Color.White,
                            4,
                            borderHighlight);
                        btn.Text = $"{_symbols[i]}   {_currentOptions[i]}  ✓";
                    }
                    else
                    {
                        LockButtonVisual(
                            btn,
                            FadeColor(baseColor, 0.78),
                            Color.FromArgb(132, 126, 148),
                            0,
                            Color.Empty);
                        btn.Text = $"{_symbols[i]}   {_currentOptions[i]}";
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(correctOption) &&
                        string.Equals(tag, correctOption, StringComparison.OrdinalIgnoreCase))
                    {
                        LockButtonVisual(
                            btn,
                            DarkenColor(baseColor, 0.18),
                            Color.White,
                            4,
                            borderHighlight);
                        btn.Text = $"{_symbols[i]}   {_currentOptions[i]}  ✓";
                    }
                    else if (string.Equals(tag, selectedOption, StringComparison.OrdinalIgnoreCase))
                    {
                        LockButtonVisual(
                            btn,
                            FadeColor(baseColor, 0.58),
                            Color.FromArgb(78, 68, 96),
                            2,
                            Color.FromArgb(165, 155, 182));
                        btn.Text = $"{_symbols[i]}   {_currentOptions[i]}  ✗";
                    }
                    else
                    {
                        LockButtonVisual(
                            btn,
                            FadeColor(baseColor, 0.80),
                            Color.FromArgb(138, 132, 154),
                            0,
                            Color.Empty);
                        btn.Text = $"{_symbols[i]}   {_currentOptions[i]}";
                    }
                }
            }

            AdjustAnswerFonts();
        }

        private async void btnAnswer_Click(object? sender, EventArgs e)
        {
            if (_timeUp || _selectedOption != null ||
                _currentQuestion == null || sender is not Button button)
                return;

            if (_networkService == null)
            {
                MessageBox.Show("Không có kết nối tới Server.");
                return;
            }

            string selectedOption = button.Tag?.ToString() ?? "";
            if (_eliminatedOptions.Contains(selectedOption))
                return;

            _selectedOption = selectedOption;

            for (int i = 0; i < _answerButtons.Length; i++)
            {
                Button answerButton = _answerButtons[i];
                Color baseColor = _answerColors[i];

                if (ReferenceEquals(answerButton, button))
                {
                    LockButtonVisual(
                        answerButton,
                        DarkenColor(baseColor, 0.20),
                        Color.White,
                        2,
                        Color.FromArgb(35, 27, 49));
                    answerButton.Text = $"{_symbols[i]}   {_currentOptions[i]}  (Đã chọn)";
                }
                else
                {
                    LockButtonVisual(
                        answerButton,
                        FadeColor(baseColor, 0.65),
                        Color.FromArgb(120, 114, 136),
                        0,
                        Color.Empty);
                }
            }

            AdjustAnswerFonts();
            lblStatus.ForeColor = Color.FromArgb(70, 23, 143);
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
                    lblStatus.ForeColor = Color.FromArgb(198, 28, 52);
                    lblStatus.Text =
                        ketQua?.Message ?? "Không thể gửi đáp án.";

                    return;
                }

                _answerRevealed = true;
                string correctOpt = (ketQua.CorrectOption ?? "").Trim().ToUpperInvariant();
                if (ketQua.IsCorrect && string.IsNullOrEmpty(correctOpt))
                    correctOpt = selectedOption;

                ApplyAnswerResultColors(selectedOption, ketQua.IsCorrect, correctOpt);

                if (ketQua.IsCorrect)
                {
                    SoundEffectService.PlayAnswerCorrect();
                    lblStatus.ForeColor = Color.FromArgb(24, 118, 18);
                    string doubleTag = (ketQua.DoublePointsApplied || _doublePointsActiveForQuestion)
                        ? " (x2 ĐIỂM)"
                        : "";
                    lblStatus.Text =
                        $"Chính xác!{doubleTag} +{ketQua.PointsAwarded:N0} điểm  •  " +
                        $"Tổng điểm: {ketQua.TotalScore:N0}";
                }
                else
                {
                    SoundEffectService.PlayAnswerWrong();
                    lblStatus.ForeColor = Color.FromArgb(198, 28, 52);
                    lblStatus.Text = string.IsNullOrEmpty(correctOpt)
                        ? $"Chưa chính xác! +0 điểm  •  Tổng điểm: {ketQua.TotalScore:N0}"
                        : $"Chưa chính xác! Đáp án đúng là {correctOpt}  •  Tổng điểm: {ketQua.TotalScore:N0}";
                }
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.FromArgb(198, 28, 52);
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
            _activeMysteryBox?.ForceClose();
            questionTimer.Stop();
            if (_selectedOption == null)
                SoundEffectService.PlayTimeUp();
            UpdateTimeBar(0.0);
            pnlTimeBarFill.BackColor = Color.FromArgb(103, 106, 115);

            if (_answerRevealed)
            {
                lblTimerCaption.Text = "CHỜ CÂU TIẾP";
                lblTimerCaption.ForeColor = Color.FromArgb(70, 23, 143);
                return;
            }

            foreach (Button answerButton in _answerButtons)
            {
                LockButtonVisual(
                    answerButton,
                    Color.FromArgb(196, 193, 208),
                    Color.FromArgb(92, 86, 108),
                    0,
                    Color.Empty);
            }

            lblTimerCaption.Text = "HẾT THỜI GIAN";
            lblTimerCaption.ForeColor = Color.FromArgb(226, 27, 60);
            lblStatus.Text = "Hết thời gian! Đang chờ câu hỏi tiếp theo...";
            lblStatus.ForeColor = Color.FromArgb(226, 27, 60);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _activeMysteryBox?.ForceClose();
            SoundEffectService.MuteChanged -= UpdateSoundButtonUi;
            questionTimer.Stop();

            if (_networkService != null)
                _networkService.MessageReceived -= NetworkService_MessageReceived;

            lblQuestion.Font = Font;
            foreach (Button btn in _answerButtons)
                btn.Font = Font;

            foreach (Font f in _questionFonts)
                f.Dispose();
            foreach (Font f in _answerFonts)
                f.Dispose();

            base.OnFormClosed(e);
        }
    }
}
