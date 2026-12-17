using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmLichSuTranDau : Form
    {
        private readonly ClientNetworkService? _networkService;
        private bool _isLoading;
        private Point _pressedCell = new(-1, -1);
        private Point _hoveredCell = new(-1, -1);
        private Point _activeButtonCell = new(-1, -1);

        public FrmLichSuTranDau()
            : this(new List<MatchHistoryItem>(), null)
        {
        }

        public FrmLichSuTranDau(List<MatchHistoryItem> matches, ClientNetworkService? networkService = null)
        {
            InitializeComponent();
            _networkService = networkService;

            typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(dgvHistory, true);

            dgvHistory.CellPainting += dgvHistory_CellPainting;
            dgvHistory.CellMouseEnter += dgvHistory_CellMouseEnter;
            dgvHistory.CellMouseLeave += dgvHistory_CellMouseLeave;
            dgvHistory.CellMouseDown += dgvHistory_CellMouseDown;
            dgvHistory.CellMouseUp += dgvHistory_CellMouseUp;
            dgvHistory.MouseLeave += (s, e) => ResetMouseState();

            SetupColumns();
            LoadMatches(matches ?? new List<MatchHistoryItem>());

            Load += (s, e) => ClearGridSelection();
            Shown += (s, e) => ClearGridSelection();
        }

        private void ClearGridSelection()
        {
            dgvHistory.ClearSelection();
            dgvHistory.CurrentCell = null;
        }

        private void SetupColumns()
        {
            dgvHistory.Columns.Clear();

            var colCompletedAt = new DataGridViewTextBoxColumn
            {
                Name = "colCompletedAt",
                HeaderText = "Thời gian",
                FillWeight = 20,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colCompletedAt.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colQuizTitle = new DataGridViewTextBoxColumn
            {
                Name = "colQuizTitle",
                HeaderText = "Tên bộ câu hỏi",
                FillWeight = 30,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colQuizTitle.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colQuizTitle.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            colQuizTitle.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

            var colPin = new DataGridViewTextBoxColumn
            {
                Name = "colPin",
                HeaderText = "Mã PIN",
                FillWeight = 12,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colPin.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPin.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

            var colPlayerCount = new DataGridViewTextBoxColumn
            {
                Name = "colPlayerCount",
                HeaderText = "Người chơi",
                FillWeight = 12,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colPlayerCount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colWinner = new DataGridViewTextBoxColumn
            {
                Name = "colWinner",
                HeaderText = "Hạng 1",
                FillWeight = 16,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colWinner.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colWinner.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            var colView = new DataGridViewButtonColumn
            {
                Name = "colView",
                HeaderText = "Bảng xếp hạng",
                Text = "Xem BXH",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                FillWeight = 10
            };

            dgvHistory.Columns.Add(colCompletedAt);
            dgvHistory.Columns.Add(colQuizTitle);
            dgvHistory.Columns.Add(colPin);
            dgvHistory.Columns.Add(colPlayerCount);
            dgvHistory.Columns.Add(colWinner);
            dgvHistory.Columns.Add(colView);
        }

        private void LoadMatches(List<MatchHistoryItem> matches)
        {
            ResetMouseState();
            dgvHistory.Rows.Clear();

            foreach (MatchHistoryItem item in matches)
            {
                string winnerDisplay = string.IsNullOrWhiteSpace(item.WinnerName)
                    ? "—"
                    : $"{item.WinnerName} ({item.TopScore:N0}đ)";

                int rowIndex = dgvHistory.Rows.Add(
                    item.CompletedAt.ToString("dd/MM/yyyy HH:mm"),
                    item.QuizTitle,
                    item.Pin,
                    $"{item.PlayerCount} người",
                    winnerDisplay);

                dgvHistory.Rows[rowIndex].Tag = item;
            }

            lblEmpty.Visible = matches.Count == 0;
            if (lblEmpty.Visible)
                lblEmpty.BringToFront();

            ClearGridSelection();
        }

        private bool IsButtonColumn(int columnIndex)
        {
            return columnIndex >= 0
                && columnIndex < dgvHistory.ColumnCount
                && dgvHistory.Columns[columnIndex].Name == "colView";
        }

        private void SafeInvalidateCell(Point cell)
        {
            if (cell.X >= 0 && cell.Y >= 0 &&
                cell.X < dgvHistory.ColumnCount &&
                cell.Y < dgvHistory.RowCount)
            {
                dgvHistory.InvalidateCell(cell.X, cell.Y);
            }
        }

        private void ResetMouseState()
        {
            Point oldHover = _hoveredCell;
            Point oldPress = _pressedCell;
            _hoveredCell = new Point(-1, -1);
            _pressedCell = new Point(-1, -1);
            SafeInvalidateCell(oldHover);
            SafeInvalidateCell(oldPress);
            if (!IsDisposed)
                dgvHistory.Cursor = Cursors.Default;
        }

        private void dgvHistory_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !IsButtonColumn(e.ColumnIndex) || e.Graphics == null)
                return;

            e.PaintBackground(e.CellBounds, true);

            Rectangle btnRect = new Rectangle(
                e.CellBounds.X + 8,
                e.CellBounds.Y + 6,
                Math.Max(1, e.CellBounds.Width - 16),
                Math.Max(1, e.CellBounds.Height - 12));

            bool isPressedOrActive =
                (_pressedCell.X == e.ColumnIndex && _pressedCell.Y == e.RowIndex) ||
                (_activeButtonCell.X == e.ColumnIndex && _activeButtonCell.Y == e.RowIndex);
            bool isHovered = _hoveredCell.X == e.ColumnIndex && _hoveredCell.Y == e.RowIndex;

            Color accentColor = Color.FromArgb(70, 23, 143);
            Color fillColor = isPressedOrActive ? accentColor : Color.White;
            Color borderColor = isPressedOrActive || isHovered
                ? accentColor
                : Color.FromArgb(196, 184, 224);
            Color textColor = isPressedOrActive ? Color.White : accentColor;

            using (SolidBrush fillBrush = new SolidBrush(fillColor))
            using (Pen borderPen = new Pen(borderColor, 1f))
            using (Font btnFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            {
                e.Graphics.FillRectangle(fillBrush, btnRect);
                e.Graphics.DrawRectangle(borderPen, btnRect.X, btnRect.Y, btnRect.Width - 1, btnRect.Height - 1);
                TextRenderer.DrawText(
                    e.Graphics,
                    "Xem BXH",
                    btnFont,
                    btnRect,
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }

            e.Handled = true;
        }

        private void dgvHistory_CellMouseEnter(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && IsButtonColumn(e.ColumnIndex))
            {
                Point oldHover = _hoveredCell;
                _hoveredCell = new Point(e.ColumnIndex, e.RowIndex);
                SafeInvalidateCell(oldHover);
                SafeInvalidateCell(_hoveredCell);
                dgvHistory.Cursor = Cursors.Hand;
            }
            else if (_hoveredCell.X >= 0)
            {
                ResetMouseState();
            }
        }

        private void dgvHistory_CellMouseLeave(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && IsButtonColumn(e.ColumnIndex))
            {
                if (_hoveredCell.X == e.ColumnIndex && _hoveredCell.Y == e.RowIndex)
                {
                    Point oldHover = _hoveredCell;
                    _hoveredCell = new Point(-1, -1);
                    SafeInvalidateCell(oldHover);
                    dgvHistory.Cursor = Cursors.Default;
                }

                if (_pressedCell.X == e.ColumnIndex && _pressedCell.Y == e.RowIndex)
                {
                    Point oldPress = _pressedCell;
                    _pressedCell = new Point(-1, -1);
                    SafeInvalidateCell(oldPress);
                }
            }
        }

        private void dgvHistory_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.RowIndex >= 0 && IsButtonColumn(e.ColumnIndex))
            {
                Point oldPress = _pressedCell;
                _pressedCell = new Point(e.ColumnIndex, e.RowIndex);
                SafeInvalidateCell(oldPress);
                SafeInvalidateCell(_pressedCell);
            }
        }

        private void dgvHistory_CellMouseUp(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (_pressedCell.X >= 0)
            {
                Point oldPress = _pressedCell;
                _pressedCell = new Point(-1, -1);
                SafeInvalidateCell(oldPress);
            }
        }

        private async Task OpenMatchLeaderboardAsync(MatchHistoryItem item, int rowIndex)
        {
            if (_isLoading)
                return;

            if (_networkService == null)
            {
                MessageBox.Show("Không tìm thấy kết nối Server!");
                return;
            }

            _isLoading = true;
            int colIndex = dgvHistory.Columns["colView"]?.Index ?? -1;
            _activeButtonCell = colIndex >= 0 && rowIndex >= 0
                ? new Point(colIndex, rowIndex)
                : new Point(-1, -1);
            SafeInvalidateCell(_activeButtonCell);
            dgvHistory.Enabled = false;
            btnRefresh.Enabled = false;

            try
            {
                var request = new NetworkMessage
                {
                    Type = MessageTypes.GetMatchResultsRequest,
                    Data = ProtocolJson.ToElement(new GetMatchResultsRequest
                    {
                        RoomId = item.RoomId
                    })
                };

                NetworkMessage response = await _networkService.SendRequestAsync(
                    request,
                    MessageTypes.GetMatchResultsResponse);

                if (response.Type != MessageTypes.GetMatchResultsResponse)
                {
                    MessageBox.Show("Phản hồi từ Server không hợp lệ!");
                    return;
                }

                GetMatchResultsResponse? res =
                    ProtocolJson.ReadData<GetMatchResultsResponse>(response.Data);

                if (res == null || !res.Success)
                {
                    MessageBox.Show(
                        res?.Message ?? "Không thể tải bảng xếp hạng của trận đấu này!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                using FrmHostLeaderboard leaderboard =
                    new FrmHostLeaderboard(res.QuizTitle, res.Pin, res.Results);
                leaderboard.ShowDialog(this);
            }
            catch (IOException)
            {
                MessageBox.Show(
                    "Mất kết nối đến Server!",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tải bảng xếp hạng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
                Point oldActive = _activeButtonCell;
                _activeButtonCell = new Point(-1, -1);
                if (!IsDisposed)
                {
                    dgvHistory.Enabled = true;
                    btnRefresh.Enabled = true;
                    SafeInvalidateCell(oldActive);
                    ClearGridSelection();
                }
            }
        }

        private async void dgvHistory_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !IsButtonColumn(e.ColumnIndex))
                return;

            if (dgvHistory.Rows[e.RowIndex].Tag is MatchHistoryItem item)
                await OpenMatchLeaderboardAsync(item, e.RowIndex);
        }

        private async void dgvHistory_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvHistory.Rows[e.RowIndex].Tag is MatchHistoryItem item)
                await OpenMatchLeaderboardAsync(item, e.RowIndex);
        }

        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            if (_isLoading)
                return;

            if (_networkService == null)
            {
                MessageBox.Show("Không tìm thấy kết nối Server!");
                return;
            }

            _isLoading = true;
            dgvHistory.Enabled = false;
            btnRefresh.Enabled = false;

            try
            {
                var request = new NetworkMessage
                {
                    Type = MessageTypes.GetMatchHistoryRequest,
                    Data = ProtocolJson.ToElement(new { })
                };

                NetworkMessage response = await _networkService.SendRequestAsync(
                    request,
                    MessageTypes.GetMatchHistoryResponse);

                if (response.Type != MessageTypes.GetMatchHistoryResponse)
                {
                    MessageBox.Show("Phản hồi từ Server không hợp lệ!");
                    return;
                }

                GetMatchHistoryResponse? res =
                    ProtocolJson.ReadData<GetMatchHistoryResponse>(response.Data);

                if (res == null || !res.Success)
                {
                    MessageBox.Show(
                        res?.Message ?? "Không thể tải lịch sử trận đấu!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                LoadMatches(res.Matches);
            }
            catch (IOException)
            {
                MessageBox.Show(
                    "Mất kết nối đến Server!",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tải lịch sử trận đấu:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
                if (!IsDisposed)
                {
                    dgvHistory.Enabled = true;
                    btnRefresh.Enabled = true;
                    ClearGridSelection();
                }
            }
        }
    }
}
