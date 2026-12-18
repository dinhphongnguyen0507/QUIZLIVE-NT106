using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmHostLeaderboard : Form
    {
        private const float DesignWidth = 1024f;
        private const float DesignHeight = 576f;

        private Bitmap? _backgroundImage;
        private readonly List<PlayerResult> _sortedResults;
        private readonly string _subtitleText;

        public FrmHostLeaderboard()
            : this("Bộ câu hỏi", "------", new List<PlayerResult>())
        {
        }

        public FrmHostLeaderboard(
            string quizTitle,
            string roomPin,
            List<PlayerResult> results)
        {
            InitializeComponent();

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(dgvLeaderboard, true);

            _backgroundImage = Properties.Resources.background_leaderboard;

            _sortedResults = (results ?? new List<PlayerResult>())
                .OrderBy(r => r.Rank > 0 ? r.Rank : int.MaxValue)
                .ThenByDescending(r => r.TotalScore)
                .ThenBy(r => r.PlayerName, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            string title = string.IsNullOrWhiteSpace(quizTitle) ? "Bộ câu hỏi" : quizTitle.Trim();
            string pin = string.IsNullOrWhiteSpace(roomPin) ? "------" : roomPin.Trim();
            _subtitleText = $"{title}  •  PIN: {pin}  •  {_sortedResults.Count} người chơi";

            SetupColumns();
            LoadResults(_sortedResults);
            PositionOverlayControls();

            btnSoundToggle.Click += (s, e) => SoundEffectService.ToggleMute();
            SoundEffectService.MuteChanged += UpdateSoundButtonUi;
            UpdateSoundButtonUi();

            Load += (s, e) =>
            {
                PositionOverlayControls();
                dgvLeaderboard.ClearSelection();
                dgvLeaderboard.CurrentCell = null;
            };

            Shown += (s, e) =>
            {
                dgvLeaderboard.ClearSelection();
                dgvLeaderboard.CurrentCell = null;
                if (_sortedResults.Count > 0)
                    SoundEffectService.PlayVictoryFanfare();
            };

            Resize += (s, e) =>
            {
                PositionOverlayControls();
                Invalidate();
            };
        }

        private void SetupColumns()
        {
            dgvLeaderboard.Columns.Clear();

            var colRank = new DataGridViewTextBoxColumn
            {
                Name = "colRank",
                HeaderText = "Hạng",
                FillWeight = 18,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colRank.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colRank.DefaultCellStyle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);

            var colPlayerName = new DataGridViewTextBoxColumn
            {
                Name = "colPlayerName",
                HeaderText = "Người chơi",
                FillWeight = 56,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colPlayerName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colPlayerName.DefaultCellStyle.Padding = new Padding(14, 0, 0, 0);

            var colTotalScore = new DataGridViewTextBoxColumn
            {
                Name = "colTotalScore",
                HeaderText = "Tổng điểm",
                FillWeight = 26,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colTotalScore.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTotalScore.DefaultCellStyle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);

            dgvLeaderboard.Columns.Add(colRank);
            dgvLeaderboard.Columns.Add(colPlayerName);
            dgvLeaderboard.Columns.Add(colTotalScore);
        }

        private void LoadResults(List<PlayerResult> results)
        {
            dgvLeaderboard.Rows.Clear();

            for (int i = 0; i < results.Count; i++)
            {
                PlayerResult item = results[i];
                int rank = item.Rank > 0 ? item.Rank : i + 1;

                int rowIndex = dgvLeaderboard.Rows.Add(
                    $"#{rank}",
                    item.PlayerName,
                    $"{item.TotalScore:N0} điểm");

                DataGridViewRow row = dgvLeaderboard.Rows[rowIndex];
                if (rank == 1)
                {
                    ApplyPodiumRowStyle(row, Color.FromArgb(104, 48, 176), Color.FromArgb(255, 212, 59));
                }
                else if (rank == 2)
                {
                    ApplyPodiumRowStyle(row, Color.FromArgb(90, 36, 182), Color.FromArgb(228, 222, 255));
                }
                else if (rank == 3)
                {
                    ApplyPodiumRowStyle(row, Color.FromArgb(96, 34, 168), Color.FromArgb(255, 179, 138));
                }
            }

            dgvLeaderboard.ClearSelection();
        }

        private static void ApplyPodiumRowStyle(DataGridViewRow row, Color backColor, Color accentColor)
        {
            row.DefaultCellStyle.BackColor = backColor;
            row.Cells[0].Style.ForeColor = accentColor;
            row.Cells[1].Style.ForeColor = Color.White;
            row.Cells[2].Style.ForeColor = accentColor;
        }

        private Rectangle GetBackgroundRect()
        {
            if (_backgroundImage == null || ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return ClientRectangle;

            float scale = Math.Min(
                (float)ClientSize.Width / _backgroundImage.Width,
                (float)ClientSize.Height / _backgroundImage.Height);

            int drawW = Math.Max(1, (int)Math.Round(_backgroundImage.Width * scale));
            int drawH = Math.Max(1, (int)Math.Round(_backgroundImage.Height * scale));
            int drawX = (ClientSize.Width - drawW) / 2;
            int drawY = (ClientSize.Height - drawH) / 2;

            return new Rectangle(drawX, drawY, drawW, drawH);
        }

        private void PositionOverlayControls()
        {
            Rectangle bg = GetBackgroundRect();
            if (bg.Width <= 0 || bg.Height <= 0)
                return;

            int boardX = bg.X + (int)Math.Round(bg.Width * (76f / DesignWidth));
            int boardY = bg.Y + (int)Math.Round(bg.Height * (262f / DesignHeight));
            int boardW = Math.Max(200, (int)Math.Round(bg.Width * (872f / DesignWidth)));
            int boardH = Math.Max(120, (int)Math.Round(bg.Height * (226f / DesignHeight)));
            dgvLeaderboard.Bounds = new Rectangle(boardX, boardY, boardW, boardH);

            int btnW = Math.Max(96, (int)Math.Round(bg.Width * (126f / DesignWidth)));
            int btnH = Math.Max(32, (int)Math.Round(bg.Height * (38f / DesignHeight)));
            int btnX = bg.X + (int)Math.Round(bg.Width * (948f / DesignWidth)) - btnW;
            int btnY = bg.Y + (int)Math.Round(bg.Height * (516f / DesignHeight));
            btnClose.Bounds = new Rectangle(btnX, btnY, btnW, btnH);

            int soundBtnW = Math.Max(118, (int)Math.Round(bg.Width * (138f / DesignWidth)));
            int gap = Math.Max(8, (int)Math.Round(bg.Width * (10f / DesignWidth)));
            btnSoundToggle.Bounds = new Rectangle(btnX - soundBtnW - gap, btnY, soundBtnW, btnH);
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
                btnSoundToggle.ForeColor = Color.FromArgb(205, 194, 232);
            }
            else
            {
                btnSoundToggle.Text = "Âm thanh: BẬT";
                btnSoundToggle.ForeColor = Color.White;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Rectangle bg = GetBackgroundRect();
            if (bg.Width <= 0 || bg.Height <= 0)
                return;

            if (_backgroundImage != null)
            {
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                e.Graphics.CompositingQuality = CompositingQuality.HighQuality;
                e.Graphics.DrawImage(_backgroundImage, bg);
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            float scale = bg.Width / DesignWidth;

            if (_sortedResults.Count >= 1)
            {
                DrawPodiumBadge(
                    e.Graphics,
                    ScaleRect(bg, 402f, 88f, 220f, 46f),
                    _sortedResults[0],
                    Color.FromArgb(255, 212, 59),
                    Color.FromArgb(205, 42, 10, 108),
                    Color.FromArgb(255, 226, 104),
                    scale);
            }

            if (_sortedResults.Count >= 2)
            {
                DrawPodiumBadge(
                    e.Graphics,
                    ScaleRect(bg, 190f, 127f, 204f, 46f),
                    _sortedResults[1],
                    Color.FromArgb(212, 202, 255),
                    Color.FromArgb(200, 42, 10, 108),
                    Color.FromArgb(228, 222, 255),
                    scale);
            }

            if (_sortedResults.Count >= 3)
            {
                DrawPodiumBadge(
                    e.Graphics,
                    ScaleRect(bg, 631f, 135f, 204f, 46f),
                    _sortedResults[2],
                    Color.FromArgb(255, 148, 108),
                    Color.FromArgb(200, 42, 10, 108),
                    Color.FromArgb(255, 208, 180),
                    scale);
            }

            DrawSubtitlePill(e.Graphics, bg, scale);
        }

        private static RectangleF ScaleRect(Rectangle bg, float x, float y, float w, float h)
        {
            return new RectangleF(
                bg.X + bg.Width * (x / DesignWidth),
                bg.Y + bg.Height * (y / DesignHeight),
                bg.Width * (w / DesignWidth),
                bg.Height * (h / DesignHeight));
        }

        private static void DrawPodiumBadge(
            Graphics g,
            RectangleF rect,
            PlayerResult player,
            Color borderColor,
            Color fillColor,
            Color scoreColor,
            float scale)
        {
            if (rect.Width <= 4f || rect.Height <= 4f)
                return;

            float radius = 10f * scale;
            RectangleF shadowRect = new RectangleF(rect.X, rect.Y + Math.Max(1f, 2f * scale), rect.Width, rect.Height);

            using (GraphicsPath shadowPath = CreateRoundedRectPath(shadowRect, radius))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(110, 14, 2, 42)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            using (GraphicsPath badgePath = CreateRoundedRectPath(rect, radius))
            using (SolidBrush fillBrush = new SolidBrush(fillColor))
            using (Pen borderPen = new Pen(borderColor, Math.Max(1.2f, 2f * scale)))
            {
                g.FillPath(fillBrush, badgePath);
                g.DrawPath(borderPen, badgePath);
            }

            string playerName = string.IsNullOrWhiteSpace(player.PlayerName) ? "---" : player.PlayerName.Trim();
            string scoreText = $"{player.TotalScore:N0} điểm";

            float nameBaseSize = playerName.Length > 14 ? 9.5f : 11.5f;
            float nameFontSize = Math.Max(7f, nameBaseSize * scale);
            float scoreFontSize = Math.Max(6.5f, 9.2f * scale);

            float upperHeight = rect.Height * 0.56f;
            RectangleF nameRect = new RectangleF(rect.X + 8f * scale, rect.Y + 2f * scale, rect.Width - 16f * scale, upperHeight);
            RectangleF nameShadowRect = new RectangleF(nameRect.X, nameRect.Y + 1f, nameRect.Width, nameRect.Height);
            RectangleF scoreRect = new RectangleF(rect.X + 8f * scale, rect.Y + upperHeight - 1f * scale, rect.Width - 16f * scale, rect.Height - upperHeight);

            using (StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                using (Font nameFont = new Font("Segoe UI", nameFontSize, FontStyle.Bold))
                using (SolidBrush textShadowBrush = new SolidBrush(Color.FromArgb(180, 12, 2, 36)))
                using (SolidBrush nameBrush = new SolidBrush(Color.White))
                {
                    g.DrawString(playerName, nameFont, textShadowBrush, nameShadowRect, sf);
                    g.DrawString(playerName, nameFont, nameBrush, nameRect, sf);
                }

                using (Font scoreFont = new Font("Segoe UI", scoreFontSize, FontStyle.Bold))
                using (SolidBrush scoreBrush = new SolidBrush(scoreColor))
                {
                    g.DrawString(scoreText, scoreFont, scoreBrush, scoreRect, sf);
                }
            }
        }

        private void DrawSubtitlePill(Graphics g, Rectangle bg, float scale)
        {
            if (string.IsNullOrWhiteSpace(_subtitleText))
                return;

            float maxWidth = bg.Width * (584f / DesignWidth);
            float pillX = bg.X + bg.Width * (76f / DesignWidth);
            float pillY = bg.Y + bg.Height * (520f / DesignHeight);
            float pillH = Math.Max(20f, bg.Height * (32f / DesignHeight));
            float fontSize = Math.Max(7.5f, 9.5f * scale);

            using (Font pillFont = new Font("Segoe UI", fontSize, FontStyle.Bold))
            using (StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                SizeF measured = g.MeasureString(_subtitleText, pillFont);
                float pillW = Math.Min(maxWidth, measured.Width + 24f * scale);
                if (pillW <= 16f)
                    return;

                RectangleF pillRect = new RectangleF(pillX, pillY, pillW, pillH);
                using (GraphicsPath pillPath = CreateRoundedRectPath(pillRect, pillH / 2f))
                using (SolidBrush pillBrush = new SolidBrush(Color.FromArgb(180, 40, 10, 102)))
                using (Pen pillPen = new Pen(Color.FromArgb(140, 198, 152, 255), Math.Max(1f, 1.2f * scale)))
                {
                    g.FillPath(pillBrush, pillPath);
                    g.DrawPath(pillPen, pillPath);
                }

                RectangleF textRect = new RectangleF(pillRect.X + 10f * scale, pillRect.Y, Math.Max(1f, pillRect.Width - 20f * scale), pillRect.Height);
                using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(238, 230, 255)))
                {
                    g.DrawString(_subtitleText, pillFont, textBrush, textRect, sf);
                }
            }
        }

        private static GraphicsPath CreateRoundedRectPath(RectangleF bounds, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float diameter = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
            if (diameter <= 0.5f)
            {
                path.AddRectangle(bounds);
                return path;
            }

            RectangleF arc = new RectangleF(bounds.Location, new SizeF(diameter, diameter));
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SoundEffectService.MuteChanged -= UpdateSoundButtonUi;
            _backgroundImage?.Dispose();
            _backgroundImage = null;
            base.OnFormClosed(e);
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
