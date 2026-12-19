#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmMysteryBox
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel layoutRoot;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblCountdown;
        private TableLayoutPanel layoutBoxes;
        private Button btnBox0;
        private Button btnBox1;
        private Button btnBox2;
        private Button btnBox3;
        private Panel pnlFooter;
        private Label lblFooterMessage;
        private Button btnSkip;
        private System.Windows.Forms.Timer countdownTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            layoutRoot = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblCountdown = new Label();
            layoutBoxes = new TableLayoutPanel();
            btnBox0 = new Button();
            btnBox1 = new Button();
            btnBox2 = new Button();
            btnBox3 = new Button();
            pnlFooter = new Panel();
            lblFooterMessage = new Label();
            btnSkip = new Button();
            countdownTimer = new System.Windows.Forms.Timer(components);

            layoutRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            layoutBoxes.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // layoutRoot
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Padding = new Padding(18, 14, 18, 14);
            layoutRoot.BackColor = Color.FromArgb(28, 17, 54);
            layoutRoot.ColumnCount = 1;
            layoutRoot.RowCount = 3;
            layoutRoot.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));

            // pnlHeader
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Margin = new Padding(0, 0, 0, 8);
            pnlHeader.BackColor = Color.FromArgb(46, 22, 92);
            pnlHeader.Padding = new Padding(16, 10, 14, 10);

            lblCountdown.Name = "lblCountdown";
            lblCountdown.AutoSize = false;
            lblCountdown.Dock = DockStyle.Right;
            lblCountdown.Width = 78;
            lblCountdown.BackColor = Color.FromArgb(74, 29, 138);
            lblCountdown.ForeColor = Color.FromArgb(255, 213, 79);
            lblCountdown.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblCountdown.Text = "10s";
            lblCountdown.TextAlign = ContentAlignment.MiddleCenter;
            lblCountdown.UseMnemonic = false;

            lblTitle.Name = "lblTitle";
            lblTitle.AutoSize = false;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 30;
            lblTitle.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 213, 79);
            lblTitle.Text = "HỘP QUÀ BÍ ẨN";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;

            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.AutoSize = false;
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(220, 206, 250);
            lblSubtitle.Text = "Chọn 1 hộp quà để mở chức năng ngẫu nhiên!";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            lblSubtitle.UseMnemonic = false;

            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblCountdown);

            // layoutBoxes
            layoutBoxes.Name = "layoutBoxes";
            layoutBoxes.Dock = DockStyle.Fill;
            layoutBoxes.Margin = new Padding(0, 4, 0, 8);
            layoutBoxes.BackColor = Color.FromArgb(28, 17, 54);
            layoutBoxes.ColumnCount = 2;
            layoutBoxes.RowCount = 2;
            layoutBoxes.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layoutBoxes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutBoxes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutBoxes.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutBoxes.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            ConfigureBoxButton(btnBox0, "btnBox0", 0);
            ConfigureBoxButton(btnBox1, "btnBox1", 1);
            ConfigureBoxButton(btnBox2, "btnBox2", 2);
            ConfigureBoxButton(btnBox3, "btnBox3", 3);

            layoutBoxes.Controls.Add(btnBox0, 0, 0);
            layoutBoxes.Controls.Add(btnBox1, 1, 0);
            layoutBoxes.Controls.Add(btnBox2, 0, 1);
            layoutBoxes.Controls.Add(btnBox3, 1, 1);

            // pnlFooter
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Margin = new Padding(0);
            pnlFooter.BackColor = Color.FromArgb(28, 17, 54);
            pnlFooter.Padding = new Padding(4, 6, 4, 2);

            btnSkip.Name = "btnSkip";
            btnSkip.Dock = DockStyle.Right;
            btnSkip.Width = 156;
            btnSkip.BackColor = Color.FromArgb(62, 42, 102);
            btnSkip.ForeColor = Color.White;
            btnSkip.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSkip.FlatStyle = FlatStyle.Flat;
            btnSkip.FlatAppearance.BorderColor = Color.FromArgb(148, 120, 210);
            btnSkip.FlatAppearance.BorderSize = 1;
            btnSkip.FlatAppearance.MouseOverBackColor = Color.FromArgb(88, 58, 140);
            btnSkip.Cursor = Cursors.Hand;
            btnSkip.Text = "Bỏ qua";
            btnSkip.UseVisualStyleBackColor = false;
            btnSkip.UseMnemonic = false;

            lblFooterMessage.Name = "lblFooterMessage";
            lblFooterMessage.AutoSize = false;
            lblFooterMessage.Dock = DockStyle.Fill;
            lblFooterMessage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFooterMessage.ForeColor = Color.FromArgb(228, 216, 255);
            lblFooterMessage.Padding = new Padding(0, 0, 12, 0);
            lblFooterMessage.Text = "Chọn 1 hộp quà bí ẩn hoặc bấm Bỏ qua để tiếp tục câu hỏi.";
            lblFooterMessage.TextAlign = ContentAlignment.MiddleLeft;
            lblFooterMessage.UseMnemonic = false;

            pnlFooter.Controls.Add(lblFooterMessage);
            pnlFooter.Controls.Add(btnSkip);

            // countdownTimer
            countdownTimer.Interval = 100;

            layoutRoot.Controls.Add(pnlHeader, 0, 0);
            layoutRoot.Controls.Add(layoutBoxes, 0, 1);
            layoutRoot.Controls.Add(pnlFooter, 0, 2);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(28, 17, 54);
            ClientSize = new Size(700, 470);
            Controls.Add(layoutRoot);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMysteryBox";
            StartPosition = FormStartPosition.CenterParent;
            Text = "QuizLive - Hộp quà bí ẩn";

            pnlFooter.ResumeLayout(false);
            layoutBoxes.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            layoutRoot.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureBoxButton(Button btn, string name, int index)
        {
            btn.Name = name;
            btn.Tag = index;
            btn.Dock = DockStyle.Fill;
            btn.Margin = new Padding(8);
            btn.BackColor = Color.FromArgb(75, 35, 136);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(255, 213, 79);
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 48, 176);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(58, 25, 110);
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.UseVisualStyleBackColor = false;
            btn.UseMnemonic = false;
        }
    }
}
