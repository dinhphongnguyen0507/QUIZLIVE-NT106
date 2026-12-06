using QUIZLIVE.shared.BoCauHoi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    public partial class Host : System.Windows.Forms.Form
    {
        List<BoCauHoiQuiz> _danhSachPhong = new List<BoCauHoiQuiz>();
        private Form _currentChildForm = null;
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
            FrmQuizSetEditor frmEditor = new FrmQuizSetEditor();
            frmEditor.OnQuizCreated += (boDeMoi) =>
            {
                _danhSachPhong.Add(boDeMoi);
                MessageBox.Show($"Đã tạo phòng '{boDeMoi.RoomName}' (PIN: {boDeMoi.MaPin})!");
            };
            MoForm(frmEditor);
        }

        private void BtnDanhSach_Click(object sender, EventArgs e)
        {
            FrmDanhSachPhong danhsach = new FrmDanhSachPhong(_danhSachPhong);
            danhsach.Show();

        }
    }

}
