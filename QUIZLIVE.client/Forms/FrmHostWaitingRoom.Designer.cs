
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
        private System.Windows.Forms.Panel pnlHeaderRight;
        private System.Windows.Forms.Button btnSoundToggle;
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
        private System.Windows.Forms.Label lblRoomStateBadge;
        private System.Windows.Forms.Panel pnlSideContent;
        private System.Windows.Forms.Panel pnlWaitingView;
        private System.Windows.Forms.Panel pnlQuickSettings;
        private System.Windows.Forms.Label lblSettingsCaption;
        private System.Windows.Forms.Label lblTimeSetting;
        private System.Windows.Forms.ComboBox cboTimeLimit;
        private System.Windows.Forms.CheckBox chkShuffleQuestions;
        private System.Windows.Forms.Button btnLockRoom;
        private System.Windows.Forms.Button btnMysteryBox;
        private System.Windows.Forms.Panel pnlSpacerWait1;
        private System.Windows.Forms.Panel pnlLanInfo;
        private System.Windows.Forms.Label lblLanCaption;
        private System.Windows.Forms.Label lblLanAddress;
        private System.Windows.Forms.Panel pnlSpacerWait2;
        private System.Windows.Forms.Panel pnlGuideBox;
        private System.Windows.Forms.Label lblGuideCaption;
        private System.Windows.Forms.Label lblJoinHint;
        private System.Windows.Forms.Panel pnlLiveView;
        private System.Windows.Forms.Panel pnlLiveQuestionCard;
        private System.Windows.Forms.Label lblLiveQuestionCaption;
        private System.Windows.Forms.Label lblLiveQuestionProgress;
        private System.Windows.Forms.Label lblLiveQuestionPreview;
        private System.Windows.Forms.Panel pnlSpacerLive1;
        private System.Windows.Forms.Panel pnlLiveTimerCard;
        private System.Windows.Forms.Label lblLiveTimerCaption;
        private System.Windows.Forms.Label lblLiveTimer;
        private System.Windows.Forms.Panel pnlLiveTimerTrack;
        private System.Windows.Forms.Panel pnlLiveTimerFill;
        private System.Windows.Forms.Panel pnlSpacerLive2;
        private System.Windows.Forms.Panel pnlLiveAnsweredCard;
        private System.Windows.Forms.Label lblLiveAnsweredCaption;
        private System.Windows.Forms.Label lblLiveAnswered;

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
            pnlHeaderRight = new Panel();
            btnSoundToggle = new Button();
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
            lblJoinTitle = new Label();
            lblRoomStateBadge = new Label();
            pnlSideContent = new Panel();
            pnlWaitingView = new Panel();
            pnlQuickSettings = new Panel();
            lblSettingsCaption = new Label();
            lblTimeSetting = new Label();
            cboTimeLimit = new ComboBox();
            chkShuffleQuestions = new CheckBox();
            btnLockRoom = new Button();
            btnMysteryBox = new Button();
            pnlSpacerWait1 = new Panel();
            pnlLanInfo = new Panel();
            lblLanCaption = new Label();
            lblLanAddress = new Label();
            pnlSpacerWait2 = new Panel();
            pnlGuideBox = new Panel();
            lblGuideCaption = new Label();
            lblJoinHint = new Label();
            pnlLiveView = new Panel();
            pnlLiveQuestionCard = new Panel();
            lblLiveQuestionCaption = new Label();
            lblLiveQuestionProgress = new Label();
            lblLiveQuestionPreview = new Label();
            pnlSpacerLive1 = new Panel();
            pnlLiveTimerCard = new Panel();
            lblLiveTimerCaption = new Label();
            lblLiveTimer = new Label();
            pnlLiveTimerTrack = new Panel();
            pnlLiveTimerFill = new Panel();
            pnlSpacerLive2 = new Panel();
            pnlLiveAnsweredCard = new Panel();
            lblLiveAnsweredCaption = new Label();
            lblLiveAnswered = new Label();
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
            pnlHeaderRight.SuspendLayout();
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
            pnlSideContent.SuspendLayout();
            pnlWaitingView.SuspendLayout();
            pnlQuickSettings.SuspendLayout();
            pnlLanInfo.SuspendLayout();
            pnlGuideBox.SuspendLayout();
            pnlLiveView.SuspendLayout();
            pnlLiveQuestionCard.SuspendLayout();
            pnlLiveTimerCard.SuspendLayout();
            pnlLiveTimerTrack.SuspendLayout();
            pnlLiveAnsweredCard.SuspendLayout();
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
            tableHeader.Controls.Add(pnlHeaderRight, 2, 0);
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
            // pnlHeaderRight
            // 
            pnlHeaderRight.Controls.Add(btnSoundToggle);
            pnlHeaderRight.Controls.Add(btnClose);
            pnlHeaderRight.Dock = DockStyle.Fill;
            pnlHeaderRight.Location = new Point(1041, 0);
            pnlHeaderRight.Margin = new Padding(0);
            pnlHeaderRight.Name = "pnlHeaderRight";
            pnlHeaderRight.Size = new Size(343, 49);
            pnlHeaderRight.TabIndex = 2;
            // 
            // btnSoundToggle
            // 
            btnSoundToggle.Anchor = AnchorStyles.Right;
            btnSoundToggle.BackColor = Color.FromArgb(55, 55, 55);
            btnSoundToggle.Cursor = Cursors.Hand;
            btnSoundToggle.FlatAppearance.BorderSize = 0;
            btnSoundToggle.FlatStyle = FlatStyle.Flat;
            btnSoundToggle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSoundToggle.ForeColor = Color.FromArgb(105, 240, 174);
            btnSoundToggle.Location = new Point(91, 4);
            btnSoundToggle.Name = "btnSoundToggle";
            btnSoundToggle.Size = new Size(132, 40);
            btnSoundToggle.TabIndex = 1;
            btnSoundToggle.Text = "Âm thanh: BẬT";
            btnSoundToggle.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(55, 55, 55);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(233, 4);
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
            tablePinSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            tablePinSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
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
            panelInstruction.Controls.Add(pnlSideContent);
            panelInstruction.Controls.Add(lblRoomStateBadge);
            panelInstruction.Controls.Add(lblJoinTitle);
            panelInstruction.Dock = DockStyle.Fill;
            panelInstruction.Location = new Point(725, 8);
            panelInstruction.Name = "panelInstruction";
            panelInstruction.Padding = new Padding(12);
            panelInstruction.Size = new Size(275, 479);
            panelInstruction.TabIndex = 1;
            // 
            // lblJoinTitle
            // 
            lblJoinTitle.Dock = DockStyle.Top;
            lblJoinTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblJoinTitle.ForeColor = Color.White;
            lblJoinTitle.Location = new Point(12, 12);
            lblJoinTitle.Name = "lblJoinTitle";
            lblJoinTitle.Size = new Size(251, 34);
            lblJoinTitle.TabIndex = 0;
            lblJoinTitle.Text = "ĐIỀU KHIỂN PHÒNG";
            lblJoinTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRoomStateBadge
            // 
            lblRoomStateBadge.BackColor = Color.FromArgb(28, 46, 36);
            lblRoomStateBadge.Dock = DockStyle.Top;
            lblRoomStateBadge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomStateBadge.ForeColor = Color.FromArgb(105, 240, 174);
            lblRoomStateBadge.Location = new Point(12, 46);
            lblRoomStateBadge.Name = "lblRoomStateBadge";
            lblRoomStateBadge.Size = new Size(251, 30);
            lblRoomStateBadge.TabIndex = 1;
            lblRoomStateBadge.Text = "● ĐANG CHỜ NGƯỜI CHƠI";
            lblRoomStateBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlSideContent
            // 
            pnlSideContent.Controls.Add(pnlWaitingView);
            pnlSideContent.Controls.Add(pnlLiveView);
            pnlSideContent.Dock = DockStyle.Fill;
            pnlSideContent.Location = new Point(12, 76);
            pnlSideContent.Name = "pnlSideContent";
            pnlSideContent.Padding = new Padding(0, 10, 0, 0);
            pnlSideContent.Size = new Size(251, 391);
            pnlSideContent.TabIndex = 2;
            // 
            // pnlWaitingView
            // 
            pnlWaitingView.Controls.Add(pnlGuideBox);
            pnlWaitingView.Controls.Add(pnlSpacerWait2);
            pnlWaitingView.Controls.Add(pnlLanInfo);
            pnlWaitingView.Controls.Add(pnlSpacerWait1);
            pnlWaitingView.Controls.Add(pnlQuickSettings);
            pnlWaitingView.Dock = DockStyle.Fill;
            pnlWaitingView.Location = new Point(0, 10);
            pnlWaitingView.Name = "pnlWaitingView";
            pnlWaitingView.Size = new Size(251, 381);
            pnlWaitingView.TabIndex = 0;
            // 
            // pnlQuickSettings
            // 
            pnlQuickSettings.BackColor = Color.FromArgb(26, 26, 26);
            pnlQuickSettings.Controls.Add(lblSettingsCaption);
            pnlQuickSettings.Controls.Add(lblTimeSetting);
            pnlQuickSettings.Controls.Add(cboTimeLimit);
            pnlQuickSettings.Controls.Add(chkShuffleQuestions);
            pnlQuickSettings.Controls.Add(btnLockRoom);
            pnlQuickSettings.Controls.Add(btnMysteryBox);
            pnlQuickSettings.Dock = DockStyle.Top;
            pnlQuickSettings.Location = new Point(0, 0);
            pnlQuickSettings.Name = "pnlQuickSettings";
            pnlQuickSettings.Padding = new Padding(12);
            pnlQuickSettings.Size = new Size(251, 224);
            pnlQuickSettings.TabIndex = 0;
            // 
            // lblSettingsCaption
            // 
            lblSettingsCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSettingsCaption.ForeColor = Color.Silver;
            lblSettingsCaption.Location = new Point(12, 10);
            lblSettingsCaption.Name = "lblSettingsCaption";
            lblSettingsCaption.Size = new Size(227, 18);
            lblSettingsCaption.TabIndex = 0;
            lblSettingsCaption.Text = "CÀI ĐẶT NHANH";
            // 
            // lblTimeSetting
            // 
            lblTimeSetting.Font = new Font("Segoe UI", 9.5F);
            lblTimeSetting.ForeColor = Color.White;
            lblTimeSetting.Location = new Point(12, 34);
            lblTimeSetting.Name = "lblTimeSetting";
            lblTimeSetting.Size = new Size(227, 20);
            lblTimeSetting.TabIndex = 1;
            lblTimeSetting.Text = "Thời gian mỗi câu";
            // 
            // cboTimeLimit
            // 
            cboTimeLimit.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTimeLimit.BackColor = Color.FromArgb(46, 46, 46);
            cboTimeLimit.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTimeLimit.FlatStyle = FlatStyle.Flat;
            cboTimeLimit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cboTimeLimit.ForeColor = Color.White;
            cboTimeLimit.FormattingEnabled = true;
            cboTimeLimit.Items.AddRange(new object[] { "10 giây", "15 giây", "20 giây", "30 giây" });
            cboTimeLimit.Location = new Point(12, 58);
            cboTimeLimit.Name = "cboTimeLimit";
            cboTimeLimit.Size = new Size(227, 31);
            cboTimeLimit.TabIndex = 2;
            // 
            // chkShuffleQuestions
            // 
            chkShuffleQuestions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            chkShuffleQuestions.Cursor = Cursors.Hand;
            chkShuffleQuestions.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkShuffleQuestions.ForeColor = Color.White;
            chkShuffleQuestions.Location = new Point(12, 102);
            chkShuffleQuestions.Name = "chkShuffleQuestions";
            chkShuffleQuestions.Size = new Size(227, 28);
            chkShuffleQuestions.TabIndex = 3;
            chkShuffleQuestions.Text = "Xáo trộn thứ tự câu hỏi";
            chkShuffleQuestions.UseVisualStyleBackColor = true;
            // 
            // btnLockRoom
            // 
            btnLockRoom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnLockRoom.BackColor = Color.FromArgb(46, 46, 46);
            btnLockRoom.Cursor = Cursors.Hand;
            btnLockRoom.FlatAppearance.BorderColor = Color.FromArgb(255, 213, 79);
            btnLockRoom.FlatAppearance.BorderSize = 1;
            btnLockRoom.FlatStyle = FlatStyle.Flat;
            btnLockRoom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLockRoom.ForeColor = Color.FromArgb(255, 213, 79);
            btnLockRoom.Location = new Point(12, 138);
            btnLockRoom.Name = "btnLockRoom";
            btnLockRoom.Size = new Size(227, 34);
            btnLockRoom.TabIndex = 4;
            btnLockRoom.Text = "Khóa phòng";
            btnLockRoom.UseVisualStyleBackColor = false;
            // 
            // btnMysteryBox
            // 
            btnMysteryBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnMysteryBox.BackColor = Color.FromArgb(46, 46, 46);
            btnMysteryBox.Cursor = Cursors.Hand;
            btnMysteryBox.FlatAppearance.BorderColor = Color.FromArgb(179, 157, 219);
            btnMysteryBox.FlatAppearance.BorderSize = 1;
            btnMysteryBox.FlatStyle = FlatStyle.Flat;
            btnMysteryBox.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMysteryBox.ForeColor = Color.FromArgb(216, 200, 245);
            btnMysteryBox.Location = new Point(12, 180);
            btnMysteryBox.Name = "btnMysteryBox";
            btnMysteryBox.Size = new Size(227, 34);
            btnMysteryBox.TabIndex = 5;
            btnMysteryBox.Text = "Hộp quà bí ẩn: TẮT";
            btnMysteryBox.UseVisualStyleBackColor = false;
            // 
            // pnlSpacerWait1
            // 
            pnlSpacerWait1.Dock = DockStyle.Top;
            pnlSpacerWait1.Location = new Point(0, 224);
            pnlSpacerWait1.Name = "pnlSpacerWait1";
            pnlSpacerWait1.Size = new Size(251, 8);
            pnlSpacerWait1.TabIndex = 1;
            // 
            // pnlLanInfo
            // 
            pnlLanInfo.BackColor = Color.FromArgb(26, 26, 26);
            pnlLanInfo.Controls.Add(lblLanAddress);
            pnlLanInfo.Controls.Add(lblLanCaption);
            pnlLanInfo.Dock = DockStyle.Top;
            pnlLanInfo.Location = new Point(0, 154);
            pnlLanInfo.Name = "pnlLanInfo";
            pnlLanInfo.Padding = new Padding(12, 8, 12, 8);
            pnlLanInfo.Size = new Size(251, 68);
            pnlLanInfo.TabIndex = 2;
            // 
            // lblLanCaption
            // 
            lblLanCaption.Dock = DockStyle.Top;
            lblLanCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLanCaption.ForeColor = Color.Silver;
            lblLanCaption.Location = new Point(12, 10);
            lblLanCaption.Name = "lblLanCaption";
            lblLanCaption.Size = new Size(227, 20);
            lblLanCaption.TabIndex = 0;
            lblLanCaption.Text = "ĐỊA CHỈ MẠNG LAN";
            lblLanCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLanAddress
            // 
            lblLanAddress.Dock = DockStyle.Fill;
            lblLanAddress.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLanAddress.ForeColor = Color.FromArgb(130, 177, 255);
            lblLanAddress.Location = new Point(12, 30);
            lblLanAddress.Name = "lblLanAddress";
            lblLanAddress.Size = new Size(227, 34);
            lblLanAddress.TabIndex = 1;
            lblLanAddress.Text = "127.0.0.1 : 5000";
            lblLanAddress.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSpacerWait2
            // 
            pnlSpacerWait2.Dock = DockStyle.Top;
            pnlSpacerWait2.Location = new Point(0, 228);
            pnlSpacerWait2.Name = "pnlSpacerWait2";
            pnlSpacerWait2.Size = new Size(251, 8);
            pnlSpacerWait2.TabIndex = 3;
            // 
            // pnlGuideBox
            // 
            pnlGuideBox.BackColor = Color.FromArgb(26, 26, 26);
            pnlGuideBox.Controls.Add(lblJoinHint);
            pnlGuideBox.Controls.Add(lblGuideCaption);
            pnlGuideBox.Dock = DockStyle.Fill;
            pnlGuideBox.Location = new Point(0, 238);
            pnlGuideBox.Name = "pnlGuideBox";
            pnlGuideBox.Padding = new Padding(12);
            pnlGuideBox.Size = new Size(251, 143);
            pnlGuideBox.TabIndex = 4;
            // 
            // lblGuideCaption
            // 
            lblGuideCaption.Dock = DockStyle.Top;
            lblGuideCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblGuideCaption.ForeColor = Color.Silver;
            lblGuideCaption.Location = new Point(12, 12);
            lblGuideCaption.Name = "lblGuideCaption";
            lblGuideCaption.Size = new Size(227, 22);
            lblGuideCaption.TabIndex = 0;
            lblGuideCaption.Text = "HƯỚNG DẪN THAM GIA";
            lblGuideCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblJoinHint
            // 
            lblJoinHint.Dock = DockStyle.Fill;
            lblJoinHint.Font = new Font("Segoe UI", 9.5F);
            lblJoinHint.ForeColor = Color.Gainsboro;
            lblJoinHint.Location = new Point(12, 34);
            lblJoinHint.Name = "lblJoinHint";
            lblJoinHint.Size = new Size(227, 97);
            lblJoinHint.TabIndex = 1;
            lblJoinHint.Text = "1. Mở QuizLive Player\r\n2. Nhập mã PIN bên trái\r\n3. Chờ Host bấm BẮT ĐẦU";
            lblJoinHint.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlLiveView
            // 
            pnlLiveView.Controls.Add(pnlLiveAnsweredCard);
            pnlLiveView.Controls.Add(pnlSpacerLive2);
            pnlLiveView.Controls.Add(pnlLiveTimerCard);
            pnlLiveView.Controls.Add(pnlSpacerLive1);
            pnlLiveView.Controls.Add(pnlLiveQuestionCard);
            pnlLiveView.Dock = DockStyle.Fill;
            pnlLiveView.Location = new Point(0, 10);
            pnlLiveView.Name = "pnlLiveView";
            pnlLiveView.Size = new Size(251, 381);
            pnlLiveView.TabIndex = 1;
            pnlLiveView.Visible = false;
            // 
            // pnlLiveQuestionCard
            // 
            pnlLiveQuestionCard.BackColor = Color.FromArgb(26, 26, 26);
            pnlLiveQuestionCard.Controls.Add(lblLiveQuestionPreview);
            pnlLiveQuestionCard.Controls.Add(lblLiveQuestionProgress);
            pnlLiveQuestionCard.Controls.Add(lblLiveQuestionCaption);
            pnlLiveQuestionCard.Dock = DockStyle.Top;
            pnlLiveQuestionCard.Location = new Point(0, 0);
            pnlLiveQuestionCard.Name = "pnlLiveQuestionCard";
            pnlLiveQuestionCard.Padding = new Padding(12);
            pnlLiveQuestionCard.Size = new Size(251, 146);
            pnlLiveQuestionCard.TabIndex = 0;
            // 
            // lblLiveQuestionCaption
            // 
            lblLiveQuestionCaption.Dock = DockStyle.Top;
            lblLiveQuestionCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLiveQuestionCaption.ForeColor = Color.Silver;
            lblLiveQuestionCaption.Location = new Point(12, 12);
            lblLiveQuestionCaption.Name = "lblLiveQuestionCaption";
            lblLiveQuestionCaption.Size = new Size(227, 20);
            lblLiveQuestionCaption.TabIndex = 0;
            lblLiveQuestionCaption.Text = "CÂU HỎI HIỆN TẠI";
            lblLiveQuestionCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLiveQuestionProgress
            // 
            lblLiveQuestionProgress.Dock = DockStyle.Top;
            lblLiveQuestionProgress.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblLiveQuestionProgress.ForeColor = Color.White;
            lblLiveQuestionProgress.Location = new Point(12, 32);
            lblLiveQuestionProgress.Name = "lblLiveQuestionProgress";
            lblLiveQuestionProgress.Size = new Size(227, 42);
            lblLiveQuestionProgress.TabIndex = 1;
            lblLiveQuestionProgress.Text = "Câu 1 / --";
            lblLiveQuestionProgress.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLiveQuestionPreview
            // 
            lblLiveQuestionPreview.AutoEllipsis = true;
            lblLiveQuestionPreview.Dock = DockStyle.Fill;
            lblLiveQuestionPreview.Font = new Font("Segoe UI", 9.5F);
            lblLiveQuestionPreview.ForeColor = Color.Gainsboro;
            lblLiveQuestionPreview.Location = new Point(12, 74);
            lblLiveQuestionPreview.Name = "lblLiveQuestionPreview";
            lblLiveQuestionPreview.Size = new Size(227, 60);
            lblLiveQuestionPreview.TabIndex = 2;
            lblLiveQuestionPreview.Text = "Đang phát câu hỏi...";
            lblLiveQuestionPreview.TextAlign = ContentAlignment.TopLeft;
            // 
            // pnlSpacerLive1
            // 
            pnlSpacerLive1.Dock = DockStyle.Top;
            pnlSpacerLive1.Location = new Point(0, 146);
            pnlSpacerLive1.Name = "pnlSpacerLive1";
            pnlSpacerLive1.Size = new Size(251, 10);
            pnlSpacerLive1.TabIndex = 1;
            // 
            // pnlLiveTimerCard
            // 
            pnlLiveTimerCard.BackColor = Color.FromArgb(26, 26, 26);
            pnlLiveTimerCard.Controls.Add(lblLiveTimer);
            pnlLiveTimerCard.Controls.Add(pnlLiveTimerTrack);
            pnlLiveTimerCard.Controls.Add(lblLiveTimerCaption);
            pnlLiveTimerCard.Dock = DockStyle.Top;
            pnlLiveTimerCard.Location = new Point(0, 156);
            pnlLiveTimerCard.Name = "pnlLiveTimerCard";
            pnlLiveTimerCard.Padding = new Padding(12);
            pnlLiveTimerCard.Size = new Size(251, 122);
            pnlLiveTimerCard.TabIndex = 2;
            // 
            // lblLiveTimerCaption
            // 
            lblLiveTimerCaption.Dock = DockStyle.Top;
            lblLiveTimerCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLiveTimerCaption.ForeColor = Color.Silver;
            lblLiveTimerCaption.Location = new Point(12, 12);
            lblLiveTimerCaption.Name = "lblLiveTimerCaption";
            lblLiveTimerCaption.Size = new Size(227, 20);
            lblLiveTimerCaption.TabIndex = 0;
            lblLiveTimerCaption.Text = "THỜI GIAN CÒN LẠI";
            lblLiveTimerCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLiveTimer
            // 
            lblLiveTimer.Dock = DockStyle.Fill;
            lblLiveTimer.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblLiveTimer.ForeColor = Color.FromArgb(255, 213, 79);
            lblLiveTimer.Location = new Point(12, 32);
            lblLiveTimer.Name = "lblLiveTimer";
            lblLiveTimer.Size = new Size(227, 70);
            lblLiveTimer.TabIndex = 1;
            lblLiveTimer.Text = "--s";
            lblLiveTimer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLiveTimerTrack
            // 
            pnlLiveTimerTrack.BackColor = Color.FromArgb(52, 52, 52);
            pnlLiveTimerTrack.Controls.Add(pnlLiveTimerFill);
            pnlLiveTimerTrack.Dock = DockStyle.Bottom;
            pnlLiveTimerTrack.Location = new Point(12, 102);
            pnlLiveTimerTrack.Name = "pnlLiveTimerTrack";
            pnlLiveTimerTrack.Size = new Size(227, 8);
            pnlLiveTimerTrack.TabIndex = 2;
            // 
            // pnlLiveTimerFill
            // 
            pnlLiveTimerFill.BackColor = Color.FromArgb(218, 20, 145);
            pnlLiveTimerFill.Dock = DockStyle.Left;
            pnlLiveTimerFill.Location = new Point(0, 0);
            pnlLiveTimerFill.Name = "pnlLiveTimerFill";
            pnlLiveTimerFill.Size = new Size(227, 8);
            pnlLiveTimerFill.TabIndex = 0;
            // 
            // pnlSpacerLive2
            // 
            pnlSpacerLive2.Dock = DockStyle.Top;
            pnlSpacerLive2.Location = new Point(0, 278);
            pnlSpacerLive2.Name = "pnlSpacerLive2";
            pnlSpacerLive2.Size = new Size(251, 10);
            pnlSpacerLive2.TabIndex = 3;
            // 
            // pnlLiveAnsweredCard
            // 
            pnlLiveAnsweredCard.BackColor = Color.FromArgb(26, 26, 26);
            pnlLiveAnsweredCard.Controls.Add(lblLiveAnswered);
            pnlLiveAnsweredCard.Controls.Add(lblLiveAnsweredCaption);
            pnlLiveAnsweredCard.Dock = DockStyle.Fill;
            pnlLiveAnsweredCard.Location = new Point(0, 288);
            pnlLiveAnsweredCard.Name = "pnlLiveAnsweredCard";
            pnlLiveAnsweredCard.Padding = new Padding(12);
            pnlLiveAnsweredCard.Size = new Size(251, 93);
            pnlLiveAnsweredCard.TabIndex = 4;
            // 
            // lblLiveAnsweredCaption
            // 
            lblLiveAnsweredCaption.Dock = DockStyle.Top;
            lblLiveAnsweredCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLiveAnsweredCaption.ForeColor = Color.Silver;
            lblLiveAnsweredCaption.Location = new Point(12, 12);
            lblLiveAnsweredCaption.Name = "lblLiveAnsweredCaption";
            lblLiveAnsweredCaption.Size = new Size(227, 20);
            lblLiveAnsweredCaption.TabIndex = 0;
            lblLiveAnsweredCaption.Text = "NGƯỜI ĐÃ TRẢ LỜI";
            lblLiveAnsweredCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLiveAnswered
            // 
            lblLiveAnswered.Dock = DockStyle.Fill;
            lblLiveAnswered.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLiveAnswered.ForeColor = Color.FromArgb(105, 240, 174);
            lblLiveAnswered.Location = new Point(12, 32);
            lblLiveAnswered.Name = "lblLiveAnswered";
            lblLiveAnswered.Size = new Size(227, 49);
            lblLiveAnswered.TabIndex = 1;
            lblLiveAnswered.Text = "0 / 0 người";
            lblLiveAnswered.TextAlign = ContentAlignment.MiddleCenter;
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
            pnlHeaderRight.ResumeLayout(false);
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
            pnlSideContent.ResumeLayout(false);
            pnlWaitingView.ResumeLayout(false);
            pnlQuickSettings.ResumeLayout(false);
            pnlLanInfo.ResumeLayout(false);
            pnlGuideBox.ResumeLayout(false);
            pnlLiveView.ResumeLayout(false);
            pnlLiveQuestionCard.ResumeLayout(false);
            pnlLiveTimerCard.ResumeLayout(false);
            pnlLiveTimerTrack.ResumeLayout(false);
            pnlLiveAnsweredCard.ResumeLayout(false);
            tableFooter.ResumeLayout(false);
            panelPlayers.ResumeLayout(false);
            tablePlayers.ResumeLayout(false);
            flpPlayers.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
