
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
            lblTitle = new Label();
            lblName = new Label();
            txtTitle = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnSave = new Button();
            btnBack = new Button();
            lblLogo = new Label();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.Anchor = AnchorStyles.None;
            pnlCard.BackColor = Color.Gainsboro;
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblName);
            pnlCard.Controls.Add(txtTitle);
            pnlCard.Controls.Add(lblDescription);
            pnlCard.Controls.Add(txtDescription);
            pnlCard.Controls.Add(btnSave);
            pnlCard.Controls.Add(btnBack);
            pnlCard.Location = new Point(416, 179);
            pnlCard.Margin = new Padding(4, 4, 4, 4);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(750, 532);
            pnlCard.TabIndex = 0;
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
            txtTitle.Location = new Point(69, 168);
            txtTitle.Margin = new Padding(4, 4, 4, 4);
            txtTitle.MaxLength = 100;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(624, 39);
            txtTitle.TabIndex = 4;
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
            txtDescription.Location = new Point(69, 249);
            txtDescription.Margin = new Padding(4, 4, 4, 4);
            txtDescription.MaxLength = 500;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(624, 137);
            txtDescription.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Navy;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(69, 394);
            btnSave.Margin = new Padding(4, 4, 4, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(625, 62);
            btnSave.TabIndex = 7;
            btnSave.Text = "LƯU BỘ CÂU HỎI";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(238, 234, 245);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(73, 56, 108);
            btnBack.Location = new Point(69, 464);
            btnBack.Margin = new Padding(4, 4, 4, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(625, 52);
            btnBack.TabIndex = 8;
            btnBack.Text = "QUAY LẠI";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.None;
            lblLogo.BackColor = Color.Navy;
            lblLogo.Font = new Font("Verdana", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(460, 88);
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
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmQuizSetEditor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Tao bo cau hoi";
            WindowState = FormWindowState.Maximized;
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
        private Button btnSave = null!;
        private Button btnBack = null!;
    }
}
