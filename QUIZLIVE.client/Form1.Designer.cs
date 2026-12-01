namespace QUIZLIVE.client
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelIP = new Label();
            labelPort = new Label();
            labelMessage = new Label();
            txtIP = new TextBox();
            txtPort = new TextBox();
            btnConnect = new Button();
            txtMessage = new TextBox();
            btnSend = new Button();
            labelhistory = new Label();
            txtlog = new TextBox();
            SuspendLayout();
            // 
            // labelIP
            // 
            labelIP.AutoSize = true;
            labelIP.Location = new Point(45, 66);
            labelIP.Name = "labelIP";
            labelIP.Size = new Size(66, 20);
            labelIP.TabIndex = 0;
            labelIP.Text = "Server IP";
            // 
            // labelPort
            // 
            labelPort.AutoSize = true;
            labelPort.Location = new Point(449, 66);
            labelPort.Name = "labelPort";
            labelPort.Size = new Size(35, 20);
            labelPort.TabIndex = 1;
            labelPort.Text = "Port";
            // 
            // labelMessage
            // 
            labelMessage.AutoSize = true;
            labelMessage.Location = new Point(45, 181);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(68, 20);
            labelMessage.TabIndex = 3;
            labelMessage.Text = "Tin Nhắn";
            // 
            // txtIP
            // 
            txtIP.Location = new Point(46, 89);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(255, 27);
            txtIP.TabIndex = 4;
            txtIP.Text = "127.0.0.1";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(449, 89);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(261, 27);
            txtPort.TabIndex = 5;
            txtPort.Text = "5000";
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(46, 140);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(664, 29);
            btnConnect.TabIndex = 6;
            btnConnect.Text = "Kết Nối";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += this.btnConnect_Click;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(46, 204);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(255, 27);
            txtMessage.TabIndex = 7;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(46, 252);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(255, 29);
            btnSend.TabIndex = 8;
            btnSend.Text = "Gửi";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // labelhistory
            // 
            labelhistory.AutoSize = true;
            labelhistory.Location = new Point(49, 301);
            labelhistory.Name = "labelhistory";
            labelhistory.Size = new Size(116, 20);
            labelhistory.TabIndex = 9;
            labelhistory.Text = "Nhật ký trao đổi";
            // 
            // txtlog
            // 
            txtlog.Location = new Point(51, 329);
            txtlog.Name = "txtlog";
            txtlog.Size = new Size(569, 27);
            txtlog.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtlog);
            Controls.Add(labelhistory);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(btnConnect);
            Controls.Add(txtPort);
            Controls.Add(txtIP);
            Controls.Add(labelMessage);
            Controls.Add(labelPort);
            Controls.Add(labelIP);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelIP;
        private Label labelPort;
        private Label labelMessage;
        private TextBox txtIP;
        private TextBox txtPort;
        private Button btnConnect;
        private TextBox txtMessage;
        private Button btnSend;
        private Label labelhistory;
        private TextBox txtlog;
    }
}
