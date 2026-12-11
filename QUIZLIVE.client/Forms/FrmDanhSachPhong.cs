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
            dgvDanhSachPhong.RowTemplate.Height = 40;
            dgvDanhSachPhong.Columns.Clear();

            dgvDanhSachPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRoomName",
                HeaderText = "Tên phòng",
                DataPropertyName = "RoomName"
            });

            dgvDanhSachPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaPin",
                HeaderText = "Mã PIN",
                DataPropertyName = "MaPin"
            });

            dgvDanhSachPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoNguoi",
                HeaderText = "Người tham gia",
                DataPropertyName = "SoNguoi"
            });

            dgvDanhSachPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "trangthaiState"
            });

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
                Width = 100
            };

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
                Width = 90
            };
            dgvDanhSachPhong.Columns.Add(btnManage);
        }


        private async void dgvDanhSachPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra người dùng có bấm vào một dòng hợp lệ không
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // Lấy tên cột vừa được bấm
            string tenCot = dgvDanhSachPhong.Columns[e.ColumnIndex].Name;

            // Lấy bộ câu hỏi của dòng được chọn
            var selectedRow = dgvDanhSachPhong.Rows[e.RowIndex].DataBoundItem as BoCauHoiQuiz;

            if (selectedRow == null)
                return;

            // TRƯỜNG HỢP 1: Bấm nút Bắt đầu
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

                // Khóa bảng trong lúc chờ Server để tránh bấm nhiều lần
                dgvDanhSachPhong.Enabled = false;

                try
                {
                    // Gửi yêu cầu tạo phòng kèm QuizSetId của bộ câu hỏi được chọn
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

                    // Chỉ nhận PIN khi Server báo tạo phòng thành công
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

                    maPin = ketQuaTaoPhong.Pin;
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

                // Mở phòng chờ và hiển thị PIN thật do Server tạo
                using (FrmHostWaitingRoom lobby = new FrmHostWaitingRoom(selectedRow))
                {
                    lobby.SetRoomPin(maPin);
                    lobby.ShowDialog(this);
                }

                return;
            }

            // TRƯỜNG HỢP 2: Bấm nút Manage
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