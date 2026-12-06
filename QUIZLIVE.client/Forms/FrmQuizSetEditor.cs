using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using QUIZLIVE.shared;
using QUIZLIVE.shared.BoCauHoi;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmQuizSetEditor : Form
    {
        public FrmQuizSetEditor()
        {
            InitializeComponent();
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

        private void btnNext_Click(object sender, EventArgs e)
        {
            int number = Convert.ToInt32(txtSoLuong.Text);
            var quiz = new BoCauHoiQuiz
            {
                RoomName = txtTitle.Text.Trim(),
                MaPin = txtMaPin.Text.Trim(),
                MoTa = txtDescription.Text.Trim(),
                MaxPlayer = number

            };

            FrmTaoCauHoi form = new FrmTaoCauHoi(quiz);
            this.Hide();

            if (form.ShowDialog() == DialogResult.OK)
            {
                OnQuizCreated?.Invoke(form.QuizFinish);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                this.Show();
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
