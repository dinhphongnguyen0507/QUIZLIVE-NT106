namespace QUIZLIVE.client.Forms
{
    partial class FrmTaoCauHoi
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
            label1 = new Label();
            txtCauHoi = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtDapAnA = new TextBox();
            txtDapAnB = new TextBox();
            txtDapAnC = new TextBox();
            txtDapAnD = new TextBox();
            C = new Label();
            label4 = new Label();
            BtnAdd = new Button();
            BtnHoanThanh = new Button();
            lblDapAn = new Label();
            txtDapAn = new TextBox();
            bangQuestionListView = new DataGridView();
            BtnSua = new Button();
            BtnXoa = new Button();
            ((System.ComponentModel.ISupportInitialize)bangQuestionListView).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(108, 43);
            label1.Name = "label1";
            label1.Size = new Size(76, 25);
            label1.TabIndex = 0;
            label1.Text = "Câu hỏi:";
            label1.Click += label1_Click;
            // 
            // txtCauHoi
            // 
            txtCauHoi.Location = new Point(190, 40);
            txtCauHoi.Name = "txtCauHoi";
            txtCauHoi.Size = new Size(468, 31);
            txtCauHoi.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(110, 111);
            label2.Name = "label2";
            label2.Size = new Size(24, 25);
            label2.TabIndex = 2;
            label2.Text = "A";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(475, 108);
            label3.Name = "label3";
            label3.Size = new Size(22, 25);
            label3.TabIndex = 3;
            label3.Text = "B";
            // 
            // txtDapAnA
            // 
            txtDapAnA.Location = new Point(140, 105);
            txtDapAnA.Name = "txtDapAnA";
            txtDapAnA.Size = new Size(155, 31);
            txtDapAnA.TabIndex = 4;
            // 
            // txtDapAnB
            // 
            txtDapAnB.Location = new Point(503, 102);
            txtDapAnB.Name = "txtDapAnB";
            txtDapAnB.Size = new Size(155, 31);
            txtDapAnB.TabIndex = 5;
            // 
            // txtDapAnC
            // 
            txtDapAnC.Location = new Point(503, 169);
            txtDapAnC.Name = "txtDapAnC";
            txtDapAnC.Size = new Size(155, 31);
            txtDapAnC.TabIndex = 6;
            // 
            // txtDapAnD
            // 
            txtDapAnD.Location = new Point(140, 166);
            txtDapAnD.Name = "txtDapAnD";
            txtDapAnD.Size = new Size(155, 31);
            txtDapAnD.TabIndex = 7;
            // 
            // C
            // 
            C.AutoSize = true;
            C.Location = new Point(110, 172);
            C.Name = "C";
            C.Size = new Size(23, 25);
            C.TabIndex = 8;
            C.Text = "C";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(472, 175);
            label4.Name = "label4";
            label4.Size = new Size(25, 25);
            label4.TabIndex = 9;
            label4.Text = "D";
            // 
            // BtnAdd
            // 
            BtnAdd.BackColor = SystemColors.HotTrack;
            BtnAdd.Location = new Point(337, 292);
            BtnAdd.Name = "BtnAdd";
            BtnAdd.Size = new Size(133, 44);
            BtnAdd.TabIndex = 10;
            BtnAdd.Text = "Thêm";
            BtnAdd.UseVisualStyleBackColor = false;
            BtnAdd.Click += BtnAdd_Click;
            // 
            // BtnHoanThanh
            // 
            BtnHoanThanh.BackColor = SystemColors.HotTrack;
            BtnHoanThanh.Location = new Point(298, 663);
            BtnHoanThanh.Name = "BtnHoanThanh";
            BtnHoanThanh.Size = new Size(199, 44);
            BtnHoanThanh.TabIndex = 11;
            BtnHoanThanh.Text = "Hoàn Thành";
            BtnHoanThanh.UseVisualStyleBackColor = false;
            BtnHoanThanh.Click += BtnHoanThanh_Click;
            // 
            // lblDapAn
            // 
            lblDapAn.AutoSize = true;
            lblDapAn.Location = new Point(274, 239);
            lblDapAn.Name = "lblDapAn";
            lblDapAn.Size = new Size(69, 25);
            lblDapAn.TabIndex = 13;
            lblDapAn.Text = "Đáp án";
            // 
            // txtDapAn
            // 
            txtDapAn.Location = new Point(349, 233);
            txtDapAn.Name = "txtDapAn";
            txtDapAn.Size = new Size(150, 31);
            txtDapAn.TabIndex = 14;
            // 
            // bangQuestionListView
            // 
            bangQuestionListView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            bangQuestionListView.Location = new Point(0, 342);
            bangQuestionListView.Name = "bangQuestionListView";
            bangQuestionListView.RowHeadersWidth = 62;
            bangQuestionListView.Size = new Size(800, 315);
            bangQuestionListView.TabIndex = 12;
            bangQuestionListView.CellClick += bangQuestionListView_CellClick;
            bangQuestionListView.CellContentClick += bangQuestionListView_CellContentClick;
            // 
            // BtnSua
            // 
            BtnSua.BackColor = SystemColors.HotTrack;
            BtnSua.Location = new Point(525, 292);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(133, 44);
            BtnSua.TabIndex = 15;
            BtnSua.Text = "Sửa";
            BtnSua.UseVisualStyleBackColor = false;
            BtnSua.Click += BtnSua_Click;
            // 
            // BtnXoa
            // 
            BtnXoa.BackColor = SystemColors.HotTrack;
            BtnXoa.Location = new Point(139, 292);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(133, 44);
            BtnXoa.TabIndex = 16;
            BtnXoa.Text = "Xóa";
            BtnXoa.UseVisualStyleBackColor = false;
            BtnXoa.Click += BtnXoa_Click;
            // 
            // FrmTaoCauHoi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 711);
            Controls.Add(BtnXoa);
            Controls.Add(BtnSua);
            Controls.Add(txtDapAn);
            Controls.Add(lblDapAn);
            Controls.Add(bangQuestionListView);
            Controls.Add(BtnHoanThanh);
            Controls.Add(BtnAdd);
            Controls.Add(label4);
            Controls.Add(C);
            Controls.Add(txtDapAnD);
            Controls.Add(txtDapAnC);
            Controls.Add(txtDapAnB);
            Controls.Add(txtDapAnA);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtCauHoi);
            Controls.Add(label1);
            Name = "FrmTaoCauHoi";
            Text = "FrmTaoCauHoi";
            Load += FrmTaoCauHoi_Load;
            ((System.ComponentModel.ISupportInitialize)bangQuestionListView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCauHoi;
        private Label label2;
        private Label label3;
        private TextBox txtDapAnA;
        private TextBox txtDapAnB;
        private TextBox txtDapAnC;
        private TextBox txtDapAnD;
        private Label C;
        private Label label4;
        private Button BtnAdd;
        private Button BtnHoanThanh;
        private Label lblDapAn;
        private TextBox txtDapAn;
        private DataGridView bangQuestionListView;
        private Button BtnSua;
        private Button BtnXoa;
    }
}