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
        private readonly ClientNetworkService? _networkService;
        private readonly Button[] _answerButtons;
        private readonly Color[] _answerColors;
        private readonly string[] _symbols = { "▲", "◆", "●", "■" };

        // Khoa dong bo: cau hoi co the toi tu luong nhan TCP truoc khi form hien len
        private readonly object _sync = new();
        private bool _shown;
        private QuestionMessage? _pendingQuestion;

        private int _currentQuestionId = -1;
        private int _remainingSeconds;
        private int _totalDurationMs;
        private DateTime _questionEndUtc;
        private double _currentTimeRatio;
        private bool _timeUp;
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
            string cleanPin = string.IsNullOrWhiteSpace(roomCode) ? "------" : roomCode.Trim();
            lblPlayerInfo.Text = $"{cleanName}  •  PIN: {cleanPin}";

            // Form tu nhan cau hoi tu Server, khong phu thuoc vao FrmLobby
            if (_networkService != null)
                _networkService.MessageReceived += NetworkService_MessageReceived;
        }

        private void NetworkService_MessageReceived(NetworkMessage message)
        {
            if (message.Type != MessageTypes.QuestionData)
                return;

            try
            {
                QuestionMessage? question =
                    ProtocolJson.ReadData<QuestionMessage>(message.Data);

                if (question != null)
                    DisplayQuestion(question);
            }
            catch
            {
                // Khong de loi giao dien lam dung vong nhan du lieu TCP
            }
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

            questionTimer.Stop();

            int totalSeconds = question.TimeLimitSeconds > 0 ? question.TimeLimitSeconds : 15;
            _totalDurationMs = totalSeconds * 1000;
            _questionEndUtc = DateTime.UtcNow.AddMilliseconds(_totalDurationMs);
            _remainingSeconds = totalSeconds;
            _timeUp = false;
            _selectedOption = null;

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

        private void btnAnswer_Click(object? sender, EventArgs e)
        {
            if (_timeUp || _selectedOption != null || sender is not Button button)
                return;

            _selectedOption = button.Tag as string;
            button.Text += "  (Đã chọn)";

            foreach (Button answerButton in _answerButtons)
            {
                answerButton.Enabled = false;
                answerButton.Cursor = Cursors.Default;
            }

            lblStatus.Text = "Đã chọn đáp án (chưa gửi điểm ở bước này). Chờ hết thời gian...";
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
            questionTimer.Stop();

            if (_networkService != null)
                _networkService.MessageReceived -= NetworkService_MessageReceived;

            base.OnFormClosed(e);
        }
    }
}
