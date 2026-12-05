using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmPlayGame : Form
    {
        // Chỉ dùng cho bản demo. Chưa lấy câu hỏi từ database / Server.
        private sealed record DemoQuestion(string Text, string[] Answers,
            int CorrectIndex, int Seconds);

        private readonly DemoQuestion[] _questions =
        {
            new("What does \"香蕉\" mean?",
                new[] { "banana", "apple", "watermelon", "cherry" }, 0, 15),
            new("Thủ đô của Việt Nam là gì?",
                new[] { "Đà Nẵng", "Hà Nội", "Huế", "TP. Hồ Chí Minh" }, 1, 15),
            new("TCP là viết tắt của cụm từ nào?",
                new[] { "Transfer Control Port", "Total Connection Protocol",
                    "Transmission Control Protocol", "Transport Client Process" }, 2, 20)
        };

        private readonly Button[] _answerButtons;
        private readonly Color[] _answerColors;
        private readonly string[] _symbols = { "▲", "◆", "●", "■" };
        private int _questionIndex;
        private int _remainingSeconds;
        private bool _answered;
        private bool _revealed;
        private bool _started;
        private int _selectedIndex = -1;

        public FrmPlayGame()
        {
            InitializeComponent();
            _answerButtons = new[] { btnAnswerA, btnAnswerB, btnAnswerC, btnAnswerD };
            _answerColors = new[] { btnAnswerA.BackColor, btnAnswerB.BackColor,
                btnAnswerC.BackColor, btnAnswerD.BackColor };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_started) return;
            _started = true;
            LoadQuestion(0);
        }

        private void LoadQuestion(int index)
        {
            questionTimer.Stop();
            _questionIndex = index;
            DemoQuestion question = _questions[index];
            _answered = false;
            _revealed = false;
            _selectedIndex = -1;
            _remainingSeconds = question.Seconds;

            lblQuestionNumber.Text = $"Câu {index + 1} / {_questions.Length}";
            lblQuestion.Text = question.Text;
            lblTimer.Text = _remainingSeconds.ToString();
            lblTimer.BackColor = Color.FromArgb(70, 23, 143);
            lblTimerCaption.Text = "GIÂY CÒN LẠI";
            lblFeedback.Text = "DEMO: bấm một đáp án để mô phỏng lượt trả lời.";
            btnSkip.Text = "Bỏ qua";
            SetAnswerCount(0);
            ShowQuestionImage(null);

            for (int i = 0; i < _answerButtons.Length; i++)
            {
                _answerButtons[i].BackColor = _answerColors[i];
                _answerButtons[i].Text = $"{_symbols[i]}   {question.Answers[i]}";
                _answerButtons[i].Cursor = Cursors.Hand;
            }

            questionTimer.Start();
        }

        // Sau này nhận số lượt trả lời thật từ Server (trên UI thread).
        public void SetAnswerCount(int count)
        {
            lblAnswerCount.Text = Math.Max(0, count).ToString();
        }

        // Form chỉ hiển thị Image. Bên cung cấp Image chịu trách nhiệm Dispose
        // sau khi đã gỡ ảnh khỏi form hoặc đóng form.
        public void ShowQuestionImage(Image? image)
        {
            picQuestion.Image = image;
            lblMediaPlaceholder.Visible = image == null;
            picQuestion.Visible = image != null;
            if (image != null) picQuestion.BringToFront();
            else lblMediaPlaceholder.BringToFront();
        }

        private void questionTimer_Tick(object? sender, EventArgs e)
        {
            if (_revealed) return;
            _remainingSeconds = Math.Max(0, _remainingSeconds - 1);
            lblTimer.Text = _remainingSeconds.ToString();

            if (_remainingSeconds <= 5)
                lblTimer.BackColor = Color.FromArgb(226, 27, 60);

            if (_remainingSeconds == 0)
                RevealAnswer();
        }

        // Nút đáp án trên màn Host chỉ dùng để mô phỏng 1 người chơi offline.
        private void btnAnswer_Click(object? sender, EventArgs e)
        {
            if (!_started || _answered || _revealed ||
                sender is not Button button || button.Tag is not int index)
                return;

            _answered = true;
            _selectedIndex = index;
            button.Text += "  (Đã chọn)";
            SetAnswerCount(1);
            lblFeedback.Text = "Đã ghi nhận 1 lượt trả lời demo. Chờ hết giờ hoặc bấm Bỏ qua.";
            foreach (Button answer in _answerButtons)
                answer.Cursor = Cursors.Default;
        }

        private void RevealAnswer()
        {
            if (_revealed) return;
            _revealed = true;
            questionTimer.Stop();
            DemoQuestion question = _questions[_questionIndex];

            for (int i = 0; i < _answerButtons.Length; i++)
            {
                bool correct = i == question.CorrectIndex;
                _answerButtons[i].Text = $"{_symbols[i]}   {question.Answers[i]}"
                    + (correct ? "  ✓" : "");
                _answerButtons[i].BackColor = correct
                    ? Color.FromArgb(33, 144, 65)
                    : Color.FromArgb(103, 106, 115);
                _answerButtons[i].Cursor = Cursors.Default;
            }

            lblTimerCaption.Text = "ĐÃ KẾT THÚC";
            lblFeedback.Text = _selectedIndex < 0
                ? $"Đáp án đúng: {question.Answers[question.CorrectIndex]}"
                : _selectedIndex == question.CorrectIndex
                    ? "Chính xác!"
                    : $"Chưa đúng. Đáp án: {question.Answers[question.CorrectIndex]}";
            btnSkip.Text = _questionIndex + 1 < _questions.Length
                ? "Tiếp theo" : "Kết thúc";
        }

        private void btnSkip_Click(object? sender, EventArgs e)
        {
            if (!_started) return;
            if (!_revealed)
                RevealAnswer();
            else if (_questionIndex + 1 < _questions.Length)
                LoadQuestion(_questionIndex + 1);
            else
                Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            questionTimer.Stop();
            base.OnFormClosed(e);
        }
    }
}
