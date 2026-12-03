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
            btnStartServer.Location = new Point(12, 38);
            btnStartServer.Name = "btnStartServer";
            btnStartServer.Size = new Size(155, 60);
            btnStartServer.TabIndex = 0;
            btnStartServer.Text = "Khởi động server";
            btnStartServer.UseVisualStyleBackColor = true;
            btnStartServer.Click += btnStartServer_Click;
            // 
            // txtlog
            // 
            txtlog.Location = new Point(12, 119);
            txtlog.Multiline = true;
            txtlog.Name = "txtlog";
            txtlog.ReadOnly = true;
            txtlog.ScrollBars = ScrollBars.Vertical;
            txtlog.Size = new Size(664, 197);
            txtlog.TabIndex = 1;
            // 
            // btnTestDatabase
            // 
            btnTestDatabase.Location = new Point(12, 337);
            btnTestDatabase.Name = "btnTestDatabase";
            btnTestDatabase.Size = new Size(113, 50);
            btnTestDatabase.TabIndex = 2;
            btnTestDatabase.Text = "Kiểm tra SQL";
            btnTestDatabase.UseVisualStyleBackColor = true;
            btnTestDatabase.Click += btnTestDatabase_Click;
            // 
            // Frmserver
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTestDatabase);
            Controls.Add(txtlog);
            Controls.Add(btnStartServer);
            Name = "Frmserver";
            Text = "QuizLive Server";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStartServer;
        private TextBox txtlog;
        private Button btnTestDatabase;
    }
}
