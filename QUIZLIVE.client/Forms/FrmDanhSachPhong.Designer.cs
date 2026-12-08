namespace QUIZLIVE.client.Forms
{
    partial class FrmDanhSachPhong
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvDanhSachPhong = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhong).BeginInit();
            SuspendLayout();
            // 
            // dgvDanhSachPhong
            // 
            dgvDanhSachPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSachPhong.Dock = DockStyle.Fill;
            dgvDanhSachPhong.Location = new Point(0, 0);
            dgvDanhSachPhong.Name = "dgvDanhSachPhong";
            dgvDanhSachPhong.RowHeadersWidth = 62;
            dgvDanhSachPhong.Size = new Size(800, 450);
            dgvDanhSachPhong.TabIndex = 0;
            dgvDanhSachPhong.CellContentClick += this.dgvDanhSachPhong_CellContentClick;
            // 
            // FrmDanhSachPhong
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvDanhSachPhong);
            Name = "FrmDanhSachPhong";
            Text = "FrmDanhSachPhong";
            Load += FrmDanhSachPhong_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDanhSachPhong;
    }
}