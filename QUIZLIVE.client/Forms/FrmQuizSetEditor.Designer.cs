
namespace QUIZLIVE.client.Forms
{
    partial class FrmQuizSetEditor
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            txtSoLuong = new TextBox();
            labelSoLuong = new Label();
            txtMaPin = new TextBox();
            labelMaPin = new Label();
            lblTitle = new Label();
            lblName = new Label();
            txtTitle = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnNext = new Button();
            btnBack = new Button();
            lblLogo = new Label();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.Anchor = AnchorStyles.None;
            pnlCard.BackColor = Color.Gainsboro;
            pnlCard.Controls.Add(txtSoLuong);
            pnlCard.Controls.Add(labelSoLuong);
            pnlCard.Controls.Add(txtMaPin);
            pnlCard.Controls.Add(labelMaPin);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblName);
            pnlCard.Controls.Add(txtTitle);
            pnlCard.Controls.Add(lblDescription);
            pnlCard.Controls.Add(txtDescription);
            pnlCard.Controls.Add(btnNext);
            pnlCard.Controls.Add(btnBack);
            pnlCard.Location = new Point(418, 114);
            pnlCard.Margin = new Padding(4);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(750, 729);
            pnlCard.TabIndex = 0;
            pnlCard.Paint += pnlCard_Paint;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(302, 463);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(161, 31);
            txtSoLuong.TabIndex = 12;
            txtSoLuong.TextChanged += txtSoLuong_TextChanged;
            // 
            // labelSoLuong
            // 
            labelSoLuong.AutoSize = true;
            labelSoLuong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelSoLuong.ForeColor = Color.FromArgb(64, 56, 79);
            labelSoLuong.Location = new Point(66, 462);
            labelSoLuong.Name = "labelSoLuong";
            labelSoLuong.Size = new Size(230, 30);
            labelSoLuong.TabIndex = 11;
            labelSoLuong.Text = "Số lượng người chơi:";
            // 
            // txtMaPin
            // 
            txtMaPin.Location = new Point(165, 402);
            txtMaPin.Name = "txtMaPin";
            txtMaPin.Size = new Size(264, 31);
            txtMaPin.TabIndex = 10;
            // 
            // labelMaPin
            // 
            labelMaPin.AutoSize = true;
            labelMaPin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelMaPin.ForeColor = Color.FromArgb(64, 56, 79);
            labelMaPin.Location = new Point(69, 403);
            labelMaPin.Name = "labelMaPin";
            labelMaPin.Size = new Size(90, 30);
            labelMaPin.TabIndex = 9;
            labelMaPin.Text = "Mã PIN";
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(44, 39);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(650, 52);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "TẠO BỘ CÂU HỎI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Click += lblTitle_Click;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(64, 56, 79);
            lblName.Location = new Point(69, 110);
            lblName.Margin = new Padding(4, 0, 4, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(625, 31);
            lblName.TabIndex = 3;
            lblName.Text = "Tên bộ câu hỏi";
            // 
            // txtTitle
            // 
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 12F);
            txtTitle.Location = new Point(69, 154);
            txtTitle.Margin = new Padding(4);
            txtTitle.MaxLength = 100;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(624, 39);
            txtTitle.TabIndex = 4;
            txtTitle.TextChanged += txtTitle_TextChanged;
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(64, 56, 79);
            lblDescription.Location = new Point(69, 214);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(625, 31);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "Mô tả bộ câu hỏi";
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 11F);
            txtDescription.Location = new Point(67, 249);
            txtDescription.Margin = new Padding(4);
            txtDescription.MaxLength = 500;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(624, 137);
            txtDescription.TabIndex = 6;
            txtDescription.TextChanged += txtDescription_TextChanged;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Navy;
            btnNext.Cursor = Cursors.Hand;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(66, 560);
            btnNext.Margin = new Padding(4);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(625, 62);
            btnNext.TabIndex = 7;
            btnNext.Text = "NEXT";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(238, 234, 245);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(73, 56, 108);
            btnBack.Location = new Point(66, 645);
            btnBack.Margin = new Padding(4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(625, 52);
            btnBack.TabIndex = 8;
            btnBack.Text = "QUAY LẠI";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.None;
            lblLogo.BackColor = Color.Navy;
            lblLogo.Font = new Font("Verdana", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(460, 18);
            lblLogo.Margin = new Padding(4, 0, 4, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(650, 75);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "QuizLive";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Click += lblLogo_Click;
            // 
            // FrmQuizSetEditor
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(34, 18, 75);
            BackgroundImage = Properties.Resources.Hinh_nen_PowerPoint_cong_nghe_Dots_cham_dien_tu;
            ClientSize = new Size(1600, 900);
            Controls.Add(lblLogo);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "FrmQuizSetEditor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Tao bo cau hoi";
            WindowState = FormWindowState.Maximized;
            Load += FrmQuizSetEditor_Load;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlCard = null!;
        private Label lblLogo = null!;
        private Label lblTitle = null!;
        private Label lblName = null!;
        private TextBox txtTitle = null!;
        private Label lblDescription = null!;
        private TextBox txtDescription = null!;
        private Button btnNext = null!;
        private Button btnBack = null!;
        private Label labelMaPin;
        private TextBox txtSoLuong;
        private Label labelSoLuong;
        private TextBox txtMaPin;
    }
}
