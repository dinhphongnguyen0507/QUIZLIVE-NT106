using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared;
using QUIZLIVE.shared.BoCauHoi;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmDanhSachPhong : Form
    {
        private readonly ClientNetworkService? _networkService;
        private readonly List<BoCauHoiQuiz> _danhSachPhong;
        private Point _pressedCell = new(-1, -1);
        private Point _hoveredCell = new(-1, -1);
        private Point _activeButtonCell = new(-1, -1);

        public FrmDanhSachPhong()
        {
            InitializeComponent();
            _danhSachPhong = new List<BoCauHoiQuiz>();
            InitializeGridBehavior();
        }

        public FrmDanhSachPhong(List<BoCauHoiQuiz> danhSachPhong, ClientNetworkService? networkService = null)
        {
            InitializeComponent();
            _danhSachPhong = danhSachPhong ?? new List<BoCauHoiQuiz>();
            _networkService = networkService;
            InitializeGridBehavior();
            SetUpDataGridView();
            LoadData();
        }

        private void InitializeGridBehavior()
        {
            typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(dgvDanhSachPhong, true);

            dgvDanhSachPhong.DataBindingComplete += (s, e) => ClearGridSelection();
            dgvDanhSachPhong.CellPainting += dgvDanhSachPhong_CellPainting;
            dgvDanhSachPhong.CellMouseEnter += dgvDanhSachPhong_CellMouseEnter;
            dgvDanhSachPhong.CellMouseLeave += dgvDanhSachPhong_CellMouseLeave;
            dgvDanhSachPhong.CellMouseDown += dgvDanhSachPhong_CellMouseDown;
            dgvDanhSachPhong.CellMouseUp += dgvDanhSachPhong_CellMouseUp;
            dgvDanhSachPhong.MouseLeave += (s, e) => ResetMouseState();

            Shown += (s, e) => ClearGridSelection();
        }

        private void ClearGridSelection()
        {
            dgvDanhSachPhong.ClearSelection();
            dgvDanhSachPhong.CurrentCell = null;
        }

        private void FrmDanhSachPhong_Load(object sender, EventArgs e)
        {
            ClearGridSelection();
        }

        public void SetUpDataGridView()
        {
            dgvDanhSachPhong.AutoGenerateColumns = false;
            dgvDanhSachPhong.AllowUserToAddRows = false;
            dgvDanhSachPhong.ReadOnly = true;
            dgvDanhSachPhong.RowHeadersVisible = false;
            dgvDanhSachPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSachPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSachPhong.RowTemplate.Height = 44;
            dgvDanhSachPhong.Columns.Clear();

            var colRoomName = new DataGridViewTextBoxColumn
            {
                Name = "colRoomName",
                HeaderText = "Tên bộ câu hỏi",
                DataPropertyName = "RoomName",
                FillWeight = 50,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colRoomName.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            colRoomName.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvDanhSachPhong.Columns.Add(colRoomName);

            var colTrangThai = new DataGridViewTextBoxColumn
            {
                Name = "colTrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "trangthaiState",
                FillWeight = 20,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colTrangThai.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTrangThai.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDanhSachPhong.Columns.Add(colTrangThai);

            OptionStart();
            OptionManage();
        }

        private void LoadData()
        {
            ResetMouseState();
            dgvDanhSachPhong.DataSource = null;
            if (_danhSachPhong.Count > 0)
            {
                dgvDanhSachPhong.DataSource = new List<BoCauHoiQuiz>(_danhSachPhong);
            }
            ClearGridSelection();
        }

        private void OptionStart()
        {
            var btnStart = new DataGridViewButtonColumn
            {
                Name = "ColumnStart",
                HeaderText = "Bắt đầu",
                Text = "Bắt đầu",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                FillWeight = 15
            };
            btnStart.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDanhSachPhong.Columns.Add(btnStart);
        }

        private void OptionManage()
        {
            var btnManage = new DataGridViewButtonColumn
            {
                Name = "ColumnManage",
                HeaderText = "Thao tác",
                Text = "Manage",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                FillWeight = 15
            };
            btnManage.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDanhSachPhong.Columns.Add(btnManage);
        }

        private bool IsButtonColumn(int columnIndex)
        {
            if (columnIndex < 0 || columnIndex >= dgvDanhSachPhong.ColumnCount)
                return false;

            string name = dgvDanhSachPhong.Columns[columnIndex].Name;
            return name == "ColumnStart" || name == "ColumnManage";
        }

        private void SafeInvalidateCell(Point cell)
        {
            if (cell.X >= 0 && cell.Y >= 0 &&
                cell.X < dgvDanhSachPhong.ColumnCount &&
                cell.Y < dgvDanhSachPhong.RowCount)
            {
                dgvDanhSachPhong.InvalidateCell(cell.X, cell.Y);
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
                dgvDanhSachPhong.Cursor = Cursors.Default;
        }

        private void dgvDanhSachPhong_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !IsButtonColumn(e.ColumnIndex) || e.Graphics == null)
                return;

            e.PaintBackground(e.CellBounds, true);

            Rectangle btnRect = new Rectangle(
                e.CellBounds.X + 8,
                e.CellBounds.Y + 6,
                Math.Max(1, e.CellBounds.Width - 16),
                Math.Max(1, e.CellBounds.Height - 12));

            bool isStart = dgvDanhSachPhong.Columns[e.ColumnIndex].Name == "ColumnStart";
            string text = isStart ? "Bắt đầu" : "Manage";
            Color accentColor = isStart
                ? Color.FromArgb(70, 23, 143)
                : Color.FromArgb(19, 104, 206);
            Color idleBorderColor = isStart
                ? Color.FromArgb(196, 184, 224)
                : Color.FromArgb(168, 200, 238);

            bool isPressedOrActive =
                (_pressedCell.X == e.ColumnIndex && _pressedCell.Y == e.RowIndex) ||
                (_activeButtonCell.X == e.ColumnIndex && _activeButtonCell.Y == e.RowIndex);
            bool isHovered = _hoveredCell.X == e.ColumnIndex && _hoveredCell.Y == e.RowIndex;

            Color fillColor = isPressedOrActive ? accentColor : Color.White;
            Color borderColor = isPressedOrActive || isHovered ? accentColor : idleBorderColor;
            Color textColor = isPressedOrActive ? Color.White : accentColor;

            using (SolidBrush fillBrush = new SolidBrush(fillColor))
            using (Pen borderPen = new Pen(borderColor, 1f))
            using (Font btnFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            {
                e.Graphics.FillRectangle(fillBrush, btnRect);
                e.Graphics.DrawRectangle(borderPen, btnRect.X, btnRect.Y, btnRect.Width - 1, btnRect.Height - 1);
                TextRenderer.DrawText(
                    e.Graphics,
                    text,
                    btnFont,
                    btnRect,
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }

            e.Handled = true;
        }

        private void dgvDanhSachPhong_CellMouseEnter(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && IsButtonColumn(e.ColumnIndex))
            {
                Point oldHover = _hoveredCell;
                _hoveredCell = new Point(e.ColumnIndex, e.RowIndex);
                SafeInvalidateCell(oldHover);
                SafeInvalidateCell(_hoveredCell);
                dgvDanhSachPhong.Cursor = Cursors.Hand;
            }
            else if (_hoveredCell.X >= 0)
            {
                ResetMouseState();
            }
        }

        private void dgvDanhSachPhong_CellMouseLeave(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && IsButtonColumn(e.ColumnIndex))
            {
                if (_hoveredCell.X == e.ColumnIndex && _hoveredCell.Y == e.RowIndex)
                {
                    Point oldHover = _hoveredCell;
                    _hoveredCell = new Point(-1, -1);
                    SafeInvalidateCell(oldHover);
                    dgvDanhSachPhong.Cursor = Cursors.Default;
                }

                if (_pressedCell.X == e.ColumnIndex && _pressedCell.Y == e.RowIndex)
                {
                    Point oldPress = _pressedCell;
                    _pressedCell = new Point(-1, -1);
                    SafeInvalidateCell(oldPress);
                }
            }
        }

        private void dgvDanhSachPhong_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.RowIndex >= 0 && IsButtonColumn(e.ColumnIndex))
            {
                Point oldPress = _pressedCell;
                _pressedCell = new Point(e.ColumnIndex, e.RowIndex);
                SafeInvalidateCell(oldPress);
                SafeInvalidateCell(_pressedCell);
            }
        }

        private void dgvDanhSachPhong_CellMouseUp(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (_pressedCell.X >= 0)
            {
                Point oldPress = _pressedCell;
                _pressedCell = new Point(-1, -1);
                SafeInvalidateCell(oldPress);
            }
        }

        private async void dgvDanhSachPhong_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string tenCot = dgvDanhSachPhong.Columns[e.ColumnIndex].Name;
            var selectedRow = dgvDanhSachPhong.Rows[e.RowIndex].DataBoundItem as BoCauHoiQuiz;

            if (selectedRow == null)
                return;

            if (tenCot == "ColumnStart")
            {
                if (_networkService == null)
                {
                    MessageBox.Show("Không tìm thấy kết nối Server!");
                    return;
                }

                if (selectedRow.QuizId <= 0)
                {
                    MessageBox.Show("Mã bộ câu hỏi không hợp lệ!");
                    return;
                }

                string? maPin = null;

                _activeButtonCell = new Point(e.ColumnIndex, e.RowIndex);
                SafeInvalidateCell(_activeButtonCell);
                dgvDanhSachPhong.Enabled = false;

                try
                {
                    var reqTaoPhong = new NetworkMessage
                    {
                        Type = MessageTypes.CreateRoomRequest,
                        Data = ProtocolJson.ToElement(new CreateRoomRequest
                        {
                            QuizSetId = selectedRow.QuizId
                        })
                    };

                    NetworkMessage response = await _networkService.SendRequestAsync(
                        reqTaoPhong,
                        MessageTypes.CreateRoomResponse
                    );

                    if (response.Type != MessageTypes.CreateRoomResponse)
                    {
                        MessageBox.Show("Phản hồi từ Server không hợp lệ!");
                        return;
                    }

                    var ketQuaTaoPhong =
                        ProtocolJson.ReadData<CreateRoomResponse>(response.Data);

                    if (ketQuaTaoPhong == null || !ketQuaTaoPhong.Success ||
                        string.IsNullOrWhiteSpace(ketQuaTaoPhong.Pin))
                    {
                        MessageBox.Show(
                            ketQuaTaoPhong?.Message ?? "Tạo phòng thất bại!",
                            "Tạo phòng thất bại",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    int roomId = ketQuaTaoPhong.RoomId ?? 0;
                    maPin = ketQuaTaoPhong.Pin;

                    using (FrmHostWaitingRoom lobby =
                        new FrmHostWaitingRoom(selectedRow, _networkService, roomId, ketQuaTaoPhong.QuestionCount))
                    {
                        lobby.SetRoomPin(maPin);
                        lobby.ShowDialog(this);
                    }
                }
                catch (IOException)
                {
                    MessageBox.Show(
                        "Mất kết nối đến Server, không thể tạo phòng!",
                        "Lỗi kết nối",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể tạo phòng!\n" + ex.Message,
                        "Lỗi kết nối",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }
                finally
                {
                    Point oldActive = _activeButtonCell;
                    _activeButtonCell = new Point(-1, -1);
                    if (!IsDisposed)
                    {
                        dgvDanhSachPhong.Enabled = true;
                        SafeInvalidateCell(oldActive);
                        ClearGridSelection();
                    }
                }

                return;
            }

            if (tenCot != "ColumnManage")
                return;

            _activeButtonCell = new Point(e.ColumnIndex, e.RowIndex);
            SafeInvalidateCell(_activeButtonCell);

            try
            {
                if (_networkService != null && selectedRow.QuizId > 0)
                {
                    dgvDanhSachPhong.Enabled = false;

                    try
                    {
                        var req = new NetworkMessage
                        {
                            Type = MessageTypes.GetMyDetailQuestionRequest,
                            Data = ProtocolJson.ToElement(new GetMyDetailQuestionRequest
                            {
                                GetQuizID = selectedRow.QuizId
                            })
                        };

                        NetworkMessage response = await _networkService.SendRequestAsync(
                            req,
                            MessageTypes.GetMyDetailQuestionResponse
                        );

                        var dataAfterResponse =
                            ProtocolJson.ReadData<GetMyDetailQuestionResponse>(response.Data);

                        if (dataAfterResponse == null || !dataAfterResponse.Success)
                        {
                            MessageBox.Show(
                                dataAfterResponse?.Message ??
                                "Lỗi khi tải chi tiết câu hỏi từ server!"
                            );
                            return;
                        }

                        selectedRow.listCauHoi =
                            dataAfterResponse.Questions ?? new List<ChiTietCauHoi>();
                    }
                    catch (IOException)
                    {
                        MessageBox.Show("Lỗi kết nối mạng (IO)!");
                        return;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi kết nối server:\n" + ex.Message);
                        return;
                    }
                    finally
                    {
                        if (!IsDisposed)
                            dgvDanhSachPhong.Enabled = true;
                    }
                }

                using (FrmTaoCauHoi formManage =
                    new FrmTaoCauHoi(selectedRow, _networkService))
                {
                    if (formManage.ShowDialog() == DialogResult.OK)
                    {
                        dgvDanhSachPhong.Refresh();
                    }
                }
            }
            finally
            {
                Point oldActive = _activeButtonCell;
                _activeButtonCell = new Point(-1, -1);
                if (!IsDisposed)
                {
                    SafeInvalidateCell(oldActive);
                    ClearGridSelection();
                }
            }
        }
    }
}
