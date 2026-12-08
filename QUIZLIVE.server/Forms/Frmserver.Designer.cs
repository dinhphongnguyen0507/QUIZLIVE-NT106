namespace QUIZLIVE.server
{
    partial class Frmserver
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
            btnStartServer = new Button();
            txtlog = new TextBox();
            btnTestDatabase = new Button();
            SuspendLayout();
            // 
            // btnStartServer
            // 
            btnStartServer.Location = new Point(15, 48);
            btnStartServer.Margin = new Padding(4, 4, 4, 4);
            btnStartServer.Name = "btnStartServer";
            btnStartServer.Size = new Size(194, 75);
            btnStartServer.TabIndex = 0;
            btnStartServer.Text = "Khởi động server";
            btnStartServer.UseVisualStyleBackColor = true;
            btnStartServer.Click += btnStartServer_Click;
            // 
            // txtlog
            // 
            txtlog.Location = new Point(15, 149);
            txtlog.Margin = new Padding(4, 4, 4, 4);
            txtlog.Multiline = true;
            txtlog.Name = "txtlog";
            txtlog.ReadOnly = true;
            txtlog.ScrollBars = ScrollBars.Vertical;
            txtlog.Size = new Size(829, 245);
            txtlog.TabIndex = 1;
            // 
            // btnTestDatabase
            // 
            btnTestDatabase.Location = new Point(15, 421);
            btnTestDatabase.Margin = new Padding(4, 4, 4, 4);
            btnTestDatabase.Name = "btnTestDatabase";
            btnTestDatabase.Size = new Size(141, 62);
            btnTestDatabase.TabIndex = 2;
            btnTestDatabase.Text = "Kiểm tra SQL";
            btnTestDatabase.UseVisualStyleBackColor = true;
            btnTestDatabase.Click += btnTestDatabase_Click;
            // 
            // Frmserver
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 562);
            Controls.Add(btnTestDatabase);
            Controls.Add(txtlog);
            Controls.Add(btnStartServer);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Frmserver";
            Text = "QuizLive Server";
            Load += Frmserver_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStartServer;
        private TextBox txtlog;
        private Button btnTestDatabase;
    }
}
