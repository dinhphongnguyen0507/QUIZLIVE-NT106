#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmQuizSetEditor
    {
        private System.ComponentModel.IContainer components = null;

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
            pnlCardAccent = new Panel();
            lblLogo = new Label();
            lblTitle = new Label();
            lblName = new Label();
            txtTitle = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnNext = new Button();
            btnBack = new Button();

            pnlCard.SuspendLayout();
            SuspendLayout();

            //
            // pnlCard
            //
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(btnBack);
            pnlCard.Controls.Add(btnNext);
            pnlCard.Controls.Add(txtDescription);
            pnlCard.Controls.Add(lblDescription);
            pnlCard.Controls.Add(txtTitle);
            pnlCard.Controls.Add(lblName);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblLogo);
            pnlCard.Controls.Add(pnlCardAccent);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Margin = new Padding(0);
            pnlCard.Name = "pnlCard";
            pnlCard.TabIndex = 0;
            pnlCard.Paint += pnlCard_Paint;

            //
            // pnlCardAccent
            //
            pnlCardAccent.BackColor = Color.FromArgb(70, 23, 143);
            pnlCardAccent.Dock = DockStyle.Top;
            pnlCardAccent.Height = 5;
            pnlCardAccent.Name = "pnlCardAccent";

            //
            // lblLogo
            //
            lblLogo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(120, 105, 155);
            lblLogo.Location = new Point(44, 24);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(492, 20);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "QUIZLIVE  •  SOẠN BỘ CÂU HỎI MỚI";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Click += lblLogo_Click;

            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(70, 23, 143);
            lblTitle.Location = new Point(44, 48);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(492, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "TẠO BỘ CÂU HỎI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Click += lblTitle_Click;

            //
            // lblName
            //
            lblName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(55, 48, 72);
            lblName.Location = new Point(44, 102);
            lblName.Name = "lblName";
            lblName.Size = new Size(492, 24);
            lblName.TabIndex = 3;
            lblName.Text = "Tên bộ câu hỏi";

            //
            // txtTitle
            //
            txtTitle.BackColor = Color.FromArgb(245, 246, 250);
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 11.5F);
            txtTitle.ForeColor = Color.FromArgb(35, 27, 49);
            txtTitle.Location = new Point(44, 130);
            txtTitle.MaxLength = 100;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(492, 32);
            txtTitle.TabIndex = 4;
            txtTitle.TextChanged += txtTitle_TextChanged;

            //
            // lblDescription
            //
            lblDescription.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(55, 48, 72);
            lblDescription.Location = new Point(44, 178);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(492, 24);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "Mô tả bộ câu hỏi";

            //
            // txtDescription
            //
            txtDescription.BackColor = Color.FromArgb(245, 246, 250);
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 11F);
            txtDescription.ForeColor = Color.FromArgb(35, 27, 49);
            txtDescription.Location = new Point(44, 206);
            txtDescription.MaxLength = 500;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(492, 118);
            txtDescription.TabIndex = 6;
            txtDescription.TextChanged += txtDescription_TextChanged;

            //
            // btnNext
            //
            btnNext.BackColor = Color.FromArgb(70, 23, 143);
            btnNext.Cursor = Cursors.Hand;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(44, 344);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(492, 46);
            btnNext.TabIndex = 7;
            btnNext.Text = "TIẾP TỤC";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;

            //
            // btnBack
            //
            btnBack.BackColor = Color.FromArgb(236, 232, 246);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(70, 23, 143);
            btnBack.Location = new Point(44, 400);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(492, 40);
            btnBack.TabIndex = 8;
            btnBack.Text = "QUAY LẠI";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;

            //
            // FrmQuizSetEditor
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(580, 476);
            Controls.Add(pnlCard);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmQuizSetEditor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Tạo bộ câu hỏi";
            Load += FrmQuizSetEditor_Load;

            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlCard = null!;
        private Panel pnlCardAccent = null!;
        private Label lblLogo = null!;
        private Label lblTitle = null!;
        private Label lblName = null!;
        private TextBox txtTitle = null!;
        private Label lblDescription = null!;
        private TextBox txtDescription = null!;
        private Button btnNext = null!;
        private Button btnBack = null!;
    }
}
