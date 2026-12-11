
using QUIZLIVE.server.Database;
using QUIZLIVE.server.Services;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.shared.Messages;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using QUIZLIVE.server.Repositories;
using QUIZLIVE.shared.BoCauHoi;

namespace QUIZLIVE.server
{
    public partial class Frmserver : Form
    {
        private TcpListener? server;
        private bool isClosing = false;

        private readonly AuthService authService = new AuthService();
        private readonly QuizSetRepository quizSetRepository = new QuizSetRepository();

        public Frmserver()
        {
            InitializeComponent();
        }

        private async void btnStartServer_Click(object sender, EventArgs e)
        {
            try
            {
                server = new TcpListener(IPAddress.Any, 5000);
                server.Start();

                WriteLog("Server dang lang nghe tren port 5000");

                while (!isClosing)
                {
                    TcpClient client = await server.AcceptTcpClientAsync();

                    WriteLog(
                        "Co Client ket noi: " +
                        client.Client.RemoteEndPoint
                    );

                    _ = HandleClientAsync(client);
                }
            }
            catch (SocketException) when (isClosing)
            {
            }
            catch (ObjectDisposedException) when (isClosing)
            {
            }
            catch (Exception ex)
            {
                WriteLog("Loi Server: " + ex.Message);
            }
            finally
            {
                server?.Stop();
                server = null;
                WriteLog("Server da dung.");
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            string address = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
            int? hostIdDangNhap = null;

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(
                    stream, Encoding.UTF8, false, 1024, true))
                using (StreamWriter writer = new StreamWriter(
                    stream, new UTF8Encoding(false), 1024, true))
                {
                    writer.AutoFlush = true;

                    while (!isClosing)
                    {
                        string? line = await reader.ReadLineAsync();

                        if (line == null)
                            break;

                        try
                        {
                            NetworkMessage? request =
                                ProtocolJson.Deserialize<NetworkMessage>(line);

                            if (request == null)
                                continue;

                            WriteLog("Nhan yeu cau: " + request.Type);

                            NetworkMessage response = ProcessRequest(request, ref hostIdDangNhap);


                            string json =
                                ProtocolJson.Serialize(response);

                            await writer.WriteLineAsync(json);
                        }
                        catch (Exception ex)
                        {
                            WriteLog("Loi xu ly du lieu: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (!isClosing)
                    WriteLog("Loi Client: " + ex.Message);
            }
            finally
            {
                WriteLog("Client ngat ket noi: " + address);
            }
        }

        private NetworkMessage ProcessRequest(NetworkMessage request, ref int? hostIdDangNhap)
        {
            object result;
            string responseType = "ERROR";

            try
            {
                switch (request.Type)
                {
                    case MessageTypes.GetMyQuizSetsRequest:
                        {

                            if (!hostIdDangNhap.HasValue)
                            {
                                responseType = MessageTypes.Error;

                                result = new AuthResponse
                                {
                                    Success = false,
                                    Message = "Ban chua dang nhap Host."
                                };

                                break;
                            }


                            List<QuizSetSummary> danhSach =
                                quizSetRepository.GetQuizSetsByHost(
                                    hostIdDangNhap.Value
                                );

                            responseType = MessageTypes.GetMyQuizSetsResponse;

                            result = danhSach;

                            WriteLog(
                                $"HostId = {hostIdDangNhap.Value} " +
                                $"da tai {danhSach.Count} bo cau hoi."
                            );

                            break;
                        }
                    case MessageTypes.GetMyDetailQuestionRequest:
                        {
                            responseType = MessageTypes.GetMyDetailQuestionResponse;

                            GetMyDetailQuestionRequest data = ProtocolJson.ReadData<GetMyDetailQuestionRequest>(request.Data);
                            if (data == null || data.GetQuizID <= 0)
                            {
                                GetMyDetailQuestionResponse response = new GetMyDetailQuestionResponse();
                                response.Message = "Lỗi mã bộ câu hỏi ! ";
                                response.Success = false;

                            }
                            List<ChiTietCauHoi> listCauHoi = quizSetRepository.LayChiTietCauHoi(data.GetQuizID);
                            result = new GetMyDetailQuestionResponse()
                            {
                                Message = "Lấy chi tiết câu hỏi thành công ! ",
                                Success = true, 
                                Questions = listCauHoi
                            };
                            WriteLog($"HostId = {hostIdDangNhap} da tai {listCauHoi.Count} cau hoi cho QuizSetId = {data.GetQuizID}");
                            break;
                        }
                    case MessageTypes.CreateQuizSetRequest:
                        {
                            responseType = MessageTypes.CreateQuizSetResponse;


                            CreateQuizSetRequest? data =
                                ProtocolJson.ReadData<CreateQuizSetRequest>(
                                    request.Data
                                );


                            if (!hostIdDangNhap.HasValue)
                            {
                                result = new CreateQuizSetResponse
                                {
                                    Success = false,
                                    Message = "Ban chua dang nhap Host."
                                };

                                break;
                            }


                            if (data == null ||
                                string.IsNullOrWhiteSpace(data.Title))
                            {
                                result = new CreateQuizSetResponse
                                {
                                    Success = false,
                                    Message = "Ten bo cau hoi khong duoc de trong."
                                };

                                break;
                            }

                            string tenBoCauHoi = data.Title.Trim();

                            string? moTa = string.IsNullOrWhiteSpace(data.Description)
                                ? null
                                : data.Description.Trim();

                            if (tenBoCauHoi.Length > 100 ||
                                (moTa != null && moTa.Length > 500))
                            {
                                result = new CreateQuizSetResponse
                                {
                                    Success = false,
                                    Message = "Thong tin vuot qua do dai cho phep."
                                };

                                break;
                            }


                            int quizSetId = quizSetRepository.CreateQuizSet(
                                hostIdDangNhap.Value,
                                tenBoCauHoi,
                                moTa
                            );

                            quizSetRepository.AddChiTietCauHoi(quizSetId, data.CauHoi);


                            result = new CreateQuizSetResponse
                            {
                                Success = true,
                                Message = "Tao bo cau hoi thanh cong.",
                                QuizSetId = quizSetId
                            };

                            WriteLog(
                                $"Tao bo cau hoi thanh cong. " +
                                $"HostId = {hostIdDangNhap}, QuizSetId = {quizSetId}"
                            );

                            break;
                        }

                    case MessageTypes.AddQuestionsRequest:
                        {
                            responseType = MessageTypes.AddQuestionsResponse;

                            AddQuestionsRequest? data = ProtocolJson.ReadData<AddQuestionsRequest>(request.Data);

                            if (data == null || data.QuizSetId <= 0 || data.Questions == null )
                            {
                                result = new AddQuestionsResponse
                                {
                                    Success = false,
                                    Message = "Danh sach cau hoi hoac QuizSetId khong hop le."
                                };
                                break;
                            }
                            quizSetRepository.AddChiTietCauHoi(data.QuizSetId, data.Questions);

                            result = new AddQuestionsResponse
                            {
                                Success = true,
                                Message = "Luu chi tiet cau hoi thanh cong."
                            };

                            WriteLog($"Da luu {data.Questions.Count} cau hoi vao QuizSetId = {data.QuizSetId}");
                            break;
                        }
                

                    case "REGISTER_REQUEST":
                        {
                            RegisterRequest? data =
                                ProtocolJson.ReadData<RegisterRequest>(
                                    request.Data
                                );

                            responseType = "REGISTER_RESPONSE";

                            result = data == null
                                ? new AuthResponse
                                {
                                    Success = false,
                                    Message = "Du lieu dang ky khong hop le."
                                }
                                : authService.Register(data);

                            break;
                        }

                    case "LOGIN_REQUEST":
                        {
                            LoginRequest? data =
                                ProtocolJson.ReadData<LoginRequest>(
                                    request.Data
                                );


                            hostIdDangNhap = null;


                            responseType = "LOGIN_RESPONSE";


                            AuthResponse authResult = data == null
                                ? new AuthResponse
                                {
                                    Success = false,
                                    Message = "Du lieu dang nhap khong hop le."
                                }
                                : authService.Login(data);


                            result = authResult;


                            if (authResult.Success && authResult.HostId.HasValue)
                            {
                                hostIdDangNhap = authResult.HostId.Value;

                                WriteLog(
                                    $"Host dang nhap thanh cong. HostId = {hostIdDangNhap}"
                                );
                            }

                            break;
                        }

                    default:
                        {
                            responseType = "ERROR";

                            result = new AuthResponse
                            {
                                Success = false,
                                Message = "Yeu cau khong hop le."
                            };

                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                WriteLog("Loi nghiep vu: " + ex.ToString());

                if (request.Type == MessageTypes.CreateQuizSetRequest)
                {
                    responseType = MessageTypes.CreateQuizSetResponse;

                    result = new CreateQuizSetResponse
                    {
                        Success = false,
                        Message = "Server khong the tao bo cau hoi."
                    };
                }
                else if (request.Type == MessageTypes.GetMyQuizSetsRequest)
                {
                    responseType = MessageTypes.Error;

                    result = new AuthResponse
                    {
                        Success = false,
                        Message = "Server khong the lay danh sach bo cau hoi."
                    };
                }

                else if (request.Type == MessageTypes.AddQuestionsRequest)
                {
                    result = new AddQuestionsResponse
                    {
                        Success = false,
                        Message = "Server khong the tao bo chi tiet cau hoi ! "
                    };
                }
                else
                {
                    responseType = request.Type switch
                    {
                        MessageTypes.RegisterRequest =>
                            MessageTypes.RegisterResponse,

                        MessageTypes.LoginRequest =>
                            MessageTypes.LoginResponse,

                        _ => MessageTypes.Error
                    };

                    result = new AuthResponse
                    {
                        Success = false,
                        Message = "Server khong the xu ly yeu cau."
                    };
                }
            }

            return new NetworkMessage
            {
                Type = responseType,
                RequestId = request.RequestId,
                Data = ProtocolJson.ToElement(result)
            };
        }

        private void WriteLog(string message)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => WriteLog(message)));
                return;
            }

            txtlog.AppendText(
                "[" + DateTime.Now.ToString("HH:mm:ss") + "] " +
                message + Environment.NewLine
            );
        }

        private void btnTestDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                using var connection =
                    DatabaseConnection.GetConnection();

                connection.Open();

                MessageBox.Show(
                    "Ket noi SQL Server thanh cong!\n" +
                    "Server: " + connection.DataSource + "\n" +
                    "Database: " + connection.Database,
                    "Thong bao",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ket noi that bai!\n" + ex.Message,
                    "Loi SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isClosing = true;
            server?.Stop();

            base.OnFormClosing(e);
        }

        private void Frmserver_Load(object sender, EventArgs e)
        {

        }
    }
}
