using System;
using System.Collections.Generic;
using System.IO;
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

        public FrmDanhSachPhong()
        {
            InitializeComponent();
            _danhSachPhong = new List<BoCauHoiQuiz>();
        }

        public FrmDanhSachPhong(List<BoCauHoiQuiz> danhSachPhong, ClientNetworkService? networkService = null)
        {
            InitializeComponent();
            _danhSachPhong = danhSachPhong ?? new List<BoCauHoiQuiz>();
            _networkService = networkService;
            SetUpDataGridView();
            LoadData();
        }

        private void FrmDanhSachPhong_Load(object sender, EventArgs e)
        {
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
                FillWeight = 50
            };
            colRoomName.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            colRoomName.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            dgvDanhSachPhong.Columns.Add(colRoomName);

            var colTrangThai = new DataGridViewTextBoxColumn
            {
                Name = "colTrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "trangthaiState",
                FillWeight = 20
            };
            colTrangThai.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTrangThai.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDanhSachPhong.Columns.Add(colTrangThai);

            OptionStart();
            OptionManage();
        }

        private void LoadData()
        {
            dgvDanhSachPhong.DataSource = null;
            if (_danhSachPhong.Count > 0)
            {
                dgvDanhSachPhong.DataSource = new List<BoCauHoiQuiz>(_danhSachPhong);
            }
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
            btnStart.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(70, 23, 143);
            btnStart.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            btnStart.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(93, 46, 168);
            btnStart.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            btnStart.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnStart.DefaultCellStyle.Padding = new Padding(6, 5, 6, 5);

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
            btnManage.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(19, 104, 206);
            btnManage.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            btnManage.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(30, 120, 224);
            btnManage.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            btnManage.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnManage.DefaultCellStyle.Padding = new Padding(6, 5, 6, 5);

            dgvDanhSachPhong.Columns.Add(btnManage);
        }


        private async void dgvDanhSachPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
                        new FrmHostWaitingRoom(selectedRow, _networkService, roomId))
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
                    if (!IsDisposed)
                        dgvDanhSachPhong.Enabled = true;
                }

                
                return;
            }

            
            if (tenCot != "ColumnManage")
                return;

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

    }
}