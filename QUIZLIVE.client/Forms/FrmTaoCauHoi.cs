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

        public BoCauHoiQuiz QuizFinish => _currentQuiz;

        public FrmTaoCauHoi()
        {
            InitializeComponent();
        }

        public FrmTaoCauHoi(BoCauHoiQuiz quiz1)
        {
            InitializeComponent();
            _currentQuiz = quiz1;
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

        private void BtnAdd_Click(object sender, EventArgs e)
        {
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

        private void bangQuestionListView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnHoanThanh_Click(object sender, EventArgs e)
        {
            if ( _currentQuiz.listCauHoi.Count == 0 )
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
    }

    internal class BoCauHoi
    {
    }
}
