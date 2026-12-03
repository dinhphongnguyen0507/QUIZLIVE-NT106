
using QUIZLIVE.shared.Messages;
using QUIZLIVE.Shared.Messages;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace QUIZLIVE.client.Services
{
    public class ClientNetworkService : IAsyncDisposable
    {
        private TcpClient? _client;
        private StreamReader? _reader;
        private StreamWriter? _writer;

        private CancellationTokenSource? _receiveCts;
        private Task? _receiveTask;

        private readonly SemaphoreSlim _sendLock = new(1, 1);

        private readonly ConcurrentDictionary<
            string,
            TaskCompletionSource<NetworkMessage>
        > _pendingRequests = new();

        public event Action<NetworkMessage>? MessageReceived;

        public async Task ConnectAsync(string ip, int port)
        {
            if (_client != null)
                throw new InvalidOperationException(
                    "Client da ket noi Server.");

            TcpClient client = new TcpClient();

            try
            {
                await client.ConnectAsync(ip, port);

                NetworkStream stream = client.GetStream();

                _reader = new StreamReader(
                    stream,
                    Encoding.UTF8,
                    false,
                    1024,
                    true);

                _writer = new StreamWriter(
                    stream,
                    new UTF8Encoding(false),
                    1024,
                    true)
                {
                    AutoFlush = true
                };

                _client = client;

                _receiveCts = new CancellationTokenSource();

                _receiveTask = ReceiveLoopAsync(_receiveCts);
            }
            catch
            {
                client.Dispose();
                _reader?.Dispose();
                _writer?.Dispose();

                _reader = null;
                _writer = null;

                throw;
            }
        }

        public async Task<NetworkMessage> SendRequestAsync(
            NetworkMessage request,
            string expectedResponseType,
            CancellationToken cancellationToken = default)
        {
            if (_client == null || _writer == null)
                throw new InvalidOperationException(
                    "Client chua ket noi Server.");

            if (string.IsNullOrWhiteSpace(request.RequestId))
                request.RequestId = Guid.NewGuid().ToString("N");

            var completion =
                new TaskCompletionSource<NetworkMessage>(
                    TaskCreationOptions.RunContinuationsAsynchronously);

            if (!_pendingRequests.TryAdd(
                request.RequestId,
                completion))
            {
                throw new InvalidOperationException(
                    "RequestId bi trung lap.");
            }

            try
            {
                await _sendLock.WaitAsync(cancellationToken);

                try
                {
                    if (_writer == null)
                        throw new IOException(
                            "Ket noi Server khong con ton tai.");

                    string json = ProtocolJson.Serialize(request);

                    await _writer.WriteLineAsync(json);
                }
                finally
                {
                    _sendLock.Release();
                }

                NetworkMessage response =
                    await completion.Task.WaitAsync(
                        TimeSpan.FromSeconds(20),
                        cancellationToken);

                if (response.Type != expectedResponseType &&
                    response.Type != MessageTypes.Error)
                {
                    throw new InvalidDataException(
                        "Loai phan hoi khong dung mong doi.");
                }

                return response;
            }
            catch
            {
                _pendingRequests.TryRemove(
                    request.RequestId,
                    out _);

                throw;
            }
        }

        private async Task ReceiveLoopAsync(
            CancellationTokenSource receiveCts)
        {
            Exception? disconnectReason = null;

            try
            {
                while (!receiveCts.IsCancellationRequested)
                {
                    if (_reader == null)
                        break;

                    string? json = await _reader.ReadLineAsync();

                    if (json == null)
                    {
                        disconnectReason = new IOException(
                            "Server da dong ket noi.");

                        break;
                    }

                    NetworkMessage? message =
                        ProtocolJson.Deserialize<NetworkMessage>(json);

                    if (message == null)
                        continue;

                    if (!string.IsNullOrWhiteSpace(message.RequestId) &&
                        _pendingRequests.TryRemove(
                            message.RequestId,
                            out var completion))
                    {
                        completion.TrySetResult(message);
                    }
                    else
                    {
                        MessageReceived?.Invoke(message);
                    }
                }
            }
            catch (Exception ex)
            {
                if (!receiveCts.IsCancellationRequested)
                    disconnectReason = ex;
            }
            finally
            {
                Exception reason = disconnectReason ??
                    new IOException("Ket noi den Server da dong.");

                foreach (var item in _pendingRequests)
                {
                    if (_pendingRequests.TryRemove(
                        item.Key,
                        out var completion))
                    {
                        completion.TrySetException(reason);
                    }
                }

                if (ReferenceEquals(_receiveCts, receiveCts))
                {
                    CloseConnectionResources();

                    _receiveCts = null;
                    _receiveTask = null;
                }

                receiveCts.Dispose();
            }
        }

        private void CloseConnectionResources()
        {
            _writer?.Dispose();
            _reader?.Dispose();
            _client?.Close();

            _writer = null;
            _reader = null;
            _client = null;
        }

        public async Task DisconnectAsync()
        {
            CancellationTokenSource? cts = _receiveCts;

            if (cts != null)
            {
                try
                {
                    cts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                }

                _client?.Close();

                if (_receiveTask != null)
                {
                    try
                    {
                        await _receiveTask;
                    }
                    catch
                    {
                    }
                }
            }

            CloseConnectionResources();
        }

        public async ValueTask DisposeAsync()
        {
            await DisconnectAsync();

            _sendLock.Dispose();
        }
    }
}
