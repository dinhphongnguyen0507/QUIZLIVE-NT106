using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text.Json;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

      
        private void txtUsername_Enter(object? sender, EventArgs e) => pnlUserLine.BackColor = Color.FromArgb(70, 23, 143);
        private void txtUsername_Leave(object? sender, EventArgs e) => pnlUserLine.BackColor = Color.FromArgb(210, 212, 220);
        private void txtPassword_Enter(object? sender, EventArgs e) => pnlPassLine.BackColor = Color.FromArgb(70, 23, 143);
        private void txtPassword_Leave(object? sender, EventArgs e) => pnlPassLine.BackColor = Color.FromArgb(210, 212, 220);

        
        private void chkShowPass_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPass.Checked;
        }

      
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            
        }

       
        private void lnkRegister_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmRegister frmRegister = new FrmRegister();
            this.Hide();               
            frmRegister.ShowDialog();  
            this.Show();               
        }
    }
}