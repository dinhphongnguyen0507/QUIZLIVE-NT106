#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    partial class FrmTaoCauHoi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            layoutRoot = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblHeaderSub = new Label();
            lblHeaderTitle = new Label();
            pnlEditorCard = new Panel();
            layoutEditor = new TableLayoutPanel();
            label1 = new Label();
            txtCauHoi = new TextBox();
            layoutOptionA = new TableLayoutPanel();
            label2 = new Label();
            txtDapAnA = new TextBox();
            layoutOptionB = new TableLayoutPanel();
            label3 = new Label();
            txtDapAnB = new TextBox();
            layoutOptionC = new TableLayoutPanel();
            C = new Label();
            txtDapAnC = new TextBox();
            layoutOptionD = new TableLayoutPanel();
            label4 = new Label();
            txtDapAnD = new TextBox();
            layoutActionRow = new TableLayoutPanel();
            lblDapAn = new Label();
            txtDapAn = new TextBox();
            BtnAdd = new Button();
            BtnSua = new Button();
            BtnXoa = new Button();
            bangQuestionListView = new DataGridView();
            pnlFooter = new Panel();
            BtnImportCSV = new Button();
            BtnHoanThanh = new Button();
            layoutRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlEditorCard.SuspendLayout();
            layoutEditor.SuspendLayout();
            layoutOptionA.SuspendLayout();
            layoutOptionB.SuspendLayout();
            layoutOptionC.SuspendLayout();
            layoutOptionD.SuspendLayout();
            layoutActionRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bangQuestionListView).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // layoutRoot
            // 
            layoutRoot.BackColor = Color.FromArgb(244, 242, 248);
            layoutRoot.ColumnCount = 1;
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoot.Controls.Add(pnlHeader, 0, 0);
            layoutRoot.Controls.Add(pnlEditorCard, 0, 1);
            layoutRoot.Controls.Add(bangQuestionListView, 0, 2);
            layoutRoot.Controls.Add(pnlFooter, 0, 3);
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Location = new Point(0, 0);
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Padding = new Padding(16);
            layoutRoot.RowCount = 4;
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 250F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            layoutRoot.Size = new Size(980, 700);
            layoutRoot.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(70, 23, 143);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(16, 16);
            pnlHeader.Margin = new Padding(0, 0, 0, 10);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(18, 8, 18, 8);
            pnlHeader.Size = new Size(948, 52);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeaderSub
            // 
            lblHeaderSub.AutoEllipsis = true;
            lblHeaderSub.Dock = DockStyle.Fill;
            lblHeaderSub.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHeaderSub.ForeColor = Color.FromArgb(222, 207, 255);
            lblHeaderSub.Location = new Point(560, 8);
            lblHeaderSub.Name = "lblHeaderSub";
            lblHeaderSub.Size = new Size(370, 36);
            lblHeaderSub.TabIndex = 0;
            lblHeaderSub.Text = "Thêm, chỉnh sửa hoặc xóa câu hỏi trước khi lưu bộ đề";
            lblHeaderSub.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Dock = DockStyle.Left;
            lblHeaderTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(18, 8);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(542, 36);
            lblHeaderTitle.TabIndex = 1;
            lblHeaderTitle.Text = "QUẢN LÝ CÂU HỎI";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlEditorCard
            // 
            pnlEditorCard.BackColor = Color.White;
            pnlEditorCard.Controls.Add(layoutEditor);
            pnlEditorCard.Dock = DockStyle.Fill;
            pnlEditorCard.Location = new Point(16, 78);
            pnlEditorCard.Margin = new Padding(0, 0, 0, 10);
            pnlEditorCard.Name = "pnlEditorCard";
            pnlEditorCard.Padding = new Padding(18, 14, 18, 12);
            pnlEditorCard.Size = new Size(948, 240);
            pnlEditorCard.TabIndex = 1;
            // 
            // layoutEditor
            // 
            layoutEditor.ColumnCount = 2;
            layoutEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutEditor.Controls.Add(label1, 0, 0);
            layoutEditor.Controls.Add(txtCauHoi, 0, 1);
            layoutEditor.Controls.Add(layoutOptionA, 0, 2);
            layoutEditor.Controls.Add(layoutOptionB, 1, 2);
            layoutEditor.Controls.Add(layoutOptionC, 0, 3);
            layoutEditor.Controls.Add(layoutOptionD, 1, 3);
            layoutEditor.Controls.Add(layoutActionRow, 0, 4);
            layoutEditor.Dock = DockStyle.Fill;
            layoutEditor.Location = new Point(18, 14);
            layoutEditor.Name = "layoutEditor";
            layoutEditor.RowCount = 5;
            layoutEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            layoutEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layoutEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutEditor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutEditor.Size = new Size(912, 214);
            layoutEditor.TabIndex = 0;
            // 
            // label1
            // 
            layoutEditor.SetColumnSpan(label1, 2);
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(55, 48, 72);
            label1.Location = new Point(0, 0);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(912, 24);
            label1.TabIndex = 0;
            label1.Text = "Câu hỏi:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Click += label1_Click;
            // 
            // txtCauHoi
            // 
            txtCauHoi.BackColor = Color.FromArgb(245, 246, 250);
            txtCauHoi.BorderStyle = BorderStyle.FixedSingle;
            layoutEditor.SetColumnSpan(txtCauHoi, 2);
            txtCauHoi.Dock = DockStyle.Fill;
            txtCauHoi.Font = new Font("Segoe UI", 11F);
            txtCauHoi.ForeColor = Color.FromArgb(35, 27, 49);
            txtCauHoi.Location = new Point(0, 26);
            txtCauHoi.Margin = new Padding(0, 2, 0, 6);
            txtCauHoi.Name = "txtCauHoi";
            txtCauHoi.Size = new Size(912, 27);
            txtCauHoi.TabIndex = 1;
            // 
            // layoutOptionA
            // 
            layoutOptionA.ColumnCount = 2;
            layoutOptionA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F));
            layoutOptionA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutOptionA.Controls.Add(label2, 0, 0);
            layoutOptionA.Controls.Add(txtDapAnA, 1, 0);
            layoutOptionA.Dock = DockStyle.Fill;
            layoutOptionA.Location = new Point(0, 64);
            layoutOptionA.Margin = new Padding(0, 2, 10, 6);
            layoutOptionA.Name = "layoutOptionA";
            layoutOptionA.RowCount = 1;
            layoutOptionA.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutOptionA.Size = new Size(446, 36);
            layoutOptionA.TabIndex = 2;
            // 
            // label2
            // 
            label2.BackColor = Color.FromArgb(226, 27, 60);
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(0, 0);
            label2.Margin = new Padding(0, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(30, 36);
            label2.TabIndex = 0;
            label2.Text = "A";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Click += label2_Click;
            // 
            // txtDapAnA
            // 
            txtDapAnA.BackColor = Color.FromArgb(245, 246, 250);
            txtDapAnA.BorderStyle = BorderStyle.FixedSingle;
            txtDapAnA.Dock = DockStyle.Fill;
            txtDapAnA.Font = new Font("Segoe UI", 10.5F);
            txtDapAnA.Location = new Point(36, 2);
            txtDapAnA.Margin = new Padding(0, 2, 0, 0);
            txtDapAnA.Name = "txtDapAnA";
            txtDapAnA.Size = new Size(410, 26);
            txtDapAnA.TabIndex = 4;
            // 
            // layoutOptionB
            // 
            layoutOptionB.ColumnCount = 2;
            layoutOptionB.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F));
            layoutOptionB.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutOptionB.Controls.Add(label3, 0, 0);
            layoutOptionB.Controls.Add(txtDapAnB, 1, 0);
            layoutOptionB.Dock = DockStyle.Fill;
            layoutOptionB.Location = new Point(466, 64);
            layoutOptionB.Margin = new Padding(10, 2, 0, 6);
            layoutOptionB.Name = "layoutOptionB";
            layoutOptionB.RowCount = 1;
            layoutOptionB.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutOptionB.Size = new Size(446, 36);
            layoutOptionB.TabIndex = 3;
            // 
            // label3
            // 
            label3.BackColor = Color.FromArgb(19, 104, 206);
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(0, 0);
            label3.Margin = new Padding(0, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(30, 36);
            label3.TabIndex = 0;
            label3.Text = "B";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtDapAnB
            // 
            txtDapAnB.BackColor = Color.FromArgb(245, 246, 250);
            txtDapAnB.BorderStyle = BorderStyle.FixedSingle;
            txtDapAnB.Dock = DockStyle.Fill;
            txtDapAnB.Font = new Font("Segoe UI", 10.5F);
            txtDapAnB.Location = new Point(36, 2);
            txtDapAnB.Margin = new Padding(0, 2, 0, 0);
            txtDapAnB.Name = "txtDapAnB";
            txtDapAnB.Size = new Size(410, 26);
            txtDapAnB.TabIndex = 5;
            // 
            // layoutOptionC
            // 
            layoutOptionC.ColumnCount = 2;
            layoutOptionC.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F));
            layoutOptionC.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutOptionC.Controls.Add(C, 0, 0);
            layoutOptionC.Controls.Add(txtDapAnC, 1, 0);
            layoutOptionC.Dock = DockStyle.Fill;
            layoutOptionC.Location = new Point(0, 108);
            layoutOptionC.Margin = new Padding(0, 2, 10, 6);
            layoutOptionC.Name = "layoutOptionC";
            layoutOptionC.RowCount = 1;
            layoutOptionC.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutOptionC.Size = new Size(446, 36);
            layoutOptionC.TabIndex = 4;
            // 
            // C
            // 
            C.BackColor = Color.FromArgb(216, 158, 0);
            C.Dock = DockStyle.Fill;
            C.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            C.ForeColor = Color.White;
            C.Location = new Point(0, 0);
            C.Margin = new Padding(0, 0, 6, 0);
            C.Name = "C";
            C.Size = new Size(30, 36);
            C.TabIndex = 0;
            C.Text = "C";
            C.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtDapAnC
            // 
            txtDapAnC.BackColor = Color.FromArgb(245, 246, 250);
            txtDapAnC.BorderStyle = BorderStyle.FixedSingle;
            txtDapAnC.Dock = DockStyle.Fill;
            txtDapAnC.Font = new Font("Segoe UI", 10.5F);
            txtDapAnC.Location = new Point(36, 2);
            txtDapAnC.Margin = new Padding(0, 2, 0, 0);
            txtDapAnC.Name = "txtDapAnC";
            txtDapAnC.Size = new Size(410, 26);
            txtDapAnC.TabIndex = 6;
            // 
            // layoutOptionD
            // 
            layoutOptionD.ColumnCount = 2;
            layoutOptionD.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F));
            layoutOptionD.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutOptionD.Controls.Add(label4, 0, 0);
            layoutOptionD.Controls.Add(txtDapAnD, 1, 0);
            layoutOptionD.Dock = DockStyle.Fill;
            layoutOptionD.Location = new Point(466, 108);
            layoutOptionD.Margin = new Padding(10, 2, 0, 6);
            layoutOptionD.Name = "layoutOptionD";
            layoutOptionD.RowCount = 1;
            layoutOptionD.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutOptionD.Size = new Size(446, 36);
            layoutOptionD.TabIndex = 5;
            // 
            // label4
            // 
            label4.BackColor = Color.FromArgb(38, 137, 12);
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(0, 0);
            label4.Margin = new Padding(0, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(30, 36);
            label4.TabIndex = 0;
            label4.Text = "D";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtDapAnD
            // 
            txtDapAnD.BackColor = Color.FromArgb(245, 246, 250);
            txtDapAnD.BorderStyle = BorderStyle.FixedSingle;
            txtDapAnD.Dock = DockStyle.Fill;
            txtDapAnD.Font = new Font("Segoe UI", 10.5F);
            txtDapAnD.Location = new Point(36, 2);
            txtDapAnD.Margin = new Padding(0, 2, 0, 0);
            txtDapAnD.Name = "txtDapAnD";
            txtDapAnD.Size = new Size(410, 26);
            txtDapAnD.TabIndex = 7;
            // 
            // layoutActionRow
            // 
            layoutActionRow.ColumnCount = 5;
            layoutEditor.SetColumnSpan(layoutActionRow, 2);
            layoutActionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            layoutActionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutActionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            layoutActionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            layoutActionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            layoutActionRow.Controls.Add(lblDapAn, 0, 0);
            layoutActionRow.Controls.Add(txtDapAn, 1, 0);
            layoutActionRow.Controls.Add(BtnAdd, 2, 0);
            layoutActionRow.Controls.Add(BtnSua, 3, 0);
            layoutActionRow.Controls.Add(BtnXoa, 4, 0);
            layoutActionRow.Dock = DockStyle.Fill;
            layoutActionRow.Location = new Point(0, 156);
            layoutActionRow.Margin = new Padding(0, 6, 0, 0);
            layoutActionRow.Name = "layoutActionRow";
            layoutActionRow.RowCount = 1;
            layoutActionRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutActionRow.Size = new Size(912, 58);
            layoutActionRow.TabIndex = 6;
            // 
            // lblDapAn
            // 
            lblDapAn.Dock = DockStyle.Fill;
            lblDapAn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDapAn.ForeColor = Color.FromArgb(55, 48, 72);
            lblDapAn.Location = new Point(0, 0);
            lblDapAn.Margin = new Padding(0);
            lblDapAn.Name = "lblDapAn";
            lblDapAn.Size = new Size(118, 58);
            lblDapAn.TabIndex = 0;
            lblDapAn.Text = "Đáp án đúng:";
            lblDapAn.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDapAn
            // 
            txtDapAn.BackColor = Color.FromArgb(245, 246, 250);
            txtDapAn.BorderStyle = BorderStyle.FixedSingle;
            txtDapAn.Dock = DockStyle.Fill;
            txtDapAn.Font = new Font("Segoe UI", 10.5F);
            txtDapAn.Location = new Point(118, 7);
            txtDapAn.Margin = new Padding(0, 7, 16, 0);
            txtDapAn.Name = "txtDapAn";
            txtDapAn.PlaceholderText = "VD: A hoặc nội dung đáp án";
            txtDapAn.Size = new Size(424, 26);
            txtDapAn.TabIndex = 8;
            // 
            // BtnAdd
            // 
            BtnAdd.BackColor = Color.FromArgb(70, 23, 143);
            BtnAdd.Cursor = Cursors.Hand;
            BtnAdd.Dock = DockStyle.Fill;
            BtnAdd.FlatAppearance.BorderSize = 0;
            BtnAdd.FlatStyle = FlatStyle.Flat;
            BtnAdd.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            BtnAdd.ForeColor = Color.White;
            BtnAdd.Location = new Point(562, 2);
            BtnAdd.Margin = new Padding(4, 2, 4, 2);
            BtnAdd.Name = "BtnAdd";
            BtnAdd.Size = new Size(110, 54);
            BtnAdd.TabIndex = 10;
            BtnAdd.Text = "Thêm";
            BtnAdd.UseVisualStyleBackColor = false;
            BtnAdd.Click += BtnAdd_Click;
            // 
            // BtnSua
            // 
            BtnSua.BackColor = Color.FromArgb(19, 104, 206);
            BtnSua.Cursor = Cursors.Hand;
            BtnSua.Dock = DockStyle.Fill;
            BtnSua.FlatAppearance.BorderSize = 0;
            BtnSua.FlatStyle = FlatStyle.Flat;
            BtnSua.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            BtnSua.ForeColor = Color.White;
            BtnSua.Location = new Point(680, 2);
            BtnSua.Margin = new Padding(4, 2, 4, 2);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(110, 54);
            BtnSua.TabIndex = 11;
            BtnSua.Text = "Sửa";
            BtnSua.UseVisualStyleBackColor = false;
            BtnSua.Click += BtnSua_Click;
            // 
            // BtnXoa
            // 
            BtnXoa.BackColor = Color.FromArgb(211, 47, 47);
            BtnXoa.Cursor = Cursors.Hand;
            BtnXoa.Dock = DockStyle.Fill;
            BtnXoa.FlatAppearance.BorderSize = 0;
            BtnXoa.FlatStyle = FlatStyle.Flat;
            BtnXoa.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            BtnXoa.ForeColor = Color.White;
            BtnXoa.Location = new Point(798, 2);
            BtnXoa.Margin = new Padding(4, 2, 0, 2);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(114, 54);
            BtnXoa.TabIndex = 12;
            BtnXoa.Text = "Xóa";
            BtnXoa.UseVisualStyleBackColor = false;
            BtnXoa.Click += BtnXoa_Click;
            // 
            // bangQuestionListView
            // 
            bangQuestionListView.AllowUserToAddRows = false;
            bangQuestionListView.AllowUserToDeleteRows = false;
            bangQuestionListView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 249, 252);
            bangQuestionListView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            bangQuestionListView.BackgroundColor = Color.White;
            bangQuestionListView.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(93, 46, 168);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(93, 46, 168);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            bangQuestionListView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            bangQuestionListView.ColumnHeadersHeight = 40;
            bangQuestionListView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(35, 27, 49);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(228, 220, 247);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(35, 27, 49);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            bangQuestionListView.DefaultCellStyle = dataGridViewCellStyle3;
            bangQuestionListView.Dock = DockStyle.Fill;
            bangQuestionListView.EnableHeadersVisualStyles = false;
            bangQuestionListView.GridColor = Color.FromArgb(230, 226, 240);
            bangQuestionListView.Location = new Point(16, 328);
            bangQuestionListView.Margin = new Padding(0, 0, 0, 10);
            bangQuestionListView.Name = "bangQuestionListView";
            bangQuestionListView.ReadOnly = true;
            bangQuestionListView.RowHeadersVisible = false;
            bangQuestionListView.RowTemplate.Height = 38;
            bangQuestionListView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            bangQuestionListView.Size = new Size(948, 288);
            bangQuestionListView.TabIndex = 13;
            bangQuestionListView.CellClick += bangQuestionListView_CellClick;
            bangQuestionListView.CellContentClick += bangQuestionListView_CellContentClick;
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(BtnImportCSV);
            pnlFooter.Controls.Add(BtnHoanThanh);
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Location = new Point(16, 626);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(0, 4, 0, 0);
            pnlFooter.Size = new Size(948, 58);
            pnlFooter.TabIndex = 14;
            // 
            // BtnImportCSV
            // 
            BtnImportCSV.BackColor = Color.FromArgb(70, 23, 143);
            BtnImportCSV.Cursor = Cursors.Hand;
            BtnImportCSV.Dock = DockStyle.Left;
            BtnImportCSV.FlatAppearance.BorderSize = 0;
            BtnImportCSV.FlatStyle = FlatStyle.Flat;
            BtnImportCSV.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            BtnImportCSV.ForeColor = Color.White;
            BtnImportCSV.Location = new Point(0, 4);
            BtnImportCSV.Name = "BtnImportCSV";
            BtnImportCSV.Size = new Size(190, 54);
            BtnImportCSV.TabIndex = 15;
            BtnImportCSV.Text = "Import CSV";
            BtnImportCSV.UseVisualStyleBackColor = false;
            BtnImportCSV.Click += BtnImportCSV_Click;
            // 
            // BtnHoanThanh
            // 
            BtnHoanThanh.BackColor = Color.FromArgb(38, 137, 12);
            BtnHoanThanh.Cursor = Cursors.Hand;
            BtnHoanThanh.Dock = DockStyle.Right;
            BtnHoanThanh.FlatAppearance.BorderSize = 0;
            BtnHoanThanh.FlatStyle = FlatStyle.Flat;
            BtnHoanThanh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            BtnHoanThanh.ForeColor = Color.White;
            BtnHoanThanh.Location = new Point(732, 4);
            BtnHoanThanh.Name = "BtnHoanThanh";
            BtnHoanThanh.Size = new Size(216, 54);
            BtnHoanThanh.TabIndex = 14;
            BtnHoanThanh.Text = "Lưu && Hoàn thành";
            BtnHoanThanh.UseVisualStyleBackColor = false;
            BtnHoanThanh.Click += BtnHoanThanh_Click;
            // 
            // FrmTaoCauHoi
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 242, 248);
            ClientSize = new Size(980, 700);
            Controls.Add(layoutRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(840, 600);
            Name = "FrmTaoCauHoi";
            StartPosition = FormStartPosition.CenterParent;
            Text = "QuizLive - Quản lý câu hỏi";
            Load += FrmTaoCauHoi_Load;
            layoutRoot.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlEditorCard.ResumeLayout(false);
            layoutEditor.ResumeLayout(false);
            layoutEditor.PerformLayout();
            layoutOptionA.ResumeLayout(false);
            layoutOptionA.PerformLayout();
            layoutOptionB.ResumeLayout(false);
            layoutOptionB.PerformLayout();
            layoutOptionC.ResumeLayout(false);
            layoutOptionC.PerformLayout();
            layoutOptionD.ResumeLayout(false);
            layoutOptionD.PerformLayout();
            layoutActionRow.ResumeLayout(false);
            layoutActionRow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bangQuestionListView).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layoutRoot;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblHeaderSub;
        private Panel pnlEditorCard;
        private TableLayoutPanel layoutEditor;
        private Label label1;
        private TextBox txtCauHoi;
        private TableLayoutPanel layoutOptionA;
        private Label label2;
        private TextBox txtDapAnA;
        private TableLayoutPanel layoutOptionB;
        private Label label3;
        private TextBox txtDapAnB;
        private TableLayoutPanel layoutOptionC;
        private Label C;
        private TextBox txtDapAnC;
        private TableLayoutPanel layoutOptionD;
        private Label label4;
        private TextBox txtDapAnD;
        private TableLayoutPanel layoutActionRow;
        private Label lblDapAn;
        private TextBox txtDapAn;
        private Button BtnAdd;
        private Button BtnImportCSV;
        private Button BtnHoanThanh;
        private DataGridView bangQuestionListView;
        private Button BtnSua;
        private Button BtnXoa;
        private Panel pnlFooter;
    }
}
