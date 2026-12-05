#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmPlayGame
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            layoutRoot = new TableLayoutPanel();
            layoutHeader = new TableLayoutPanel();
            lblBrand = new Label();
            lblQuestionNumber = new Label();
            lblDemo = new Label();
            lblQuestion = new Label();
            layoutQuestionArea = new TableLayoutPanel();
            layoutTimer = new TableLayoutPanel();
            lblTimer = new Label();
            lblTimerCaption = new Label();
            pnlMedia = new Panel();
            lblMediaPlaceholder = new Label();
            picQuestion = new PictureBox();
            layoutStats = new TableLayoutPanel();
            btnSkip = new Button();
            lblAnswerCount = new Label();
            lblAnswersCaption = new Label();
            lblFeedback = new Label();
            layoutAnswers = new TableLayoutPanel();
            btnAnswerA = new Button();
            btnAnswerB = new Button();
            btnAnswerC = new Button();
            btnAnswerD = new Button();
            questionTimer = new System.Windows.Forms.Timer(components);
            layoutRoot.SuspendLayout();
            layoutHeader.SuspendLayout();
            layoutQuestionArea.SuspendLayout();
            layoutTimer.SuspendLayout();
            layoutStats.SuspendLayout();
            layoutAnswers.SuspendLayout();
            SuspendLayout();

            // layoutRoot
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Margin = new Padding(0);
            layoutRoot.ColumnCount = 1;
            layoutRoot.RowCount = 5;
            layoutRoot.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutRoot.BackColor = Color.FromArgb(244, 242, 248);
            layoutRoot.Padding = new Padding(16);
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            // layoutHeader
            layoutHeader.Name = "layoutHeader";
            layoutHeader.Dock = DockStyle.Fill;
            layoutHeader.Margin = new Padding(0);
            layoutHeader.ColumnCount = 3;
            layoutHeader.RowCount = 1;
            layoutHeader.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutHeader.BackColor = Color.FromArgb(70, 23, 143);
            layoutHeader.Padding = new Padding(12, 0, 12, 0);
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // lblBrand
            lblBrand.Name = "lblBrand";
            lblBrand.Dock = DockStyle.Fill;
            lblBrand.Margin = new Padding(0);
            lblBrand.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Text = "QuizLive!";
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;
            lblBrand.AutoEllipsis = true;
            // lblQuestionNumber
            lblQuestionNumber.Name = "lblQuestionNumber";
            lblQuestionNumber.Dock = DockStyle.Fill;
            lblQuestionNumber.Margin = new Padding(0);
            lblQuestionNumber.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblQuestionNumber.ForeColor = Color.White;
            lblQuestionNumber.Text = "Câu 1 / 3";
            lblQuestionNumber.TextAlign = ContentAlignment.MiddleCenter;
            lblQuestionNumber.AutoEllipsis = true;
            // lblDemo
            lblDemo.Name = "lblDemo";
            lblDemo.Dock = DockStyle.Fill;
            lblDemo.Margin = new Padding(0);
            lblDemo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDemo.ForeColor = Color.FromArgb(222, 207, 255);
            lblDemo.Text = "DEMO OFFLINE  •  HOST";
            lblDemo.TextAlign = ContentAlignment.MiddleRight;
            lblDemo.AutoEllipsis = true;
            layoutHeader.Controls.Add(lblBrand, 0, 0);
            layoutHeader.Controls.Add(lblQuestionNumber, 1, 0);
            layoutHeader.Controls.Add(lblDemo, 2, 0);
            // lblQuestion
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Dock = DockStyle.Fill;
            lblQuestion.Margin = new Padding(0, 8, 0, 8);
            lblQuestion.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblQuestion.ForeColor = Color.FromArgb(35, 27, 49);
            lblQuestion.Text = "What does \"香蕉\" mean?";
            lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            lblQuestion.AutoEllipsis = true;
            lblQuestion.BackColor = Color.White;
            lblQuestion.Padding = new Padding(12);
            // layoutQuestionArea
            layoutQuestionArea.Name = "layoutQuestionArea";
            layoutQuestionArea.Dock = DockStyle.Fill;
            layoutQuestionArea.Margin = new Padding(0);
            layoutQuestionArea.ColumnCount = 3;
            layoutQuestionArea.RowCount = 1;
            layoutQuestionArea.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutQuestionArea.BackColor = Color.FromArgb(244, 242, 248);
            layoutQuestionArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
            layoutQuestionArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            layoutQuestionArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
            layoutQuestionArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // layoutTimer
            layoutTimer.Name = "layoutTimer";
            layoutTimer.Dock = DockStyle.Fill;
            layoutTimer.Margin = new Padding(0);
            layoutTimer.ColumnCount = 1;
            layoutTimer.RowCount = 4;
            layoutTimer.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutTimer.Padding = new Padding(8);
            layoutTimer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTimer.RowStyles.Add(new RowStyle(SizeType.Percent, 22F));
            layoutTimer.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            layoutTimer.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layoutTimer.RowStyles.Add(new RowStyle(SizeType.Percent, 78F));
            // lblTimer
            lblTimer.Name = "lblTimer";
            lblTimer.Dock = DockStyle.Fill;
            lblTimer.Margin = new Padding(18, 0, 18, 0);
            lblTimer.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblTimer.ForeColor = Color.White;
            lblTimer.Text = "15";
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            lblTimer.AutoEllipsis = true;
            lblTimer.BackColor = Color.FromArgb(70, 23, 143);
            // lblTimerCaption
            lblTimerCaption.Name = "lblTimerCaption";
            lblTimerCaption.Dock = DockStyle.Fill;
            lblTimerCaption.Margin = new Padding(0);
            lblTimerCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTimerCaption.ForeColor = Color.FromArgb(70, 23, 143);
            lblTimerCaption.Text = "GIÂY CÒN LẠI";
            lblTimerCaption.TextAlign = ContentAlignment.MiddleCenter;
            lblTimerCaption.AutoEllipsis = true;
            layoutTimer.Controls.Add(lblTimer, 0, 1);
            layoutTimer.Controls.Add(lblTimerCaption, 0, 2);
            // pnlMedia
            pnlMedia.Name = "pnlMedia";
            pnlMedia.Dock = DockStyle.Fill;
            pnlMedia.BackColor = Color.FromArgb(0, 147, 153);
            pnlMedia.Margin = new Padding(4, 2, 4, 2);
            // lblMediaPlaceholder
            lblMediaPlaceholder.Name = "lblMediaPlaceholder";
            lblMediaPlaceholder.Dock = DockStyle.Fill;
            lblMediaPlaceholder.Margin = new Padding(0);
            lblMediaPlaceholder.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblMediaPlaceholder.ForeColor = Color.White;
            lblMediaPlaceholder.Text = "QuizLive!\nHình ảnh câu hỏi (tùy chọn)";
            lblMediaPlaceholder.TextAlign = ContentAlignment.MiddleCenter;
            lblMediaPlaceholder.AutoEllipsis = true;
            lblMediaPlaceholder.BackColor = Color.FromArgb(0, 147, 153);
            // picQuestion
            picQuestion.Name = "picQuestion";
            picQuestion.Dock = DockStyle.Fill;
            picQuestion.SizeMode = PictureBoxSizeMode.Zoom;
            picQuestion.BackColor = Color.FromArgb(0, 147, 153);
            picQuestion.TabStop = false;
            picQuestion.Visible = false;
            pnlMedia.Controls.Add(picQuestion);
            pnlMedia.Controls.Add(lblMediaPlaceholder);
            // layoutStats
            layoutStats.Name = "layoutStats";
            layoutStats.Dock = DockStyle.Fill;
            layoutStats.Margin = new Padding(0);
            layoutStats.ColumnCount = 1;
            layoutStats.RowCount = 5;
            layoutStats.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutStats.Padding = new Padding(10, 0, 0, 0);
            layoutStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutStats.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutStats.RowStyles.Add(new RowStyle(SizeType.Percent, 22F));
            layoutStats.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            layoutStats.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layoutStats.RowStyles.Add(new RowStyle(SizeType.Percent, 78F));
            // btnSkip
            btnSkip.Name = "btnSkip";
            btnSkip.Dock = DockStyle.Fill;
            btnSkip.Margin = new Padding(12, 2, 0, 2);
            btnSkip.BackColor = Color.FromArgb(20, 105, 190);
            btnSkip.ForeColor = Color.White;
            btnSkip.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSkip.FlatStyle = FlatStyle.Flat;
            btnSkip.FlatAppearance.BorderSize = 0;
            btnSkip.UseVisualStyleBackColor = false;
            btnSkip.Cursor = Cursors.Hand;
            btnSkip.Text = "Bỏ qua";
            btnSkip.Click += btnSkip_Click;
            // lblAnswerCount
            lblAnswerCount.Name = "lblAnswerCount";
            lblAnswerCount.Dock = DockStyle.Fill;
            lblAnswerCount.Margin = new Padding(0);
            lblAnswerCount.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblAnswerCount.ForeColor = Color.FromArgb(35, 27, 49);
            lblAnswerCount.Text = "0";
            lblAnswerCount.TextAlign = ContentAlignment.MiddleCenter;
            lblAnswerCount.AutoEllipsis = true;
            // lblAnswersCaption
            lblAnswersCaption.Name = "lblAnswersCaption";
            lblAnswersCaption.Dock = DockStyle.Fill;
            lblAnswersCaption.Margin = new Padding(0);
            lblAnswersCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAnswersCaption.ForeColor = Color.FromArgb(35, 27, 49);
            lblAnswersCaption.Text = "LƯỢT TRẢ LỜI";
            lblAnswersCaption.TextAlign = ContentAlignment.MiddleCenter;
            lblAnswersCaption.AutoEllipsis = true;
            layoutStats.Controls.Add(btnSkip, 0, 0);
            layoutStats.Controls.Add(lblAnswerCount, 0, 2);
            layoutStats.Controls.Add(lblAnswersCaption, 0, 3);
            layoutQuestionArea.Controls.Add(layoutTimer, 0, 0);
            layoutQuestionArea.Controls.Add(pnlMedia, 1, 0);
            layoutQuestionArea.Controls.Add(layoutStats, 2, 0);
            // lblFeedback
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Dock = DockStyle.Fill;
            lblFeedback.Margin = new Padding(0, 6, 0, 4);
            lblFeedback.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFeedback.ForeColor = Color.FromArgb(35, 27, 49);
            lblFeedback.Text = "DEMO: bấm một đáp án để mô phỏng lượt trả lời.";
            lblFeedback.TextAlign = ContentAlignment.MiddleCenter;
            lblFeedback.AutoEllipsis = true;
            lblFeedback.BackColor = Color.White;
            // layoutAnswers
            layoutAnswers.Name = "layoutAnswers";
            layoutAnswers.Dock = DockStyle.Fill;
            layoutAnswers.Margin = new Padding(0);
            layoutAnswers.ColumnCount = 2;
            layoutAnswers.RowCount = 2;
            layoutAnswers.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutAnswers.BackColor = Color.FromArgb(244, 242, 248);
            layoutAnswers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutAnswers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutAnswers.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutAnswers.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            // btnAnswerA
            btnAnswerA.Name = "btnAnswerA";
            btnAnswerA.Dock = DockStyle.Fill;
            btnAnswerA.Margin = new Padding(4);
            btnAnswerA.BackColor = Color.FromArgb(226, 27, 60);
            btnAnswerA.ForeColor = Color.White;
            btnAnswerA.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            btnAnswerA.FlatStyle = FlatStyle.Flat;
            btnAnswerA.FlatAppearance.BorderSize = 0;
            btnAnswerA.UseVisualStyleBackColor = false;
            btnAnswerA.Cursor = Cursors.Hand;
            btnAnswerA.Text = "▲   banana";
            btnAnswerA.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerA.Padding = new Padding(22, 0, 14, 0);
            btnAnswerA.Tag = 0;
            btnAnswerA.Click += btnAnswer_Click;
            layoutAnswers.Controls.Add(btnAnswerA, 0, 0);
            // btnAnswerB
            btnAnswerB.Name = "btnAnswerB";
            btnAnswerB.Dock = DockStyle.Fill;
            btnAnswerB.Margin = new Padding(4);
            btnAnswerB.BackColor = Color.FromArgb(19, 104, 206);
            btnAnswerB.ForeColor = Color.White;
            btnAnswerB.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            btnAnswerB.FlatStyle = FlatStyle.Flat;
            btnAnswerB.FlatAppearance.BorderSize = 0;
            btnAnswerB.UseVisualStyleBackColor = false;
            btnAnswerB.Cursor = Cursors.Hand;
            btnAnswerB.Text = "◆   apple";
            btnAnswerB.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerB.Padding = new Padding(22, 0, 14, 0);
            btnAnswerB.Tag = 1;
            btnAnswerB.Click += btnAnswer_Click;
            layoutAnswers.Controls.Add(btnAnswerB, 1, 0);
            // btnAnswerC
            btnAnswerC.Name = "btnAnswerC";
            btnAnswerC.Dock = DockStyle.Fill;
            btnAnswerC.Margin = new Padding(4);
            btnAnswerC.BackColor = Color.FromArgb(211, 153, 0);
            btnAnswerC.ForeColor = Color.White;
            btnAnswerC.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            btnAnswerC.FlatStyle = FlatStyle.Flat;
            btnAnswerC.FlatAppearance.BorderSize = 0;
            btnAnswerC.UseVisualStyleBackColor = false;
            btnAnswerC.Cursor = Cursors.Hand;
            btnAnswerC.Text = "●   watermelon";
            btnAnswerC.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerC.Padding = new Padding(22, 0, 14, 0);
            btnAnswerC.Tag = 2;
            btnAnswerC.Click += btnAnswer_Click;
            layoutAnswers.Controls.Add(btnAnswerC, 0, 1);
            // btnAnswerD
            btnAnswerD.Name = "btnAnswerD";
            btnAnswerD.Dock = DockStyle.Fill;
            btnAnswerD.Margin = new Padding(4);
            btnAnswerD.BackColor = Color.FromArgb(38, 135, 14);
            btnAnswerD.ForeColor = Color.White;
            btnAnswerD.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            btnAnswerD.FlatStyle = FlatStyle.Flat;
            btnAnswerD.FlatAppearance.BorderSize = 0;
            btnAnswerD.UseVisualStyleBackColor = false;
            btnAnswerD.Cursor = Cursors.Hand;
            btnAnswerD.Text = "■   cherry";
            btnAnswerD.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerD.Padding = new Padding(22, 0, 14, 0);
            btnAnswerD.Tag = 3;
            btnAnswerD.Click += btnAnswer_Click;
            layoutAnswers.Controls.Add(btnAnswerD, 1, 1);
            // questionTimer
            questionTimer.Interval = 1000;
            questionTimer.Tick += questionTimer_Tick;
            layoutRoot.Controls.Add(layoutHeader, 0, 0);
            layoutRoot.Controls.Add(lblQuestion, 0, 1);
            layoutRoot.Controls.Add(layoutQuestionArea, 0, 2);
            layoutRoot.Controls.Add(lblFeedback, 0, 3);
            layoutRoot.Controls.Add(layoutAnswers, 0, 4);

            // Form
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 242, 248);
            ClientSize = new Size(1200, 720);
            Controls.Add(layoutRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(960, 640);
            Name = "FrmPlayGame";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Play Game";
            layoutAnswers.ResumeLayout(false);
            layoutStats.ResumeLayout(false);
            layoutTimer.ResumeLayout(false);
            layoutQuestionArea.ResumeLayout(false);
            layoutHeader.ResumeLayout(false);
            layoutRoot.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private TableLayoutPanel layoutRoot;
        private TableLayoutPanel layoutHeader;
        private Label lblBrand;
        private Label lblQuestionNumber;
        private Label lblDemo;
        private Label lblQuestion;
        private TableLayoutPanel layoutQuestionArea;
        private TableLayoutPanel layoutTimer;
        private Label lblTimer;
        private Label lblTimerCaption;
        private Panel pnlMedia;
        private Label lblMediaPlaceholder;
        private PictureBox picQuestion;
        private TableLayoutPanel layoutStats;
        private Button btnSkip;
        private Label lblAnswerCount;
        private Label lblAnswersCaption;
        private Label lblFeedback;
        private TableLayoutPanel layoutAnswers;
        private Button btnAnswerA;
        private Button btnAnswerB;
        private Button btnAnswerC;
        private Button btnAnswerD;
        private System.Windows.Forms.Timer questionTimer;
    }
}
