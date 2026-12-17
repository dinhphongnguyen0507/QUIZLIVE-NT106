using QUIZLIVE.shared.BoCauHoi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class Host : System.Windows.Forms.Form
    {
        private readonly ClientNetworkService? _networkService;
        private readonly AuthResponse? _thongTinHost;
       
        private Form? _currentChildForm = null;
        private Bitmap? _hostBackgroundImage;
        public Host( ClientNetworkService networkService,AuthResponse thongTinHost)
        {
            InitializeComponent();
            InitializeHostBackground();

            _networkService = networkService;
            _thongTinHost = thongTinHost;

            Text = $"QuizLive - Host: {_thongTinHost.FullName}";
            lblHostName.Text = $"Xin chào, {_thongTinHost.FullName}";
        }

        public Host()
        {
            InitializeComponent();
            InitializeHostBackground();
        }

        private void InitializeHostBackground()
        {
            _hostBackgroundImage = Properties.Resources.background_host;

            PropertyInfo? prop = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            prop?.SetValue(panelContent, true);
            prop?.SetValue(layoutWelcome, true);

            panelContent.Resize += (s, e) =>
            {
                CenterChildForm();
                panelContent.Invalidate();
            };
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
            MessageBox.Show(
                "Danh sách người chơi tham gia và điểm số sẽ hiển thị trực tiếp trong Phòng chờ khi bạn bắt đầu một bộ câu hỏi.",
                "Quản lý người chơi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {
            if (_hostBackgroundImage == null ||
                panelContent.ClientSize.Width <= 0 ||
                panelContent.ClientSize.Height <= 0)
                return;

            float scale = Math.Min(
                (float)panelContent.ClientSize.Width / _hostBackgroundImage.Width,
                (float)panelContent.ClientSize.Height / _hostBackgroundImage.Height);

            int drawW = Math.Max(1, (int)Math.Round(_hostBackgroundImage.Width * scale));
            int drawH = Math.Max(1, (int)Math.Round(_hostBackgroundImage.Height * scale));
            int drawX = (panelContent.ClientSize.Width - drawW) / 2;
            int drawY = (panelContent.ClientSize.Height - drawH) / 2;

            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            e.Graphics.CompositingQuality = CompositingQuality.HighQuality;
            e.Graphics.DrawImage(_hostBackgroundImage, new Rectangle(drawX, drawY, drawW, drawH));
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _hostBackgroundImage?.Dispose();
            _hostBackgroundImage = null;
            base.OnFormClosed(e);
        }

        private void CenterChildForm()
        {
            if (_currentChildForm == null || _currentChildForm.IsDisposed)
                return;

            int x = Math.Max(0, (panelContent.ClientSize.Width - _currentChildForm.Width) / 2);
            int y = Math.Max(0, (panelContent.ClientSize.Height - _currentChildForm.Height) / 2);
            _currentChildForm.Location = new Point(x, y);
        }

        private void MoForm(Form childForm)
        {
            if (_currentChildForm != null)
            {
                Form oldForm = _currentChildForm;
                _currentChildForm = null;
                oldForm.Close();
            }

            _currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.None;
            childForm.Anchor = AnchorStyles.None;
            childForm.FormClosed += (s, e) =>
            {
                if (ReferenceEquals(_currentChildForm, childForm) && !IsDisposed)
                {
                    _currentChildForm = null;
                    panelContent.Controls.Clear();
                    panelContent.Controls.Add(layoutWelcome);
                    panelContent.Invalidate();
                }
            };

            panelContent.Controls.Clear();
            panelContent.Controls.Add(childForm);
            CenterChildForm();
            childForm.Show();
            panelContent.Invalidate();
        }

        private void DangXuatBtn_Click(object? sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất khỏi tài khoản Host không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                Close();
            }
        }

        private async void RankingBtn_Click(object sender, EventArgs e)
        {
            if (_networkService == null)
            {
                MessageBox.Show("Không tìm thấy kết nối Server!");
                return;
            }

            RankingBtn.Enabled = false;

            try
            {
                NetworkMessage request = new NetworkMessage
                {
                    Type = MessageTypes.GetMatchHistoryRequest,
                    Data = ProtocolJson.ToElement(new { })
                };

                NetworkMessage response =
                    await _networkService.SendRequestAsync(
                        request,
                        MessageTypes.GetMatchHistoryResponse
                    );

                if (response.Type == MessageTypes.Error)
                {
                    AuthResponse? loi =
                        ProtocolJson.ReadData<AuthResponse>(response.Data);

                    MessageBox.Show(
                        loi?.Message ?? "Không thể tải lịch sử trận đấu."
                    );
                    return;
                }

                if (response.Type != MessageTypes.GetMatchHistoryResponse)
                {
                    MessageBox.Show("Phản hồi từ Server không hợp lệ!");
                    return;
                }

                GetMatchHistoryResponse? ketQua =
                    ProtocolJson.ReadData<GetMatchHistoryResponse>(response.Data);

                if (ketQua == null || !ketQua.Success)
                {
                    MessageBox.Show(
                        ketQua?.Message ?? "Không thể tải lịch sử trận đấu!"
                    );
                    return;
                }

                FrmLichSuTranDau frmHistory =
                    new FrmLichSuTranDau(ketQua.Matches, _networkService);
                frmHistory.Show(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tải lịch sử trận đấu:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (!IsDisposed)
                    RankingBtn.Enabled = true;
            }
        }


        private void TaoPhongBtn_Click(object sender, EventArgs e)
        {
            if (_networkService == null)
            {
                MessageBox.Show("Không tìm thấy kết nối Server!");
                return;
            }

            FrmQuizSetEditor frmEditor =
                new FrmQuizSetEditor(_networkService);

            MoForm(frmEditor);
        }

        private async void BtnDanhSach_Click(object sender, EventArgs e)
        {
            if (_networkService == null)
            {
                MessageBox.Show("Không tìm thấy kết nối Server!");
                return;
            }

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
