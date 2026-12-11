
namespace QUIZLIVE.client.Forms
{
    partial class FrmHostWaitingRoom
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel tableRoot;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.TableLayoutPanel tableHeader;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.TableLayoutPanel tableBody;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelPlayers;

        private System.Windows.Forms.Panel panelRoomCard;
        private System.Windows.Forms.TableLayoutPanel tableRoomCard;
        private System.Windows.Forms.Panel panelQuizHeader;
        private System.Windows.Forms.Label lblCaption;
        private System.Windows.Forms.Label lblTenBoCauHoi;

        private System.Windows.Forms.TableLayoutPanel tablePinSection;
        private System.Windows.Forms.Panel panelPinInfo;
        private System.Windows.Forms.TableLayoutPanel tablePinInfo;

        private System.Windows.Forms.TableLayoutPanel tableStep1;
        private System.Windows.Forms.Label lblStep1;
        private System.Windows.Forms.Label lblInstruction1;
        private System.Windows.Forms.Label lblClientInfo;

        private System.Windows.Forms.TableLayoutPanel tableStep2;
        private System.Windows.Forms.Label lblStep2;
        private System.Windows.Forms.Label lblInstruction2;
        private System.Windows.Forms.Label lblPin;
        private System.Windows.Forms.Button btnCopyPin;

        private System.Windows.Forms.Panel panelInstruction;
        private System.Windows.Forms.Label lblJoinTitle;
        private System.Windows.Forms.Label lblJoinHint;

        private System.Windows.Forms.TableLayoutPanel tableFooter;
        private System.Windows.Forms.Button btnStart;

