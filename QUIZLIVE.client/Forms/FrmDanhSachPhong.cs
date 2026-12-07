using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using QUIZLIVE.shared.BoCauHoi;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmDanhSachPhong : Form
    {
        private List<BoCauHoiQuiz> _danhSachPhong;
        public FrmDanhSachPhong()
        {
            InitializeComponent();
        }
        public FrmDanhSachPhong(List<BoCauHoiQuiz> danhSachPhong)
        {
            InitializeComponent();
            _danhSachPhong = danhSachPhong;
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

            OptionManage();

        }
        private void LoadData()
        {
            dgvDanhSachPhong.DataSource = null;
            dgvDanhSachPhong.DataSource = _danhSachPhong;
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

        private void dgvDanhSachPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDanhSachPhong.Columns[e.ColumnIndex].Name != "ColumnManage") return;
            var selectedRow = dgvDanhSachPhong.Rows[e.RowIndex].DataBoundItem as BoCauHoiQuiz;
            if (selectedRow == null) return;
            using ( FrmTaoCauHoi formManage = new FrmTaoCauHoi(selectedRow) )
            {
                if (formManage.ShowDialog() == DialogResult.OK)
                {
                    dgvDanhSachPhong.Refresh();
                }
            }
        }
    }
}
