using System.IO;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmPlayerJoin : Form
    {
        private readonly ClientNetworkService? _networkService;
        public FrmPlayerJoin()
        {
            InitializeComponent();
        }
        public FrmPlayerJoin(ClientNetworkService networkService)
            : this()
        {
            _networkService = networkService;
        }
        private void FrmPlayerJoin_Load(object sender, EventArgs e)
        {

        }
        private void lblSub_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {

        }



        private async void btnJoin_Click(object sender, EventArgs e)
        {
            string playerName = txtPlayerName.Text.Trim();
            string roomCode = txtRoomCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(playerName))
            {
                MessageBox.Show("Vui lòng nhập tên!");
                txtPlayerName.Focus();
                return;
            }
            if (roomCode.Length != 6)
            {
                MessageBox.Show("PIN phải có 6 chữ số!");
                txtRoomCode.Focus();
                return;
            }

            foreach (char kyTu in roomCode)
            {
                if (kyTu < '0' || kyTu > '9')
                {
                    MessageBox.Show("PIN chỉ được chứa chữ số!");
                    txtRoomCode.Focus();
                    return;
                }
            }

            if (_networkService == null)
            {
                MessageBox.Show("Chưa kết nối Server!");
                return;
            }

            btnJoin.Enabled = false;

            try
            {
                var request = new NetworkMessage
                {
                    Type = MessageTypes.JoinRoomRequest,

                    Data = ProtocolJson.ToElement(
                        new JoinRoomRequest
                        {
                            PlayerName = playerName,
                            Pin = roomCode
                        })
                };
                NetworkMessage response =
                    await _networkService.SendRequestAsync(
                        request,
                        MessageTypes.JoinRoomResponse
                    );
                var ketQua =
                    ProtocolJson.ReadData<JoinRoomResponse>(
                        response.Data
                    );

                if (ketQua == null || !ketQua.Success)
                {
                    MessageBox.Show(
                        ketQua?.Message ?? "Không thể tham gia phòng!"
                    );

                    return;
                }
                MessageBox.Show("Tham gia phòng thành công!");
                using FrmLobby lobby =
                    new FrmLobby(
                        playerName,
                        roomCode,
                        _networkService,
                        ketQua.RoomId ?? 0,
                        ketQua.Players);

                Hide();

                try
                {
                    lobby.ShowDialog(this);
                }
                finally
                {
                    if (!IsDisposed)
                        Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tham gia phòng!\n" + ex.Message
                );
            }
            finally
            {
                if (!IsDisposed)
                    btnJoin.Enabled = true;
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmPlayerJoin_Load_1(object sender, EventArgs e)
        {

        }
    }
}
