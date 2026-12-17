using QUIZLIVE.client.Services;
using QUIZLIVE.shared.BoCauHoi;
using QUIZLIVE.shared.Messages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmTaoCauHoi : Form
    {
        private BoCauHoiQuiz _currentQuiz = new BoCauHoiQuiz();

        private readonly ClientNetworkService? _networkService;

        private int _chiSoIndex = -1;
        public BoCauHoiQuiz QuizFinish => _currentQuiz;

        public FrmTaoCauHoi()
        {
            InitializeComponent();
        }

        public FrmTaoCauHoi(BoCauHoiQuiz quiz1, ClientNetworkService? networkService = null)
        {
            InitializeComponent();
            _currentQuiz = quiz1;
            _networkService = networkService;
            // simplify Colums !
            bangQuestionListView.RowHeadersVisible = false;
            bangQuestionListView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            bangQuestionListView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            bangQuestionListView.ReadOnly = true;
            bangQuestionListView.DataBindingComplete += (s, e) =>
            {
                if (_chiSoIndex < 0)
                    ClearGridSelection();
            };
            Shown += (s, e) =>
            {
                if (_chiSoIndex < 0)
                    ClearGridSelection();
            };
            LamMoiBangData();
        }

        private void ClearGridSelection()
        {
            bangQuestionListView.ClearSelection();
            bangQuestionListView.CurrentCell = null;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FrmTaoCauHoi_Load(object sender, EventArgs e)
        {
            if (_chiSoIndex < 0)
                ClearGridSelection();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LamMoiBangData()
        {
            bangQuestionListView.DataSource = null;
            if (_currentQuiz.listCauHoi != null && _currentQuiz.listCauHoi.Count > 0)
            {
                bangQuestionListView.DataSource = new System.ComponentModel.BindingList<ChiTietCauHoi>(_currentQuiz.listCauHoi);
            }
            // Tam thoi xoa TimeLimit!
            if (bangQuestionListView.Columns["TimeLimit"] is DataGridViewColumn timeCol)
            {
                timeCol.Visible = false;
            }
            SetColumnHeader("CauHoi", "Câu hỏi");
            SetColumnHeader("OptionA", "Đáp án A");
            SetColumnHeader("OptionB", "Đáp án B");
            SetColumnHeader("OptionC", "Đáp án C");
            SetColumnHeader("OptionD", "Đáp án D");
            SetColumnHeader("DapAn", "Đáp án đúng");

            if (_chiSoIndex < 0)
                ClearGridSelection();
        }

        private void SetColumnHeader(string columnName, string headerText)
        {
            if (bangQuestionListView.Columns[columnName] is DataGridViewColumn col)
            {
                col.HeaderText = headerText;
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private static bool TryNormalizeAnswer(string raw, out string normalized)
        {
            normalized = (raw ?? string.Empty).Trim().ToUpperInvariant();
            return normalized is "A" or "B" or "C" or "D";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCauHoi.Text) || string.IsNullOrWhiteSpace(txtDapAn.Text) ||
                string.IsNullOrWhiteSpace(txtDapAnA.Text) || string.IsNullOrWhiteSpace(txtDapAnB.Text) ||
                string.IsNullOrWhiteSpace(txtDapAnC.Text) || string.IsNullOrWhiteSpace(txtDapAnD.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ các trường!");
                return;
            }

            if (!TryNormalizeAnswer(txtDapAn.Text, out string dapAnHopLe))
            {
                MessageBox.Show("Đáp án đúng chỉ được nhập A, B, C hoặc D!");
                txtDapAn.Focus();
                return;
            }

            var quiz = new ChiTietCauHoi
            {
                CauHoi = txtCauHoi.Text.Trim(),
                OptionA = txtDapAnA.Text.Trim(),
                OptionB = txtDapAnB.Text.Trim(),
                OptionC = txtDapAnC.Text.Trim(),
                OptionD = txtDapAnD.Text.Trim(),
                DapAn = dapAnHopLe
            };
            _currentQuiz.listCauHoi.Add(quiz);

            LamMoiBangData();

            txtCauHoi.Clear(); txtDapAnA.Clear(); txtDapAnB.Clear(); txtDapAnC.Clear(); txtDapAnD.Clear();
            txtDapAn.Clear();
            txtCauHoi.Focus();
        }


        private async void BtnHoanThanh_Click(object sender, EventArgs e)
        {
            if (_currentQuiz.listCauHoi.Count == 0)
            {
                var confirm = MessageBox.Show( "Danh sách câu hỏi đang trống. Bạn có chắc muốn xóa toàn bộ câu hỏi của bộ đề này không?","Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );
                if (confirm != DialogResult.Yes)
                    return;
            }

            if (_networkService == null)
            {
                MessageBox.Show("Không tìm thấy kết nối Server!");
                return;
            }

            this.ActiveControl = null;
            BtnHoanThanh.Enabled = false;

            try
                {
                    var requestDataAddQuestion = new AddQuestionsRequest
                    {
                        QuizSetId = _currentQuiz.QuizId,
                        Questions = _currentQuiz.listCauHoi
                    };

                var RequestAddQuestion = new NetworkMessage
                {
                    Type = MessageTypes.AddQuestionsRequest,
                    Data = ProtocolJson.ToElement(requestDataAddQuestion)
                };

                NetworkMessage ResponseQuestion = await _networkService.SendRequestAsync(
                    RequestAddQuestion,
                    MessageTypes.AddQuestionsResponse
                );

                var resultDataAddQuestion = ProtocolJson.ReadData<AddQuestionsResponse>(ResponseQuestion.Data);

                if (resultDataAddQuestion == null || !resultDataAddQuestion.Success)
                {
                    MessageBox.Show(resultDataAddQuestion?.Message ?? "Lưu chi tiết câu hỏi thất bại!");
                    return;
                }

                MessageBox.Show(
                    $"Đã lưu {_currentQuiz.listCauHoi.Count} câu hỏi thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi câu hỏi lên Server:\n" + ex.Message);
            }
            finally
            {
                if (!IsDisposed)
                    BtnHoanThanh.Enabled = true;
            }

            

        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (_chiSoIndex < 0 || _chiSoIndex >= _currentQuiz.listCauHoi.Count)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 dòng để sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCauHoi.Text) || string.IsNullOrWhiteSpace(txtDapAn.Text) ||
                string.IsNullOrWhiteSpace(txtDapAnA.Text) || string.IsNullOrWhiteSpace(txtDapAnB.Text) ||
                string.IsNullOrWhiteSpace(txtDapAnC.Text) || string.IsNullOrWhiteSpace(txtDapAnD.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ các trường!");
                return;
            }

            if (!TryNormalizeAnswer(txtDapAn.Text, out string dapAnHopLe))
            {
                MessageBox.Show("Đáp án đúng chỉ được nhập A, B, C hoặc D!");
                txtDapAn.Focus();
                return;
            }

            var ChangeOption = _currentQuiz.listCauHoi[_chiSoIndex];
            ChangeOption.CauHoi = txtCauHoi.Text.Trim();
            ChangeOption.OptionA = txtDapAnA.Text.Trim();
            ChangeOption.OptionB = txtDapAnB.Text.Trim();
            ChangeOption.OptionC = txtDapAnC.Text.Trim();
            ChangeOption.OptionD = txtDapAnD.Text.Trim();
            ChangeOption.DapAn = dapAnHopLe;

            _chiSoIndex = -1;

            LamMoiBangData();
            txtCauHoi.Clear(); txtDapAnA.Clear(); txtDapAnB.Clear();
            txtDapAnC.Clear(); txtDapAnD.Clear(); txtDapAn.Clear();
            txtCauHoi.Focus();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (_chiSoIndex < 0 || _chiSoIndex >= _currentQuiz.listCauHoi.Count)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 cột để xóa !");
                return;
            }
            _currentQuiz.listCauHoi.RemoveAt(_chiSoIndex);

            _chiSoIndex = -1;
            LamMoiBangData();
            txtCauHoi.Clear(); txtDapAnA.Clear(); txtDapAnB.Clear();
            txtDapAnC.Clear(); txtDapAnD.Clear(); txtDapAn.Clear();
            txtCauHoi.Focus();
        }

        private void bangQuestionListView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _currentQuiz.listCauHoi.Count) return;
            _chiSoIndex = e.RowIndex;
            var Option = _currentQuiz.listCauHoi[_chiSoIndex];

            txtCauHoi.Text = Option.CauHoi;
            txtDapAn.Text = Option.DapAn;
            txtDapAnA.Text = Option.OptionA;
            txtDapAnB.Text = Option.OptionB;
            txtDapAnC.Text = Option.OptionC;
            txtDapAnD.Text = Option.OptionD;
        }

        private void bangQuestionListView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    internal class BoCauHoi
    {
    }
}
