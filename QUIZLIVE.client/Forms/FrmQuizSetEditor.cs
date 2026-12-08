using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using QUIZLIVE.shared;
using QUIZLIVE.shared.BoCauHoi;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Messages;


namespace QUIZLIVE.client.Forms
{
    public partial class FrmQuizSetEditor : Form
    {
        public int? QuizSetIdDaTao { get; private set; }
        private ClientNetworkService? _networkService;
        public FrmQuizSetEditor()
        {
            InitializeComponent();
        }

        public FrmQuizSetEditor(ClientNetworkService networkService)
            : this()
        {
            _networkService = networkService;
        }
        public event Action<BoCauHoiQuiz> OnQuizCreated;

        private void lblLogo_Click(object sender, EventArgs e)
        {

        }


        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {

        }

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            
            string tenBoCauHoi = txtTitle.Text.Trim();
            string moTa = txtDescription.Text.Trim();

            
            if (string.IsNullOrWhiteSpace(tenBoCauHoi))
            {
                MessageBox.Show("Vui long nhap ten bo cau hoi!");
                txtTitle.Focus();
                return;
            }

            
            if (_networkService == null)
            {
                MessageBox.Show("Khong tim thay ket noi Server!");
                return;
            }

            
            if (QuizSetIdDaTao.HasValue)
            {
                MessageBox.Show(
                    $"Bo cau hoi da duoc luu. QuizSetId = {QuizSetIdDaTao}"
                );
                return;
            }

            btnNext.Enabled = false;

            try
            {
                
                CreateQuizSetRequest requestData =
                    new CreateQuizSetRequest
                    {
                        Title = tenBoCauHoi,
                        Description = moTa
                    };

                
                NetworkMessage request = new NetworkMessage
                {
                    Type = MessageTypes.CreateQuizSetRequest,
                    Data = ProtocolJson.ToElement(requestData)
                };

                
                NetworkMessage response =
                    await _networkService.SendRequestAsync(
                        request,
                        MessageTypes.CreateQuizSetResponse
                    );

                
                if (response.Type != MessageTypes.CreateQuizSetResponse)
                {
                    MessageBox.Show(
                        "Server tra ve phan hoi khong hop le!"
                    );
                    return;
                }

                
                CreateQuizSetResponse? ketQua =
                    ProtocolJson.ReadData<CreateQuizSetResponse>(
                        response.Data
                    );

                if (ketQua == null || !ketQua.Success ||
                    !ketQua.QuizSetId.HasValue)
                {
                    MessageBox.Show(
                        ketQua?.Message ?? "Khong the tao bo cau hoi!"
                    );
                    return;
                }

                // Luu lai ma bo cau hoi tu SQL Server
                QuizSetIdDaTao = ketQua.QuizSetId.Value;

                // Tao doi tuong bo cau hoi de chuyen sang form nhap cau hoi
                BoCauHoiQuiz boDe = new BoCauHoiQuiz
                {
                    QuizId = QuizSetIdDaTao.Value,
                    RoomName = tenBoCauHoi,
                    MoTa = moTa ?? "",
                    MaPin = "",
                    MaxPlayer = 0,
                    state = "Draft"
                };

                
                this.Hide();

                
                using (FrmTaoCauHoi formTaoCauHoi = new FrmTaoCauHoi(boDe,_networkService))
                {
                    DialogResult ketQuaNhap = formTaoCauHoi.ShowDialog();

                    
                    this.Show();

                    if (ketQuaNhap == DialogResult.OK)
                    {
                        BoCauHoiQuiz boDeHoanThanh = formTaoCauHoi.QuizFinish;

                        MessageBox.Show(
                            $"Da nhap {boDeHoanThanh.listCauHoi.Count} cau hoi!\n" +
                            $"QuizSetId: {boDeHoanThanh.QuizId}\n\n" +
                            "Buoc tiep theo se luu cac cau hoi nay vao SQL Server.",
                            "Thong bao",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi khi tao bo cau hoi:\n" + ex.Message,
                    "Loi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                
                if (!QuizSetIdDaTao.HasValue)
                {
                    btnNext.Enabled = true;
                }
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void FrmQuizSetEditor_Load(object sender, EventArgs e)
        {

        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
