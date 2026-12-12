using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmLobby : Form
    {
        private string _roomCode = "------";
        private string _playerName = "";
        private readonly ClientNetworkService? _networkService;
        private readonly int _roomId;
        private bool _leaveSent;

        public FrmLobby() : this("Player", "------")
        {
        }

        public FrmLobby(
            string playerName,
            string roomCode,
            ClientNetworkService? networkService = null,
            int roomId = 0,
            IEnumerable<string>? initialPlayers = null)
        {
            InitializeComponent();

            _playerName = playerName.Trim();
            _networkService = networkService;
            _roomId = roomId;

            SetRoomCode(roomCode);
            lblLobbyTitle.Text = "THÔNG TIN PHÒNG";
            lblLobbyHint.Text = $"Xin chào {_playerName}!";

            if (initialPlayers != null)
            {
                SetPlayers(initialPlayers);
            }
            else
            {
                SetPlayers(Array.Empty<string>());
                lblWaiting.Text = "Chưa xác nhận phòng với Server.";
            }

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
        public void SetRoomCode(string roomCode)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(roomCode);
            _roomCode = roomCode.Trim();
            lblRoomCode.Text = _roomCode.Length == 6
                ? _roomCode.Insert(3, " ")
                : _roomCode;
        }
        public void SetPlayers(IEnumerable<string> players)
        {
            ArgumentNullException.ThrowIfNull(players);
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                List<string> snapshot = new(players);
                if (IsHandleCreated)
                    BeginInvoke(new Action(() => SetPlayers(snapshot)));
                return;
            }

            flpPlayers.SuspendLayout();
            try
            {
                
                while (flpPlayers.Controls.Count > 0)
                    flpPlayers.Controls[0].Dispose();

                int count = 0;
                foreach (string player in players)
                {
                    if (string.IsNullOrWhiteSpace(player))
                        continue;

                    count++;
                   
                    Label card = new Label
                    {
                        Text = $"{count:00}   {player.Trim()}",
                        TextAlign = ContentAlignment.MiddleLeft,
                        Padding = new Padding(LogicalToDeviceUnits(12), 0, 0, 0),
                        Size = new Size(LogicalToDeviceUnits(182), LogicalToDeviceUnits(58)),
                        Margin = new Padding(LogicalToDeviceUnits(6)),
                        BackColor = Color.FromArgb(83, 38, 153),
                        ForeColor = Color.White,
                        AutoEllipsis = true,
                        AccessibleName = player.Trim()
                    };
                    flpPlayers.Controls.Add(card);
                }

                lblPlayerCount.Text = $"{count} người chơi";

                lblWaiting.Text = count == 0
                    ? "Đang chờ những người chơi khác..."
                    : "Bạn đã ở trong phòng. Vui lòng chờ Host!";
            }
            finally
            {
                flpPlayers.ResumeLayout();
            }
        }

        private void btnCopyPin_Click(object? sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(_roomCode);
                MessageBox.Show(this, "Đã sao chép mã phòng!", "QuizLive");
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(this, "Không thể sao chép. Vui lòng thử lại.", "QuizLive");
            }
        }

        

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_networkService != null)
            {
                _networkService.MessageReceived -= NetworkService_MessageReceived;
            }

            if (!_leaveSent && _networkService != null)
            {
                _leaveSent = true;
                _ = SendLeaveRoomAsync(_networkService);
            }

            base.OnFormClosing(e);
        }

        private static async Task SendLeaveRoomAsync(ClientNetworkService networkService)
        {
            try
            {
                var request = new NetworkMessage
                {
                    Type = MessageTypes.LeaveRoomRequest,
                    Data = ProtocolJson.ToElement(new { })
                };

                await networkService.SendRequestAsync(
                    request,
                    MessageTypes.LeaveRoomResponse
                );
            }
            catch
            {
                // Bo qua loi neu ket noi da ngat
            }
        }
    }
}
