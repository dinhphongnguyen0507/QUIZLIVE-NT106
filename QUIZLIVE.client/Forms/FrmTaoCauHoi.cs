using QUIZLIVE.client.Services;
using QUIZLIVE.shared.BoCauHoi;
using QUIZLIVE.shared.Messages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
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

        private void BtnImportCSV_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new()
            {
                Title = "Chọn file CSV câu hỏi",
                Filter = "CSV files (*.csv)|*.csv",
                Multiselect = false,
                CheckFileExists = true
            };

            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                if (!TryReadQuestionsFromCsv(
                        openFileDialog.FileName,
                        out List<ChiTietCauHoi> importedQuestions,
                        out List<string> errors))
                {
                    int maxShow = Math.Min(10, errors.Count);
                    StringBuilder msg = new();
                    msg.AppendLine("Không thể import file CSV vì có dữ liệu không hợp lệ:");
                    msg.AppendLine();

                    for (int i = 0; i < maxShow; i++)
                        msg.AppendLine("• " + errors[i]);

                    if (errors.Count > maxShow)
                        msg.AppendLine($"• ... và {errors.Count - maxShow} lỗi khác.");

                    MessageBox.Show(
                        this,
                        msg.ToString(),
                        "Lỗi dữ liệu CSV",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (importedQuestions.Count == 0)
                {
                    MessageBox.Show(
                        this,
                        "File CSV không có câu hỏi nào để import.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                _currentQuiz.listCauHoi ??= new List<ChiTietCauHoi>();
                _currentQuiz.listCauHoi.AddRange(importedQuestions);
                _chiSoIndex = -1;

                LamMoiBangData();

                MessageBox.Show(
                    this,
                    $"Đã import thành công {importedQuestions.Count} câu hỏi từ CSV!\n" +
                    $"Tổng số câu hỏi hiện tại: {_currentQuiz.listCauHoi.Count}.\n\n" +
                    "Hãy bấm \"Lưu & Hoàn thành\" để lưu toàn bộ lên Server.",
                    "Import CSV thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show(
                    this,
                    "Không thể đọc file CSV:\n" + ex.Message,
                    "Lỗi đọc file",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Lỗi khi import CSV:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static bool TryReadQuestionsFromCsv(
            string filePath,
            out List<ChiTietCauHoi> questions,
            out List<string> errors)
        {
            questions = new List<ChiTietCauHoi>();
            errors = new List<string>();

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length == 0)
            {
                errors.Add("File CSV đang trống.");
                return false;
            }

            string headerLine = lines[0].TrimStart('\uFEFF');
            if (!TryParseCsvLine(headerLine, out List<string> headers, out string headerError))
            {
                errors.Add($"Dòng 1 (tiêu đề): {headerError}");
                return false;
            }

            string[] expectedHeaders =
            {
                "CauHoi", "OptionA", "OptionB", "OptionC", "OptionD", "DapAn", "TimeLimit"
            };

            bool headerValid = headers.Count == expectedHeaders.Length;
            if (headerValid)
            {
                for (int c = 0; c < expectedHeaders.Length; c++)
                {
                    if (!string.Equals(headers[c].Trim(), expectedHeaders[c], StringComparison.OrdinalIgnoreCase))
                    {
                        headerValid = false;
                        break;
                    }
                }
            }

            if (!headerValid)
            {
                errors.Add("File CSV không đúng định dạng! Dòng tiêu đề phải có đủ 7 cột: CauHoi, OptionA, OptionB, OptionC, OptionD, DapAn, TimeLimit.");
                return false;
            }

            for (int i = 1; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                string rawLine = lines[i];

                if (string.IsNullOrWhiteSpace(rawLine))
                    continue;

                if (!TryParseCsvLine(rawLine, out List<string> fields, out string parseError))
                {
                    errors.Add($"Dòng {lineNumber}: {parseError}");
                    continue;
                }

                if (fields.Count != 7)
                {
                    errors.Add($"Dòng {lineNumber}: Phải có đúng 7 cột (hiện có {fields.Count} cột).");
                    continue;
                }

                string cauHoi = fields[0].Trim();
                string optionA = fields[1].Trim();
                string optionB = fields[2].Trim();
                string optionC = fields[3].Trim();
                string optionD = fields[4].Trim();
                string rawDapAn = fields[5].Trim();
                string rawTimeLimit = fields[6].Trim();

                if (string.IsNullOrWhiteSpace(cauHoi))
                {
                    errors.Add($"Dòng {lineNumber}: Không được bỏ trống câu hỏi.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(optionA) ||
                    string.IsNullOrWhiteSpace(optionB) ||
                    string.IsNullOrWhiteSpace(optionC) ||
                    string.IsNullOrWhiteSpace(optionD))
                {
                    errors.Add($"Dòng {lineNumber}: Phải nhập đủ 4 đáp án A, B, C, D.");
                    continue;
                }

                if (!TryNormalizeAnswer(rawDapAn, out string dapAnHopLe))
                {
                    errors.Add($"Dòng {lineNumber}: Đáp án đúng '{rawDapAn}' không hợp lệ (chỉ nhận A, B, C hoặc D).");
                    continue;
                }

                if (!int.TryParse(rawTimeLimit, out int timeLimit) || timeLimit <= 0)
                {
                    errors.Add($"Dòng {lineNumber}: TimeLimit '{rawTimeLimit}' phải là số nguyên dương.");
                    continue;
                }

                questions.Add(new ChiTietCauHoi
                {
                    CauHoi = cauHoi,
                    OptionA = optionA,
                    OptionB = optionB,
                    OptionC = optionC,
                    OptionD = optionD,
                    DapAn = dapAnHopLe,
                    TimeLimit = timeLimit
                });
            }

            return errors.Count == 0;
        }

        private static bool TryParseCsvLine(
            string line,
            out List<string> fields,
            out string errorMessage)
        {
            fields = new List<string>();
            errorMessage = "";

            StringBuilder current = new();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];

                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current.Append(ch);
                    }
                }
                else
                {
                    if (ch == ',')
                    {
                        fields.Add(current.ToString());
                        current.Clear();
                    }
                    else if (ch == '"' && current.Length == 0)
                    {
                        inQuotes = true;
                    }
                    else if (ch == '"')
                    {
                        errorMessage = "Dấu ngoặc kép '\"' không hợp lệ trong ô dữ liệu.";
                        return false;
                    }
                    else
                    {
                        current.Append(ch);
                    }
                }
            }

            if (inQuotes)
            {
                errorMessage = "Dấu ngoặc kép '\"' chưa được đóng.";
                return false;
            }

            fields.Add(current.ToString());
            return true;
        }
    }

    internal class BoCauHoi
    {
    }
}
