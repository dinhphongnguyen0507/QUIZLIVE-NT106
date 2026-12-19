using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmMysteryBox : Form
    {
        private readonly string[] _slots;
        private readonly HashSet<string> _usedPowerUps;
        private readonly DateTime _questionEndUtc;
        private readonly Func<string, Task<UsePowerUpResponse?>> _onSelectPowerUpAsync;
        private readonly Button[] _boxButtons;

        private bool _isOpening;
        private bool _revealed;
        private bool _closingProgrammatically;

        public UsePowerUpResponse? OpenedResult { get; private set; }

        public FrmMysteryBox()
            : this(
                new[]
                {
                    PowerUpTypes.FiftyFifty,
                    PowerUpTypes.DoublePoints,
                    PowerUpTypes.RandomBonus,
                    PowerUpTypes.RandomPenalty
                },
                new HashSet<string>(StringComparer.OrdinalIgnoreCase),
                DateTime.UtcNow.AddSeconds(10),
                _ => Task.FromResult<UsePowerUpResponse?>(null))
        {
        }

        public FrmMysteryBox(
            string[] shuffledSlots,
            IReadOnlySet<string> usedPowerUps,
            DateTime questionEndUtc,
            Func<string, Task<UsePowerUpResponse?>> onSelectPowerUpAsync)
        {
            if (shuffledSlots == null || shuffledSlots.Length != 4)
                throw new ArgumentException("Phải có đúng 4 hộp quà.", nameof(shuffledSlots));

            InitializeComponent();

            _slots = (string[])shuffledSlots.Clone();
            _usedPowerUps = new HashSet<string>(usedPowerUps, StringComparer.OrdinalIgnoreCase);
            _questionEndUtc = questionEndUtc;
            _onSelectPowerUpAsync = onSelectPowerUpAsync;
            _boxButtons = new[] { btnBox0, btnBox1, btnBox2, btnBox3 };

            for (int i = 0; i < _boxButtons.Length; i++)
            {
                int slotIndex = i;
                _boxButtons[i].Click += async (s, e) => await HandleBoxClickAsync(slotIndex);
                ApplyInitialBoxVisual(_boxButtons[i], i, _slots[i]);
            }

            btnSkip.Click += (s, e) =>
            {
                _closingProgrammatically = true;
                DialogResult = _revealed ? DialogResult.OK : DialogResult.Cancel;
                Close();
            };

            countdownTimer.Tick += CountdownTimer_Tick;
            UpdateCountdownLabel();
            countdownTimer.Start();
        }

        public void ForceClose()
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                if (IsHandleCreated)
                    BeginInvoke(new Action(ForceClose));
                return;
            }

            _closingProgrammatically = true;
            countdownTimer.Stop();
            DialogResult = _revealed ? DialogResult.OK : DialogResult.Cancel;
            Close();
        }

        private void ApplyInitialBoxVisual(Button btn, int index, string powerUpType)
        {
            if (_usedPowerUps.Contains(powerUpType))
            {
                Color usedBg = Color.FromArgb(43, 33, 66);
                btn.Enabled = true;
                btn.TabStop = false;
                btn.Cursor = Cursors.Default;
                btn.BackColor = usedBg;
                btn.ForeColor = Color.FromArgb(168, 156, 198);
                btn.FlatAppearance.BorderColor = Color.FromArgb(88, 72, 122);
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.MouseOverBackColor = usedBg;
                btn.FlatAppearance.MouseDownBackColor = usedBg;
                btn.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
                btn.Text = $"ĐÃ SỬ DỤNG\n\n({GetDisplayName(powerUpType)})";
                return;
            }

            btn.Enabled = true;
            btn.TabStop = true;
            btn.Cursor = Cursors.Hand;
            btn.BackColor = Color.FromArgb(75, 35, 136);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(255, 213, 79);
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 48, 176);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(58, 25, 110);
            btn.Text = $"HỘP QUÀ #{index + 1}\n\n?\n\nNhấn để mở bí ẩn";
        }

        private void CountdownTimer_Tick(object? sender, EventArgs e)
        {
            if (IsDisposed || Disposing || _closingProgrammatically)
                return;

            double remainingSeconds = UpdateCountdownLabel();

            if (!_isOpening && !_revealed && remainingSeconds <= 0.8)
            {
                ForceClose();
            }
        }

        private double UpdateCountdownLabel()
        {
            double remaining = Math.Max(0, (_questionEndUtc - DateTime.UtcNow).TotalSeconds);
            int displaySeconds = (int)Math.Ceiling(remaining);
            lblCountdown.Text = $"{displaySeconds}s";

            if (remaining <= 4.0)
            {
                lblCountdown.BackColor = Color.FromArgb(198, 40, 40);
                lblCountdown.ForeColor = Color.White;
            }
            else
            {
                lblCountdown.BackColor = Color.FromArgb(74, 29, 138);
                lblCountdown.ForeColor = Color.FromArgb(255, 213, 79);
            }

            return remaining;
        }

        private async Task HandleBoxClickAsync(int slotIndex)
        {
            if (_isOpening || _revealed || _closingProgrammatically)
                return;

            string powerUpType = _slots[slotIndex];
            if (_usedPowerUps.Contains(powerUpType))
                return;

            _isOpening = true;
            foreach (Button btn in _boxButtons)
            {
                btn.Cursor = Cursors.Default;
                btn.TabStop = false;
                btn.FlatAppearance.MouseOverBackColor = btn.BackColor;
                btn.FlatAppearance.MouseDownBackColor = btn.BackColor;
            }
            btnSkip.Enabled = false;
            lblFooterMessage.ForeColor = Color.FromArgb(255, 213, 79);
            lblFooterMessage.Text = "Đang mở hộp quà...";

            UsePowerUpResponse? response = null;
            try
            {
                response = await _onSelectPowerUpAsync(powerUpType);
            }
            catch (Exception ex)
            {
                response = new UsePowerUpResponse
                {
                    Success = false,
                    PowerUpType = powerUpType,
                    Message = "Lỗi kết nối: " + ex.Message
                };
            }

            if (IsDisposed || Disposing || _closingProgrammatically)
                return;

            if (response == null || !response.Success)
            {
                _isOpening = false;
                lblFooterMessage.ForeColor = Color.FromArgb(255, 138, 128);
                lblFooterMessage.Text = response?.Message ?? "Không thể mở hộp quà lúc này.";
                await Task.Delay(800);
                if (!IsDisposed && !Disposing && !_closingProgrammatically)
                {
                    _closingProgrammatically = true;
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
                return;
            }

            _isOpening = false;
            _revealed = true;
            OpenedResult = response;

            RevealBoxVisual(_boxButtons[slotIndex], response);

            if (string.Equals(response.PowerUpType, PowerUpTypes.RandomPenalty, StringComparison.OrdinalIgnoreCase))
            {
                SoundEffectService.PlayAnswerWrong();
                lblFooterMessage.ForeColor = Color.FromArgb(255, 138, 128);
            }
            else
            {
                SoundEffectService.PlayMysteryRevealGood();
                lblFooterMessage.ForeColor = Color.FromArgb(105, 240, 174);
            }

            lblFooterMessage.Text = response.Message;
            btnSkip.Text = "Quay lại câu hỏi";
            btnSkip.Enabled = true;

            await Task.Delay(1300);
            if (!IsDisposed && !Disposing && !_closingProgrammatically)
            {
                _closingProgrammatically = true;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private static void RevealBoxVisual(Button btn, UsePowerUpResponse res)
        {
            btn.Enabled = true;
            btn.TabStop = false;
            btn.Cursor = Cursors.Default;
            btn.FlatAppearance.BorderSize = 3;
            btn.ForeColor = Color.White;

            switch (res.PowerUpType.ToUpperInvariant())
            {
                case PowerUpTypes.FiftyFifty:
                    btn.BackColor = Color.FromArgb(19, 104, 206);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(144, 202, 249);
                    btn.Text = "50 : 50\n\nLoại bỏ 2 đáp án sai!";
                    break;

                case PowerUpTypes.DoublePoints:
                    btn.BackColor = Color.FromArgb(200, 138, 0);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(255, 238, 88);
                    btn.Text = "x2 ĐIỂM\n\nNhân đôi điểm câu này!";
                    break;

                case PowerUpTypes.RandomBonus:
                    btn.BackColor = Color.FromArgb(38, 137, 12);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(165, 214, 167);
                    btn.Text = $"+{res.ScoreDelta:N0} ĐIỂM\n\nCộng thẳng điểm thưởng!";
                    break;

                case PowerUpTypes.RandomPenalty:
                    btn.BackColor = Color.FromArgb(198, 40, 40);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(255, 138, 128);
                    btn.Text = res.ScoreDelta < 0
                        ? $"{res.ScoreDelta:N0} ĐIỂM\n\nÔ phạt ngẫu nhiên!"
                        : "Ô TRỪ ĐIỂM\n\nĐiểm hiện tại là 0!";
                    break;
            }

            btn.FlatAppearance.MouseOverBackColor = btn.BackColor;
            btn.FlatAppearance.MouseDownBackColor = btn.BackColor;
        }

        public static string GetDisplayName(string powerUpType) =>
            (powerUpType ?? "").Trim().ToUpperInvariant() switch
            {
                PowerUpTypes.FiftyFifty => "50:50",
                PowerUpTypes.DoublePoints => "x2 Điểm",
                PowerUpTypes.RandomBonus => "+ Điểm ngẫu nhiên",
                PowerUpTypes.RandomPenalty => "- Điểm ngẫu nhiên",
                _ => "Bí ẩn"
            };

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            countdownTimer.Stop();
            base.OnFormClosed(e);
        }
    }
}
