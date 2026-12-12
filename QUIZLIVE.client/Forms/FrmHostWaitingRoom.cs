
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.BoCauHoi;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmHostWaitingRoom : Form
    {
        private string _maPin;
        private int _quizSetId;
        private int _roomId;
        private readonly ClientNetworkService? _networkService;
        private readonly List<string> _danhSachPlayer = new();

        public FrmHostWaitingRoom()
            : this("Bộ câu hỏi", "------")
        {
        }

        public FrmHostWaitingRoom(
            string tenBoCauHoi,
            string maPin = "------")
        {
            InitializeComponent();

            _maPin = maPin;

            lblTenBoCauHoi.Text = tenBoCauHoi;
            lblPin.Text = maPin;

            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;

            KeyPreview = true;

            btnClose.Click += (s, e) => Close();
            btnCopyPin.Click += BtnCopyPin_Click;
            btnStart.Click += BtnStart_Click;

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    Close();
            };
        }
        public FrmHostWaitingRoom(BoCauHoiQuiz boCauHoi) : this(boCauHoi.RoomName, "------")
        {
            _quizSetId = boCauHoi.QuizId;
        }

        public FrmHostWaitingRoom(
            BoCauHoiQuiz boCauHoi,
            ClientNetworkService? networkService,
            int roomId) : this(boCauHoi)
        {
            _networkService = networkService;
            _roomId = roomId;

            if (_networkService != null)
            {
                _networkService.MessageReceived += NetworkService_MessageReceived;
            }
        }

        private void NetworkService_MessageReceived(NetworkMessage message)
        {
            if (message.Type != MessageTypes.RoomPlayersUpdated)
                return;

            RoomPlayersUpdatedMessage? data =
                ProtocolJson.ReadData<RoomPlayersUpdatedMessage>(message.Data);

            if (data == null)
                return;

            if (_roomId > 0 && data.RoomId != _roomId)
                return;

            SetPlayers(data.Players);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_networkService != null)
            {
                _networkService.MessageReceived -= NetworkService_MessageReceived;
            }

            base.OnFormClosed(e);
        }
        public void SetRoomPin(string maPin)
        {
            _maPin = maPin;
            lblPin.Text = maPin;
        }

        public void SetPlayers(IEnumerable<string> danhSach)
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                List<string> ds = new(danhSach);

                if (IsHandleCreated)
                    BeginInvoke(new Action(() => SetPlayers(ds)));

                return;
            }

            _danhSachPlayer.Clear();
            _danhSachPlayer.AddRange(danhSach);

            flpPlayers.Controls.Clear();

            lblPlayerCount.Text = _danhSachPlayer.Count.ToString();
            lblPlayerTitle.Text =
                $"NGƯỜI THAM GIA ({_danhSachPlayer.Count})";

            if (_danhSachPlayer.Count == 0)
            {
                flpPlayers.Controls.Add(lblPlayerEmpty);
                return;
            }

            foreach (string tenPlayer in _danhSachPlayer)
            {
                Label lblPlayer = new Label
                {
                    Text = tenPlayer,
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(38, 38, 38),
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Size = new Size(
                        Math.Max(150, flpPlayers.ClientSize.Width - 25),
                        48),
                    Margin = new Padding(2, 4, 2, 4),
                    Padding = new Padding(12, 0, 0, 0)
                };

                flpPlayers.Controls.Add(lblPlayer);
            }
        }

        private void BtnCopyPin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_maPin) ||
                _maPin == "------")
            {
                MessageBox.Show("Phòng chưa được cấp mã PIN.");
                return;
            }

            Clipboard.SetText(_maPin);

            MessageBox.Show("Đã sao chép mã PIN.");
        }


        private async void BtnStart_Click(object sender, EventArgs e)
        {
            if (_danhSachPlayer.Count == 0)
            {
                MessageBox.Show("Chưa có người chơi tham gia phòng.");
                return;
            }

            if (_networkService == null || _roomId <= 0)
            {
                MessageBox.Show("Không tìm thấy kết nối hoặc mã phòng.");
                return;
            }

            btnStart.Enabled = false;

            bool batDauThanhCong = false;

            try
            {
                var request = new NetworkMessage
                {
                    Type = MessageTypes.StartGameRequest,

                    Data = ProtocolJson.ToElement(
                        new StartGameRequest
                        {
                            RoomId = _roomId
                        })
                };
                NetworkMessage response =
                    await _networkService.SendRequestAsync(
                        request,
                        MessageTypes.StartGameResponse
                    );
                StartGameResponse? ketQua =
                    ProtocolJson.ReadData<StartGameResponse>(
                        response.Data
                    );

                if (ketQua == null || !ketQua.Success)
                {
                    MessageBox.Show(
                        ketQua?.Message ?? "Không thể bắt đầu trò chơi."
                    );

                    return;
                }

                batDauThanhCong = true;
                btnStart.Text = "ĐÃ BẮT ĐẦU";

                MessageBox.Show(
                    "Phòng đã chuyển sang trạng thái Playing.\n" +
                    "Các Player đã nhận được thông báo.",
                    "QuizLive"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi bắt đầu trò chơi:\n" + ex.Message
                );
            }
            finally
            {
                if (!batDauThanhCong && !IsDisposed)
                    btnStart.Enabled = true;
            }
        }

    }
}
