#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmPlayerGame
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
            lblPlayerInfo = new Label();
            btnSoundToggle = new Button();
            lblQuestion = new Label();
            layoutCenter = new TableLayoutPanel();
            layoutTimer = new TableLayoutPanel();
            lblTimer = new Label();
            lblTimerCaption = new Label();
            pnlStatusCard = new Panel();
            lblStatus = new Label();
            btnSkipMystery = new Button();
            layoutAnswers = new TableLayoutPanel();
            btnAnswerA = new Button();
            btnAnswerB = new Button();
            btnAnswerC = new Button();
            btnAnswerD = new Button();
            pnlTimeBarTrack = new Panel();
            pnlTimeBarFill = new Panel();
            questionTimer = new System.Windows.Forms.Timer(components);
            layoutRoot.SuspendLayout();
            layoutHeader.SuspendLayout();
            layoutCenter.SuspendLayout();
            layoutTimer.SuspendLayout();
            pnlStatusCard.SuspendLayout();
            layoutAnswers.SuspendLayout();
            pnlTimeBarTrack.SuspendLayout();
            SuspendLayout();

            // layoutRoot
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Margin = new Padding(0);
            layoutRoot.ColumnCount = 1;
            layoutRoot.RowCount = 5;
            layoutRoot.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutRoot.BackColor = Color.FromArgb(244, 242, 248);
            layoutRoot.Padding = new Padding(14, 12, 14, 12);
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));

            // layoutHeader
            layoutHeader.Name = "layoutHeader";
            layoutHeader.Dock = DockStyle.Fill;
            layoutHeader.Margin = new Padding(0);
            layoutHeader.ColumnCount = 4;
            layoutHeader.RowCount = 1;
            layoutHeader.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutHeader.BackColor = Color.FromArgb(70, 23, 143);
            layoutHeader.Padding = new Padding(12, 0, 12, 0);
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            layoutHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // lblBrand
            lblBrand.Name = "lblBrand";
            lblBrand.Dock = DockStyle.Fill;
            lblBrand.Margin = new Padding(0);
            lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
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
            lblQuestionNumber.Text = "Đang chờ câu hỏi...";
            lblQuestionNumber.TextAlign = ContentAlignment.MiddleCenter;
            lblQuestionNumber.AutoEllipsis = true;

            // lblPlayerInfo
            lblPlayerInfo.Name = "lblPlayerInfo";
            lblPlayerInfo.Dock = DockStyle.Fill;
            lblPlayerInfo.Margin = new Padding(0);
            lblPlayerInfo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPlayerInfo.ForeColor = Color.FromArgb(222, 207, 255);
            lblPlayerInfo.Text = "PLAYER";
            lblPlayerInfo.TextAlign = ContentAlignment.MiddleRight;
            lblPlayerInfo.AutoEllipsis = true;

            // btnSoundToggle
            btnSoundToggle.Name = "btnSoundToggle";
            btnSoundToggle.Dock = DockStyle.Fill;
            btnSoundToggle.Margin = new Padding(8, 10, 0, 10);
            btnSoundToggle.BackColor = Color.FromArgb(93, 46, 168);
            btnSoundToggle.ForeColor = Color.White;
            btnSoundToggle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSoundToggle.FlatStyle = FlatStyle.Flat;
            btnSoundToggle.FlatAppearance.BorderColor = Color.FromArgb(182, 148, 245);
            btnSoundToggle.FlatAppearance.BorderSize = 1;
            btnSoundToggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(118, 66, 198);
            btnSoundToggle.Cursor = Cursors.Hand;
            btnSoundToggle.Text = "Âm: BẬT";

            layoutHeader.Controls.Add(lblBrand, 0, 0);
            layoutHeader.Controls.Add(lblQuestionNumber, 1, 0);
            layoutHeader.Controls.Add(lblPlayerInfo, 2, 0);
            layoutHeader.Controls.Add(btnSoundToggle, 3, 0);

            // lblQuestion
            lblQuestion.Name = "lblQuestion";
            lblQuestion.AutoSize = false;
            lblQuestion.Dock = DockStyle.Fill;
            lblQuestion.Margin = new Padding(0, 8, 0, 6);
            lblQuestion.Padding = new Padding(24, 12, 24, 12);
            lblQuestion.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblQuestion.ForeColor = Color.FromArgb(35, 27, 49);
            lblQuestion.BackColor = Color.White;
            lblQuestion.Text = "Đang chờ câu hỏi từ Server...";
            lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            lblQuestion.AutoEllipsis = false;
            lblQuestion.UseMnemonic = false;

            // layoutCenter
            layoutCenter.Name = "layoutCenter";
            layoutCenter.Dock = DockStyle.Fill;
            layoutCenter.Margin = new Padding(0, 2, 0, 6);
            layoutCenter.ColumnCount = 2;
            layoutCenter.RowCount = 1;
            layoutCenter.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            layoutCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutCenter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // layoutTimer
            layoutTimer.Name = "layoutTimer";
            layoutTimer.Dock = DockStyle.Fill;
            layoutTimer.Margin = new Padding(0, 0, 10, 0);
            layoutTimer.ColumnCount = 1;
            layoutTimer.RowCount = 2;
            layoutTimer.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutTimer.BackColor = Color.White;
            layoutTimer.Padding = new Padding(10, 6, 10, 4);
            layoutTimer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTimer.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            layoutTimer.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));

            // lblTimer
            lblTimer.Name = "lblTimer";
            lblTimer.Dock = DockStyle.Fill;
            lblTimer.Margin = new Padding(8, 0, 8, 2);
            lblTimer.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTimer.ForeColor = Color.White;
            lblTimer.Text = "--";
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            lblTimer.BackColor = Color.FromArgb(70, 23, 143);

            // lblTimerCaption
            lblTimerCaption.Name = "lblTimerCaption";
            lblTimerCaption.Dock = DockStyle.Fill;
            lblTimerCaption.Margin = new Padding(0);
            lblTimerCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTimerCaption.ForeColor = Color.FromArgb(70, 23, 143);
            lblTimerCaption.Text = "GIÂY CÒN LẠI";
            lblTimerCaption.TextAlign = ContentAlignment.MiddleCenter;

            layoutTimer.Controls.Add(lblTimer, 0, 0);
            layoutTimer.Controls.Add(lblTimerCaption, 0, 1);

            // pnlStatusCard
            pnlStatusCard.Name = "pnlStatusCard";
            pnlStatusCard.Dock = DockStyle.Fill;
            pnlStatusCard.Margin = new Padding(0);
            pnlStatusCard.BackColor = Color.White;
            pnlStatusCard.Padding = new Padding(14, 6, 14, 6);

            // lblStatus
            lblStatus.Name = "lblStatus";
            lblStatus.AutoSize = false;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(70, 23, 143);
            lblStatus.Text = "Đang kết nối phiên chơi, vui lòng chờ câu hỏi đầu tiên...";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.AutoEllipsis = false;
            lblStatus.UseMnemonic = false;

            // btnSkipMystery
            btnSkipMystery.Name = "btnSkipMystery";
            btnSkipMystery.Dock = DockStyle.Right;
            btnSkipMystery.Width = 148;
            btnSkipMystery.BackColor = Color.FromArgb(70, 23, 143);
            btnSkipMystery.ForeColor = Color.White;
            btnSkipMystery.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSkipMystery.FlatStyle = FlatStyle.Flat;
            btnSkipMystery.FlatAppearance.BorderSize = 0;
            btnSkipMystery.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 38, 178);
            btnSkipMystery.Cursor = Cursors.Hand;
            btnSkipMystery.Text = "Bỏ qua";
            btnSkipMystery.UseVisualStyleBackColor = false;
            btnSkipMystery.UseMnemonic = false;
            btnSkipMystery.Visible = false;

            pnlStatusCard.Controls.Add(lblStatus);
            pnlStatusCard.Controls.Add(btnSkipMystery);

            layoutCenter.Controls.Add(layoutTimer, 0, 0);
            layoutCenter.Controls.Add(pnlStatusCard, 1, 0);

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
            btnAnswerA.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnAnswerA.FlatStyle = FlatStyle.Flat;
            btnAnswerA.FlatAppearance.BorderSize = 0;
            btnAnswerA.UseVisualStyleBackColor = false;
            btnAnswerA.UseMnemonic = false;
            btnAnswerA.Text = "▲   ...";
            btnAnswerA.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerA.Padding = new Padding(18, 6, 14, 6);
            btnAnswerA.Tag = "A";
            btnAnswerA.Enabled = false;
            btnAnswerA.Click += btnAnswer_Click;
            layoutAnswers.Controls.Add(btnAnswerA, 0, 0);

            // btnAnswerB
            btnAnswerB.Name = "btnAnswerB";
            btnAnswerB.Dock = DockStyle.Fill;
            btnAnswerB.Margin = new Padding(4);
            btnAnswerB.BackColor = Color.FromArgb(19, 104, 206);
            btnAnswerB.ForeColor = Color.White;
            btnAnswerB.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnAnswerB.FlatStyle = FlatStyle.Flat;
            btnAnswerB.FlatAppearance.BorderSize = 0;
            btnAnswerB.UseVisualStyleBackColor = false;
            btnAnswerB.UseMnemonic = false;
            btnAnswerB.Text = "◆   ...";
            btnAnswerB.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerB.Padding = new Padding(18, 6, 14, 6);
            btnAnswerB.Tag = "B";
            btnAnswerB.Enabled = false;
            btnAnswerB.Click += btnAnswer_Click;
            layoutAnswers.Controls.Add(btnAnswerB, 1, 0);

            // btnAnswerC
            btnAnswerC.Name = "btnAnswerC";
            btnAnswerC.Dock = DockStyle.Fill;
            btnAnswerC.Margin = new Padding(4);
            btnAnswerC.BackColor = Color.FromArgb(211, 153, 0);
            btnAnswerC.ForeColor = Color.White;
            btnAnswerC.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnAnswerC.FlatStyle = FlatStyle.Flat;
            btnAnswerC.FlatAppearance.BorderSize = 0;
            btnAnswerC.UseVisualStyleBackColor = false;
            btnAnswerC.UseMnemonic = false;
            btnAnswerC.Text = "●   ...";
            btnAnswerC.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerC.Padding = new Padding(18, 6, 14, 6);
            btnAnswerC.Tag = "C";
            btnAnswerC.Enabled = false;
            btnAnswerC.Click += btnAnswer_Click;
            layoutAnswers.Controls.Add(btnAnswerC, 0, 1);

            // btnAnswerD
            btnAnswerD.Name = "btnAnswerD";
            btnAnswerD.Dock = DockStyle.Fill;
            btnAnswerD.Margin = new Padding(4);
            btnAnswerD.BackColor = Color.FromArgb(38, 135, 14);
            btnAnswerD.ForeColor = Color.White;
            btnAnswerD.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnAnswerD.FlatStyle = FlatStyle.Flat;
            btnAnswerD.FlatAppearance.BorderSize = 0;
            btnAnswerD.UseVisualStyleBackColor = false;
            btnAnswerD.UseMnemonic = false;
            btnAnswerD.Text = "■   ...";
            btnAnswerD.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerD.Padding = new Padding(18, 6, 14, 6);
            btnAnswerD.Tag = "D";
            btnAnswerD.Enabled = false;
            btnAnswerD.Click += btnAnswer_Click;
            layoutAnswers.Controls.Add(btnAnswerD, 1, 1);

            // pnlTimeBarTrack
            pnlTimeBarTrack.Name = "pnlTimeBarTrack";
            pnlTimeBarTrack.Dock = DockStyle.Fill;
            pnlTimeBarTrack.Margin = new Padding(4, 6, 4, 0);
            pnlTimeBarTrack.BackColor = Color.FromArgb(215, 210, 228);
            pnlTimeBarTrack.SizeChanged += pnlTimeBarTrack_SizeChanged;

            // pnlTimeBarFill
            pnlTimeBarFill.Name = "pnlTimeBarFill";
            pnlTimeBarFill.Location = new Point(0, 0);
            pnlTimeBarFill.Size = new Size(0, 14);
            pnlTimeBarFill.BackColor = Color.FromArgb(70, 23, 143);
            pnlTimeBarTrack.Controls.Add(pnlTimeBarFill);

            // questionTimer
            questionTimer.Interval = 50;
            questionTimer.Tick += questionTimer_Tick;

            layoutRoot.Controls.Add(layoutHeader, 0, 0);
            layoutRoot.Controls.Add(lblQuestion, 0, 1);
            layoutRoot.Controls.Add(layoutCenter, 0, 2);
            layoutRoot.Controls.Add(layoutAnswers, 0, 3);
            layoutRoot.Controls.Add(pnlTimeBarTrack, 0, 4);

            // Form
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 242, 248);
            ClientSize = new Size(1120, 680);
            Controls.Add(layoutRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 600);
            Name = "FrmPlayerGame";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Player";

            pnlTimeBarTrack.ResumeLayout(false);
            layoutAnswers.ResumeLayout(false);
            pnlStatusCard.ResumeLayout(false);
            layoutTimer.ResumeLayout(false);
            layoutCenter.ResumeLayout(false);
            layoutHeader.ResumeLayout(false);
            layoutRoot.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private TableLayoutPanel layoutRoot;
        private TableLayoutPanel layoutHeader;
        private Label lblBrand;
        private Label lblQuestionNumber;
        private Label lblPlayerInfo;
        private Button btnSoundToggle;
        private Label lblQuestion;
        private TableLayoutPanel layoutCenter;
        private TableLayoutPanel layoutTimer;
        private Label lblTimer;
        private Label lblTimerCaption;
        private Panel pnlStatusCard;
        private Label lblStatus;
        private Button btnSkipMystery;
        private TableLayoutPanel layoutAnswers;
        private Button btnAnswerA;
        private Button btnAnswerB;
        private Button btnAnswerC;
        private Button btnAnswerD;
        private Panel pnlTimeBarTrack;
        private Panel pnlTimeBarFill;
        private System.Windows.Forms.Timer questionTimer;
    }
}
