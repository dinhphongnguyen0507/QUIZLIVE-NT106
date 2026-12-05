using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmPlayerJoin : Form
    {
        public FrmPlayerJoin()
        {
            InitializeComponent();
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

        private void btnJoin_Click(object sender, EventArgs e)
        {
            string playerName = txtPlayerName.Text.Trim();
            string roomCode = txtRoomCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(playerName))
            {
                MessageBox.Show("Vui lòng nhập thông tin đầy đủ!");
                txtPlayerName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(roomCode))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                txtRoomCode.Focus();
                return;
            }
            MessageBox.Show("Thông tin hợp lệ");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
