using QUIZLIVE.shared.BoCauHoi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class Host : System.Windows.Forms.Form
    {
        private readonly ClientNetworkService _networkService;
        private readonly AuthResponse _thongTinHost;
       
        private Form _currentChildForm = null;
        public Host( ClientNetworkService networkService,AuthResponse thongTinHost)
        {
            InitializeComponent();

            _networkService = networkService;
            _thongTinHost = thongTinHost;

            Text = $"QuizLive - Host: {_thongTinHost.FullName}";
        }

        public Host()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }



        private void Form_Load(object sender, EventArgs e)
        {

        }

        private void labelName_Click(object sender, EventArgs e)
        {

        }

        private void guna2CustomGradientPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void QuanLyPlayerBtn_Click(object sender, EventArgs e)
        {

        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {
                
        }

        private void MoForm(Form childForm)
        {
            if (_currentChildForm != null)
            {
                _currentChildForm.Close();
            }
            _currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelContent.Controls.Clear();
            panelContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void RankingBtn_Click(object sender, EventArgs e)
        {   

        }


        private void TaoPhongBtn_Click(object sender, EventArgs e)
        {
            FrmQuizSetEditor frmEditor =
                new FrmQuizSetEditor(_networkService);

            MoForm(frmEditor);
        }

        private async void BtnDanhSach_Click(object sender, EventArgs e)
        {
            BtnDanhSach.Enabled = false;

            try
            {
                
                NetworkMessage request = new NetworkMessage
                {
                    Type = MessageTypes.GetMyQuizSetsRequest,
                    Data = ProtocolJson.ToElement(new { })
                };

                
                NetworkMessage response =
                    await _networkService.SendRequestAsync(
                        request,
                        MessageTypes.GetMyQuizSetsResponse
                    );

                
                if (response.Type == MessageTypes.Error)
                {
                    AuthResponse? loi =
                        ProtocolJson.ReadData<AuthResponse>(
                            response.Data
                        );

                    MessageBox.Show(
                        loi?.Message ?? "Khong the tai danh sach bo cau hoi."
                    );

                    return;
                }

                
                if (response.Type != MessageTypes.GetMyQuizSetsResponse)
                {
                    MessageBox.Show("Phan hoi tu Server khong hop le!");
                    return;
                }

                List<QuizSetSummary>? danhSachSQL = ProtocolJson.ReadData<List<QuizSetSummary>>(response.Data);

                if (danhSachSQL == null)
                {
                    MessageBox.Show("Khong doc duoc danh sach bo cau hoi!");
                    return;
                }

                
                List<BoCauHoiQuiz> danhSachHienThi = new();

                foreach (QuizSetSummary item in danhSachSQL)
                {
                    BoCauHoiQuiz boDe = new BoCauHoiQuiz
                    {
                        QuizId = item.QuizSetId,

                        RoomName = item.Title,

                        MoTa = item.Description ?? "",

                        MaPin = "",

                        MaxPlayer = 0,

                        CurrentPlayer = 0,

                        state = "Saved",

                        listCauHoi = new List<ChiTietCauHoi>()
                    };

                    danhSachHienThi.Add(boDe);
                }

                
                FrmDanhSachPhong danhsach = new FrmDanhSachPhong(danhSachHienThi, _networkService);

                danhsach.Show(this);

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi khi tai danh sach bo cau hoi:\n" + ex.Message,
                    "Loi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                BtnDanhSach.Enabled = true;
            }
        }
    }

}
