using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using QUIZLIVE.shared.BoCauHoi;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmTaoCauHoi : Form
    {
        private BoCauHoiQuiz _currentQuiz;

        private int _chiSoIndex = -1;
        public BoCauHoiQuiz QuizFinish => _currentQuiz;

        public FrmTaoCauHoi()
        {
            InitializeComponent();
        }

        public FrmTaoCauHoi(BoCauHoiQuiz quiz1)
        {
            InitializeComponent();
            _currentQuiz = quiz1;
            // simplify Colums !
            bangQuestionListView.RowHeadersVisible = false;
            bangQuestionListView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            bangQuestionListView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            bangQuestionListView.ReadOnly = true;
            LamMoiBangData();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FrmTaoCauHoi_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LamMoiBangData()
        {
            bangQuestionListView.DataSource = null;
            bangQuestionListView.DataSource = _currentQuiz.listCauHoi;
            bangQuestionListView.Columns["TimeLimit"].Visible = false;

        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if ( string.IsNullOrWhiteSpace(txtCauHoi.Text) || string.IsNullOrWhiteSpace(txtDapAn.Text) ||
                string.IsNullOrWhiteSpace(txtDapAnA.Text) || string.IsNullOrWhiteSpace(txtDapAnB.Text) ||
                string.IsNullOrWhiteSpace(txtDapAnC.Text) || string.IsNullOrWhiteSpace(txtDapAnD.Text) )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ các trường ! ");
                return;
            }
            var quiz = new ChiTietCauHoi
            {
                CauHoi = txtCauHoi.Text.Trim(),
                OptionA = txtDapAnA.Text.Trim(),
                OptionB = txtDapAnB.Text.Trim(),
                OptionC = txtDapAnC.Text.Trim(),
                OptionD = txtDapAnD.Text.Trim(),
                DapAn = txtDapAn.Text.Trim()

            };
            _currentQuiz.listCauHoi.Add(quiz);

            bangQuestionListView.DataSource = null;
            bangQuestionListView.DataSource = _currentQuiz.listCauHoi;

            txtCauHoi.Clear(); txtDapAnA.Clear(); txtDapAnB.Clear(); txtDapAnC.Clear(); txtDapAnD.Clear();
            txtCauHoi.Focus();
        }


        private void BtnHoanThanh_Click(object sender, EventArgs e)
        {
            if (_currentQuiz.listCauHoi.Count == 0)
            {
                MessageBox.Show("Vui lòng nhập ít nhất 1 câu hỏi !");
                return;
            }
            else
            {
                string json = JsonSerializer.Serialize(_currentQuiz.listCauHoi);
                this.DialogResult = DialogResult.OK;
                this.Close();
                // chua gui JSON len server
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (_chiSoIndex < 0 || _chiSoIndex >= bangQuestionListView.ColumnCount)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 cột để sửa !");
                return;
            }
            var ChangeOption = _currentQuiz.listCauHoi[_chiSoIndex];
            ChangeOption.CauHoi = txtCauHoi.Text;
            ChangeOption.OptionA = txtDapAnA.Text;
            ChangeOption.OptionB = txtDapAnB.Text;
            ChangeOption.OptionC = txtDapAnC.Text;
            ChangeOption.OptionD = txtDapAnD.Text;
            ChangeOption.DapAn = txtDapAn.Text;

            LamMoiBangData();
            txtCauHoi.Clear(); txtDapAnA.Clear(); txtDapAnB.Clear();
            txtDapAnC.Clear(); txtDapAnD.Clear(); txtDapAn.Clear();
            txtCauHoi.Focus();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (_chiSoIndex < 0 || _chiSoIndex >= bangQuestionListView.ColumnCount)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 cột để xóa !");
                return;
            }
            _currentQuiz.listCauHoi.RemoveAt(_chiSoIndex);
            LamMoiBangData();
            txtCauHoi.Clear(); txtDapAnA.Clear(); txtDapAnB.Clear();
            txtDapAnC.Clear(); txtDapAnD.Clear(); txtDapAn.Clear();
            txtCauHoi.Focus();
        }

        private void bangQuestionListView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= bangQuestionListView.ColumnCount) return;
            _chiSoIndex = e.RowIndex;
            var Option = _currentQuiz.listCauHoi[_chiSoIndex];

            txtCauHoi.Text = Option.CauHoi;
            txtDapAn.Text = Option.DapAn;
            txtDapAnA.Text = Option.OptionA;
            txtDapAnB.Text = Option.OptionB;
            txtDapAnC.Text = Option.OptionC;
            txtDapAnD.Text = Option.OptionD;
        }

        private void bangQuestionListView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    internal class BoCauHoi
    {
    }
}