        private System.Windows.Forms.TableLayoutPanel tablePlayers;
        private System.Windows.Forms.Label lblPlayerTitle;
        private System.Windows.Forms.Label lblPlayerCount;
        private System.Windows.Forms.FlowLayoutPanel flpPlayers;
        private System.Windows.Forms.Label lblPlayerEmpty;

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
            tableRoot = new TableLayoutPanel();
            panelHeader = new Panel();
            tableHeader = new TableLayoutPanel();
            lblLogo = new Label();
            lblHeaderTitle = new Label();
            btnClose = new Button();
            tableBody = new TableLayoutPanel();
            panelMain = new Panel();
            panelRoomCard = new Panel();
            tableRoomCard = new TableLayoutPanel();
            panelQuizHeader = new Panel();
            lblTenBoCauHoi = new Label();
            lblCaption = new Label();
            tablePinSection = new TableLayoutPanel();
            panelPinInfo = new Panel();
            tablePinInfo = new TableLayoutPanel();
            tableStep1 = new TableLayoutPanel();
            lblStep1 = new Label();
            lblInstruction1 = new Label();
            lblClientInfo = new Label();
            tableStep2 = new TableLayoutPanel();
            lblStep2 = new Label();
            lblInstruction2 = new Label();
            lblPin = new Label();
            btnCopyPin = new Button();
            panelInstruction = new Panel();
            lblJoinHint = new Label();
            lblJoinTitle = new Label();
            tableFooter = new TableLayoutPanel();
            btnStart = new Button();
            panelPlayers = new Panel();
            tablePlayers = new TableLayoutPanel();
            lblPlayerTitle = new Label();
            flpPlayers = new FlowLayoutPanel();
            lblPlayerEmpty = new Label();
            lblPlayerCount = new Label();
            tableRoot.SuspendLayout();
            panelHeader.SuspendLayout();
            tableHeader.SuspendLayout();
            tableBody.SuspendLayout();
            panelMain.SuspendLayout();
            panelRoomCard.SuspendLayout();
            tableRoomCard.SuspendLayout();
            panelQuizHeader.SuspendLayout();
            tablePinSection.SuspendLayout();
            panelPinInfo.SuspendLayout();
            tablePinInfo.SuspendLayout();
            tableStep1.SuspendLayout();
            tableStep2.SuspendLayout();
            panelInstruction.SuspendLayout();
            tableFooter.SuspendLayout();
            panelPlayers.SuspendLayout();
            tablePlayers.SuspendLayout();
            flpPlayers.SuspendLayout();
            SuspendLayout();
            // 
            // tableRoot
            // 
            tableRoot.BackColor = Color.FromArgb(10, 10, 10);
            tableRoot.ColumnCount = 1;
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableRoot.Controls.Add(panelHeader, 0, 0);
            tableRoot.Controls.Add(tableBody, 0, 1);
            tableRoot.Dock = DockStyle.Fill;
            tableRoot.Location = new Point(0, 0);
            tableRoot.Margin = new Padding(0);
            tableRoot.Name = "tableRoot";
            tableRoot.RowCount = 2;
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableRoot.Size = new Size(1440, 850);
            tableRoot.TabIndex = 0;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(18, 18, 18);
            panelHeader.Controls.Add(tableHeader);
            panelHeader.Dock = DockStyle.Fill;
            panelHeader.Location = new Point(3, 3);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(25, 5, 25, 5);
            panelHeader.Size = new Size(1434, 59);
            panelHeader.TabIndex = 0;
            // 
            // tableHeader
            // 
            tableHeader.BackColor = Color.FromArgb(18, 18, 18);
            tableHeader.ColumnCount = 3;
            tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableHeader.Controls.Add(lblLogo, 0, 0);
            tableHeader.Controls.Add(lblHeaderTitle, 1, 0);
            tableHeader.Controls.Add(btnClose, 2, 0);
            tableHeader.Dock = DockStyle.Fill;
            tableHeader.Location = new Point(25, 5);
            tableHeader.Name = "tableHeader";
            tableHeader.RowCount = 1;
            tableHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableHeader.Size = new Size(1384, 49);
            tableHeader.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Fill;
            lblLogo.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(3, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(340, 49);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "QUIZLIVE";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Dock = DockStyle.Fill;
            lblHeaderTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(349, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(686, 49);
            lblHeaderTitle.TabIndex = 1;
            lblHeaderTitle.Text = "PHÒNG CHỜ HOST";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(55, 55, 55);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1271, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 40);
            btnClose.TabIndex = 2;
            btnClose.Text = "ĐÓNG";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // tableBody
            // 
            tableBody.BackColor = Color.FromArgb(10, 10, 10);
            tableBody.ColumnCount = 2;
            tableBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 78F));
            tableBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tableBody.Controls.Add(panelMain, 0, 0);
            tableBody.Controls.Add(panelPlayers, 1, 0);
            tableBody.Dock = DockStyle.Fill;
            tableBody.Location = new Point(0, 65);
            tableBody.Margin = new Padding(0);
            tableBody.Name = "tableBody";
            tableBody.RowCount = 1;
            tableBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableBody.Size = new Size(1440, 785);
            tableBody.TabIndex = 1;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(10, 10, 10);
            panelMain.Controls.Add(panelRoomCard);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(3, 3);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(35, 30, 35, 30);
            panelMain.Size = new Size(1117, 779);
            panelMain.TabIndex = 0;
            // 
            // panelRoomCard
            // 
            panelRoomCard.BackColor = Color.FromArgb(10, 10, 10);
            panelRoomCard.BorderStyle = BorderStyle.FixedSingle;
            panelRoomCard.Controls.Add(tableRoomCard);
            panelRoomCard.Dock = DockStyle.Fill;
            panelRoomCard.Location = new Point(35, 30);
            panelRoomCard.Name = "panelRoomCard";
            panelRoomCard.Padding = new Padding(18);
            panelRoomCard.Size = new Size(1047, 719);
            panelRoomCard.TabIndex = 0;
            // 
            // tableRoomCard
            // 
            tableRoomCard.ColumnCount = 1;
            tableRoomCard.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableRoomCard.Controls.Add(panelQuizHeader, 0, 0);
            tableRoomCard.Controls.Add(tablePinSection, 0, 1);
            tableRoomCard.Controls.Add(tableFooter, 0, 2);
            tableRoomCard.Dock = DockStyle.Fill;
            tableRoomCard.Location = new Point(18, 18);
            tableRoomCard.Name = "tableRoomCard";
            tableRoomCard.RowCount = 3;
            tableRoomCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tableRoomCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableRoomCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tableRoomCard.Size = new Size(1009, 681);
            tableRoomCard.TabIndex = 0;
            // 
            // panelQuizHeader
            // 
            panelQuizHeader.BackColor = Color.FromArgb(10, 10, 10);
            panelQuizHeader.Controls.Add(lblTenBoCauHoi);
            panelQuizHeader.Controls.Add(lblCaption);
            panelQuizHeader.Dock = DockStyle.Fill;
            panelQuizHeader.Location = new Point(3, 3);
            panelQuizHeader.Name = "panelQuizHeader";
            panelQuizHeader.Size = new Size(1003, 84);
            panelQuizHeader.TabIndex = 0;
            // 
            // lblTenBoCauHoi
            // 
            lblTenBoCauHoi.Dock = DockStyle.Fill;
            lblTenBoCauHoi.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTenBoCauHoi.ForeColor = Color.White;
            lblTenBoCauHoi.Location = new Point(0, 28);
            lblTenBoCauHoi.Name = "lblTenBoCauHoi";
            lblTenBoCauHoi.Size = new Size(1003, 56);
            lblTenBoCauHoi.TabIndex = 0;
            lblTenBoCauHoi.Text = "Tên bộ câu hỏi";
            lblTenBoCauHoi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCaption
            // 
            lblCaption.Dock = DockStyle.Top;
            lblCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCaption.ForeColor = Color.Silver;
            lblCaption.Location = new Point(0, 0);
            lblCaption.Name = "lblCaption";
            lblCaption.Size = new Size(1003, 28);
            lblCaption.TabIndex = 1;
            lblCaption.Text = "BỘ CÂU HỎI ĐÃ CHỌN";
            lblCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tablePinSection
            // 
            tablePinSection.ColumnCount = 2;
            tablePinSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 77F));
            tablePinSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            tablePinSection.Controls.Add(panelPinInfo, 0, 0);
            tablePinSection.Controls.Add(panelInstruction, 1, 0);
            tablePinSection.Dock = DockStyle.Fill;
            tablePinSection.Location = new Point(3, 93);
            tablePinSection.Name = "tablePinSection";
            tablePinSection.Padding = new Padding(0, 5, 0, 5);
            tablePinSection.RowCount = 1;
            tablePinSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tablePinSection.Size = new Size(1003, 495);
            tablePinSection.TabIndex = 1;
            // 
            // panelPinInfo
            // 
            panelPinInfo.BackColor = Color.FromArgb(38, 38, 38);
            panelPinInfo.Controls.Add(tablePinInfo);
            panelPinInfo.Dock = DockStyle.Fill;
            panelPinInfo.Location = new Point(0, 5);
            panelPinInfo.Margin = new Padding(0, 0, 10, 0);
            panelPinInfo.Name = "panelPinInfo";
            panelPinInfo.Padding = new Padding(12);
            panelPinInfo.Size = new Size(762, 485);
            panelPinInfo.TabIndex = 0;
            // 
            // tablePinInfo
            // 
            tablePinInfo.ColumnCount = 1;
            tablePinInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tablePinInfo.Controls.Add(tableStep1, 0, 0);
            tablePinInfo.Controls.Add(tableStep2, 0, 1);
            tablePinInfo.Dock = DockStyle.Fill;
            tablePinInfo.Location = new Point(12, 12);
            tablePinInfo.Name = "tablePinInfo";
            tablePinInfo.RowCount = 2;
            tablePinInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tablePinInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tablePinInfo.Size = new Size(738, 461);
            tablePinInfo.TabIndex = 0;
            // 
            // tableStep1
            // 
            tableStep1.ColumnCount = 3;
            tableStep1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65F));
            tableStep1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            tableStep1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableStep1.Controls.Add(lblStep1, 0, 0);
            tableStep1.Controls.Add(lblInstruction1, 1, 0);
            tableStep1.Controls.Add(lblClientInfo, 2, 0);
            tableStep1.Dock = DockStyle.Fill;
            tableStep1.Location = new Point(3, 3);
            tableStep1.Name = "tableStep1";
            tableStep1.RowCount = 1;
            tableStep1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableStep1.Size = new Size(732, 224);
            tableStep1.TabIndex = 0;
            // 
            // lblStep1
            // 
            lblStep1.BackColor = Color.FromArgb(65, 65, 65);
            lblStep1.Dock = DockStyle.Fill;
            lblStep1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblStep1.ForeColor = Color.White;
            lblStep1.Location = new Point(3, 0);
            lblStep1.Name = "lblStep1";
            lblStep1.Size = new Size(59, 224);
            lblStep1.TabIndex = 0;
            lblStep1.Text = "1";
            lblStep1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInstruction1
            // 
            lblInstruction1.Dock = DockStyle.Fill;
            lblInstruction1.Font = new Font("Segoe UI", 13F);
            lblInstruction1.ForeColor = Color.White;
            lblInstruction1.Location = new Point(68, 0);
            lblInstruction1.Name = "lblInstruction1";
            lblInstruction1.Size = new Size(184, 224);
            lblInstruction1.TabIndex = 1;
            lblInstruction1.Text = "Tham gia bằng ứng dụng";
            lblInstruction1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblClientInfo
            // 
            lblClientInfo.Dock = DockStyle.Fill;
            lblClientInfo.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblClientInfo.ForeColor = Color.White;
            lblClientInfo.Location = new Point(258, 0);
            lblClientInfo.Name = "lblClientInfo";
            lblClientInfo.Size = new Size(471, 224);
            lblClientInfo.TabIndex = 2;
            lblClientInfo.Text = "QUIZLIVE PLAYER";
            lblClientInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableStep2
            // 
            tableStep2.ColumnCount = 4;
            tableStep2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65F));
            tableStep2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            tableStep2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableStep2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75F));
            tableStep2.Controls.Add(lblStep2, 0, 0);
            tableStep2.Controls.Add(lblInstruction2, 1, 0);
            tableStep2.Controls.Add(lblPin, 2, 0);
            tableStep2.Controls.Add(btnCopyPin, 3, 0);
            tableStep2.Dock = DockStyle.Fill;
            tableStep2.Location = new Point(3, 233);
            tableStep2.Name = "tableStep2";
            tableStep2.RowCount = 1;
            tableStep2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableStep2.Size = new Size(732, 225);
            tableStep2.TabIndex = 1;
            // 
            // lblStep2
            // 
            lblStep2.BackColor = Color.FromArgb(65, 65, 65);
            lblStep2.Dock = DockStyle.Fill;
            lblStep2.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblStep2.ForeColor = Color.White;
            lblStep2.Location = new Point(3, 0);
            lblStep2.Name = "lblStep2";
            lblStep2.Size = new Size(59, 225);
            lblStep2.TabIndex = 0;
            lblStep2.Text = "2";
            lblStep2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInstruction2
            // 
            lblInstruction2.Dock = DockStyle.Fill;
            lblInstruction2.Font = new Font("Segoe UI", 13F);
            lblInstruction2.ForeColor = Color.White;
            lblInstruction2.Location = new Point(68, 0);
            lblInstruction2.Name = "lblInstruction2";
            lblInstruction2.Size = new Size(184, 225);
            lblInstruction2.TabIndex = 1;
            lblInstruction2.Text = "Nhập mã tham gia";
            lblInstruction2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPin
            // 
            lblPin.Dock = DockStyle.Fill;
            lblPin.Font = new Font("Segoe UI", 42F, FontStyle.Bold);
            lblPin.ForeColor = Color.White;
            lblPin.Location = new Point(258, 0);
            lblPin.Name = "lblPin";
            lblPin.Size = new Size(396, 225);
            lblPin.TabIndex = 2;
            lblPin.Text = "------";
            lblPin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCopyPin
            // 
            btnCopyPin.BackColor = Color.FromArgb(75, 75, 75);
            btnCopyPin.Cursor = Cursors.Hand;
            btnCopyPin.Dock = DockStyle.Fill;
            btnCopyPin.FlatAppearance.BorderSize = 0;
            btnCopyPin.FlatStyle = FlatStyle.Flat;
            btnCopyPin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCopyPin.ForeColor = Color.White;
            btnCopyPin.Location = new Point(662, 5);
            btnCopyPin.Margin = new Padding(5);
            btnCopyPin.Name = "btnCopyPin";
            btnCopyPin.Size = new Size(65, 215);
            btnCopyPin.TabIndex = 3;
            btnCopyPin.Text = "COPY";
            btnCopyPin.UseVisualStyleBackColor = false;
            // 
            // panelInstruction
            // 
            panelInstruction.BackColor = Color.FromArgb(38, 38, 38);
            panelInstruction.Controls.Add(lblJoinHint);
            panelInstruction.Controls.Add(lblJoinTitle);
            panelInstruction.Dock = DockStyle.Fill;
            panelInstruction.Location = new Point(775, 8);
            panelInstruction.Name = "panelInstruction";
            panelInstruction.Padding = new Padding(12);
            panelInstruction.Size = new Size(225, 479);
            panelInstruction.TabIndex = 1;
            // 
            // lblJoinHint
            // 
            lblJoinHint.Dock = DockStyle.Fill;
            lblJoinHint.Font = new Font("Segoe UI", 12F);
            lblJoinHint.ForeColor = Color.Gainsboro;
            lblJoinHint.Location = new Point(12, 77);
            lblJoinHint.Name = "lblJoinHint";
            lblJoinHint.Size = new Size(201, 390);
            lblJoinHint.TabIndex = 0;
            lblJoinHint.Text = "Mở ứng dụng QuizLive Player và nhập mã PIN được hiển thị bên trái để tham gia.";
            lblJoinHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblJoinTitle
            // 
            lblJoinTitle.Dock = DockStyle.Top;
            lblJoinTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblJoinTitle.ForeColor = Color.White;
            lblJoinTitle.Location = new Point(12, 12);
            lblJoinTitle.Name = "lblJoinTitle";
            lblJoinTitle.Size = new Size(201, 65);
            lblJoinTitle.TabIndex = 1;
            lblJoinTitle.Text = "THAM GIA PHÒNG";
            lblJoinTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableFooter
            // 
            tableFooter.ColumnCount = 3;
            tableFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableFooter.Controls.Add(btnStart, 1, 0);
            tableFooter.Dock = DockStyle.Fill;
            tableFooter.Location = new Point(3, 594);
            tableFooter.Name = "tableFooter";
            tableFooter.RowCount = 1;
            tableFooter.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableFooter.Size = new Size(1003, 84);
            tableFooter.TabIndex = 2;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(218, 20, 145);
            btnStart.Cursor = Cursors.Hand;
            btnStart.Dock = DockStyle.Fill;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(155, 12);
            btnStart.Margin = new Padding(5, 12, 5, 12);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(692, 60);
            btnStart.TabIndex = 0;
            btnStart.Text = "BẮT ĐẦU";
            btnStart.UseVisualStyleBackColor = false;
            // 
            // panelPlayers
            // 
            panelPlayers.BackColor = Color.FromArgb(18, 18, 18);
            panelPlayers.BorderStyle = BorderStyle.FixedSingle;
            panelPlayers.Controls.Add(tablePlayers);
            panelPlayers.Dock = DockStyle.Fill;
            panelPlayers.Location = new Point(1126, 3);
            panelPlayers.Name = "panelPlayers";
            panelPlayers.Padding = new Padding(12);
            panelPlayers.Size = new Size(311, 779);
            panelPlayers.TabIndex = 1;
            // 
            // tablePlayers
            // 
            tablePlayers.ColumnCount = 1;
            tablePlayers.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tablePlayers.Controls.Add(lblPlayerTitle, 0, 0);
            tablePlayers.Controls.Add(flpPlayers, 0, 1);
            tablePlayers.Dock = DockStyle.Fill;
            tablePlayers.Location = new Point(12, 12);
            tablePlayers.Name = "tablePlayers";
            tablePlayers.RowCount = 2;
            tablePlayers.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tablePlayers.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablePlayers.Size = new Size(285, 753);
            tablePlayers.TabIndex = 0;
            // 
            // lblPlayerTitle
            // 
            lblPlayerTitle.Dock = DockStyle.Fill;
            lblPlayerTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPlayerTitle.ForeColor = Color.White;
            lblPlayerTitle.Location = new Point(3, 0);
            lblPlayerTitle.Name = "lblPlayerTitle";
            lblPlayerTitle.Size = new Size(279, 70);
            lblPlayerTitle.TabIndex = 0;
            lblPlayerTitle.Text = "NGƯỜI THAM GIA                         0";
            lblPlayerTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flpPlayers
            // 
            flpPlayers.AutoScroll = true;
            flpPlayers.BackColor = Color.Transparent;
            flpPlayers.Controls.Add(lblPlayerEmpty);
            flpPlayers.Dock = DockStyle.Fill;
            flpPlayers.FlowDirection = FlowDirection.TopDown;
            flpPlayers.Location = new Point(3, 73);
            flpPlayers.Name = "flpPlayers";
            flpPlayers.Padding = new Padding(3);
            flpPlayers.Size = new Size(279, 677);
            flpPlayers.TabIndex = 1;
            flpPlayers.WrapContents = false;
            // 
            // lblPlayerEmpty
            // 
            lblPlayerEmpty.Font = new Font("Segoe UI", 12F);
            lblPlayerEmpty.ForeColor = Color.Gray;
            lblPlayerEmpty.Location = new Point(5, 18);
            lblPlayerEmpty.Margin = new Padding(2, 15, 2, 2);
            lblPlayerEmpty.Name = "lblPlayerEmpty";
            lblPlayerEmpty.Size = new Size(250, 100);
            lblPlayerEmpty.TabIndex = 0;
            lblPlayerEmpty.Text = "Đang chờ người chơi\r\ntham gia phòng...";
            lblPlayerEmpty.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPlayerCount
            // 
            lblPlayerCount.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblPlayerCount.ForeColor = Color.White;
            lblPlayerCount.Location = new Point(0, 0);
            lblPlayerCount.Name = "lblPlayerCount";
            lblPlayerCount.Size = new Size(100, 23);
            lblPlayerCount.TabIndex = 0;
            lblPlayerCount.Text = "0";
            lblPlayerCount.Visible = false;
            // 
            // FrmHostWaitingRoom
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 10);
            ClientSize = new Size(1440, 850);
            Controls.Add(tableRoot);
            MinimumSize = new Size(1100, 650);
            Name = "FrmHostWaitingRoom";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizLive - Phòng chờ Host";
            WindowState = FormWindowState.Maximized;
            tableRoot.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            tableHeader.ResumeLayout(false);
            tableBody.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            panelRoomCard.ResumeLayout(false);
            tableRoomCard.ResumeLayout(false);
            panelQuizHeader.ResumeLayout(false);
            tablePinSection.ResumeLayout(false);
            panelPinInfo.ResumeLayout(false);
            tablePinInfo.ResumeLayout(false);
            tableStep1.ResumeLayout(false);
            tableStep2.ResumeLayout(false);
            panelInstruction.ResumeLayout(false);
            tableFooter.ResumeLayout(false);
            panelPlayers.ResumeLayout(false);
            tablePlayers.ResumeLayout(false);
            flpPlayers.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
