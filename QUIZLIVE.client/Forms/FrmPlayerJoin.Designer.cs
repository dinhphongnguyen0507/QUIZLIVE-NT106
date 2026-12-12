
namespace QUIZLIVE.client.Forms
{
    partial class FrmPlayerJoin
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            lblPlayerName = new Label();
            txtPlayerName = new TextBox();
            lblRoomCode = new Label();
            txtRoomCode = new TextBox();
            btnJoin = new Button();
            btnBack = new Button();
            lblLogo = new Label();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.Anchor = AnchorStyles.None;
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(lblPlayerName);
            pnlCard.Controls.Add(txtPlayerName);
            pnlCard.Controls.Add(lblRoomCode);
            pnlCard.Controls.Add(txtRoomCode);
            pnlCard.Controls.Add(btnJoin);
            pnlCard.Controls.Add(btnBack);
            pnlCard.Location = new Point(387, 203);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(520, 308);
            pnlCard.TabIndex = 0;
            pnlCard.Paint += pnlCard_Paint;
            // 
            // lblPlayerName
            // 
            lblPlayerName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPlayerName.ForeColor = Color.FromArgb(64, 56, 79);
            lblPlayerName.Location = new Point(45, 37);
            lblPlayerName.Name = "lblPlayerName";
            lblPlayerName.Size = new Size(430, 25);
            lblPlayerName.TabIndex = 3;
            lblPlayerName.Text = "Tên hiển thị";
            // 
            // txtPlayerName
            // 
            txtPlayerName.BorderStyle = BorderStyle.FixedSingle;
            txtPlayerName.Font = new Font("Segoe UI", 12F);
            txtPlayerName.Location = new Point(45, 65);
            txtPlayerName.Name = "txtPlayerName";
            txtPlayerName.Size = new Size(430, 34);
            txtPlayerName.TabIndex = 4;
            // 
            // lblRoomCode
            // 
            lblRoomCode.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRoomCode.ForeColor = Color.FromArgb(64, 56, 79);
            lblRoomCode.Location = new Point(45, 102);
            lblRoomCode.Name = "lblRoomCode";
            lblRoomCode.Size = new Size(430, 25);
            lblRoomCode.TabIndex = 5;
            lblRoomCode.Text = "Mã phòng";
            // 
            // txtRoomCode
            // 
            txtRoomCode.BorderStyle = BorderStyle.FixedSingle;
            txtRoomCode.Font = new Font("Segoe UI", 12F);
            txtRoomCode.Location = new Point(45, 130);
            txtRoomCode.Name = "txtRoomCode";
            txtRoomCode.Size = new Size(430, 34);
            txtRoomCode.TabIndex = 6;
            // 
            // btnJoin
            // 
            btnJoin.BackColor = Color.FromArgb(23, 105, 210);
            btnJoin.Cursor = Cursors.Hand;
            btnJoin.FlatAppearance.BorderSize = 0;
            btnJoin.FlatStyle = FlatStyle.Flat;
            btnJoin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnJoin.ForeColor = Color.White;
            btnJoin.Location = new Point(45, 170);
            btnJoin.Name = "btnJoin";
            btnJoin.Size = new Size(430, 64);
            btnJoin.TabIndex = 7;
            btnJoin.Text = "THAM GIA PHÒNG";
            btnJoin.UseVisualStyleBackColor = false;
            btnJoin.Click += btnJoin_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(238, 234, 245);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(73, 56, 108);
            btnBack.Location = new Point(45, 240);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(430, 50);
            btnBack.TabIndex = 8;
            btnBack.Text = "QUAY LẠI";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.None;
            lblLogo.Font = new Font("Segoe Script", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(429, 138);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(440, 62);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "QuizLive";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmPlayerJoin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(34, 18, 75);
            ClientSize = new Size(1280, 720);
            Controls.Add(lblLogo);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            Name = "FrmPlayerJoin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Player";
            WindowState = FormWindowState.Maximized;
            Load += FrmPlayerJoin_Load_1;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlCard;
        private Label lblLogo;
        private Label lblPlayerName;
        private TextBox txtPlayerName;
        private Label lblRoomCode;
        private TextBox txtRoomCode;
        private Button btnJoin;
        private Button btnBack;
    }
}
