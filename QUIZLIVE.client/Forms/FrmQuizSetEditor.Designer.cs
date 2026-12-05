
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
            lblLogo = new Label();
            lblTitle = new Label();
            lblName = new Label();
            txtTitle = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnSave = new Button();
            btnBack = new Button();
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
            pnlCard.Location = new Point(333, 143);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(600, 426);
            pnlCard.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.None;
            lblLogo.BackColor = Color.Navy;
            lblLogo.Font = new Font("Verdana", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(368, 70);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(520, 60);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "QuizLive";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Click += lblLogo_Click;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(35, 31);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(520, 42);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "TẠO BỘ CÂU HỎI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(64, 56, 79);
            lblName.Location = new Point(55, 88);
            lblName.Name = "lblName";
            lblName.Size = new Size(500, 25);
            lblName.TabIndex = 3;
            lblName.Text = "Tên bộ câu hỏi";
            // 
            // txtTitle
            // 
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 12F);
            txtTitle.Location = new Point(55, 134);
            txtTitle.MaxLength = 100;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(500, 34);
            txtTitle.TabIndex = 4;
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(64, 56, 79);
            lblDescription.Location = new Point(55, 171);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(500, 25);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "Mô tả bộ câu hỏi";
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 11F);
            txtDescription.Location = new Point(55, 199);
            txtDescription.MaxLength = 500;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(500, 110);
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
            btnSave.Location = new Point(55, 315);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(500, 50);
            btnSave.TabIndex = 7;
            btnSave.Text = "LƯU BỘ CÂU HỎI";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(238, 234, 245);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(73, 56, 108);
            btnBack.Location = new Point(55, 371);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(500, 42);
            btnBack.TabIndex = 8;
            btnBack.Text = "QUAY LẠI";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // FrmQuizSetEditor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(34, 18, 75);
            BackgroundImage = Properties.Resources.Hinh_nen_PowerPoint_cong_nghe_Dots_cham_dien_tu;
            ClientSize = new Size(1280, 720);
            Controls.Add(lblLogo);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.None;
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
