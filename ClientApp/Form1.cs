using System.Drawing;
using System.Globalization;
using System.Net.Sockets;
using System.Text;

namespace ClientApp
{
    public partial class Form1 : Form
    {
        private TcpClient? _client;
        private NetworkStream? _stream;
        private readonly object _sendLock = new();
        private bool _connected;

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
            SetConnected(false);
            Log("Клиент готов. Укажите адрес сервера и нажмите «Подключиться».");
        }

        // ---------- Подключение ----------

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (_connected) return;

            string host = txtHost.Text.Trim();
            if (host.Length == 0)
            {
                MessageBox.Show("Укажите адрес сервера.", "Клиент",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Укажите корректный порт (1–65535).", "Клиент",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblStatus.Text = "Подключение...";
            lblStatus.ForeColor = Color.DarkOrange;
            btnConnect.Enabled = false;

            var t = new Thread(() => ConnectWorker(host, port)) { IsBackground = true };
            t.Start();
        }

        private void ConnectWorker(string host, int port)
        {
            try
            {
                var tcp = new TcpClient();
                var async = tcp.BeginConnect(host, port, null, null);
                if (!async.AsyncWaitHandle.WaitOne(5000) || !tcp.Connected)
                {
                    try { tcp.Close(); } catch { }
                    throw new Exception("сервер не ответил за 5 секунд");
                }

                ConfigureKeepAlive(tcp.Client);

                _client = tcp;
                _stream = tcp.GetStream();
                _connected = true;

                var reader = new Thread(ReceiveLoop) { IsBackground = true };
                reader.Start();

                SafeInvoke(() =>
                {
                    SetConnected(true);
                    Log("Подключено к " + host + ":" + port);
                });
            }
            catch (Exception ex)
            {
                SafeInvoke(() =>
                {
                    SetConnected(false);
                    Log("Ошибка подключения: " + ex.Message);
                });
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            CloseConnection("Отключено.");
        }

        // ---------- Приём данных ----------

        private void ReceiveLoop()
        {
            var buffer = new byte[4096];
            var sb = new StringBuilder();
            try
            {
                while (_connected && _stream != null)
                {
                    int n = _stream.Read(buffer, 0, buffer.Length);
                    if (n == 0) break;

                    sb.Append(Encoding.UTF8.GetString(buffer, 0, n));
                    while (true)
                    {
                        string all = sb.ToString();
                        int idx = all.IndexOf('\n');
                        if (idx < 0) break;

                        string line = all.Substring(0, idx).TrimEnd('\r');
                        sb.Remove(0, idx + 1);
                        HandleMessage(line);
                    }
                }
            }
            catch
            {
                // соединение оборвано
            }
            SafeInvoke(() =>
            {
                if (_connected) CloseConnection("Связь с сервером потеряна.");
            });
        }

        private void HandleMessage(string line)
        {
            if (line.Length == 0) return;

            string[] parts = line.Split('|');
            if (parts[0] == "INFO" && parts.Length >= 5)
            {
                try
                {
                    double cpu = double.Parse(parts[1], CultureInfo.InvariantCulture);
                    ulong total = ulong.Parse(parts[2]);
                    ulong used = ulong.Parse(parts[3]);
                    int clients = int.Parse(parts[4]);
                    SafeInvoke(() => UpdateMetrics(cpu, total, used, clients));
                }
                catch { }
                return;
            }
            if (parts[0] == "WELCOME" && parts.Length >= 2)
            {
                Log("Сервер: " + parts[1]);
            }
        }

        private void UpdateMetrics(double cpu, ulong total, ulong used, int clients)
        {
            lblCpu.Text = cpu.ToString("F1", CultureInfo.InvariantCulture) + " %";
            lblRam.Text = FormatBytes(used) + " / " + FormatBytes(total);
            lblClientsOn.Text = clients.ToString();
        }

        // ---------- Отправка ----------

        private void btnSend_Click(object sender, EventArgs e)
        {
            string text = txtMessage.Text;
            if (!_connected)
            {
                Log("Нет подключения — сообщение не отправлено.");
                return;
            }
            if (text.Trim().Length == 0) return;

            if (SafeSend("MSG|" + text + "\n"))
            {
                Log("Вы: " + text);
                txtMessage.Clear();
            }
            else
            {
                CloseConnection("Связь с сервером потеряна.");
            }
        }

        private bool SafeSend(string line)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(line);
                lock (_sendLock)
                {
                    if (_stream == null) return false;
                    _stream.Write(data, 0, data.Length);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void timerPing_Tick(object sender, EventArgs e)
        {
            if (!_connected) return;
            if (!SafeSend("PING\n"))
            {
                CloseConnection("Связь с сервером потеряна.");
            }
        }

        // ---------- Служебное ----------

        private void CloseConnection(string reason)
        {
            _connected = false;
            try { _client?.Close(); } catch { }
            _client = null;
            _stream = null;
            SetConnected(false);
            if (reason.Length > 0) Log(reason);
        }

        private void SetConnected(bool on)
        {
            lblStatus.Text = on ? "Подключен" : "Не подключен";
            lblStatus.ForeColor = on ? Color.Green : Color.Red;
            btnConnect.Enabled = !on;
            btnDisconnect.Enabled = on;
            txtHost.Enabled = !on;
            txtPort.Enabled = !on;
            grpSend.Enabled = on;
        }

        private void SafeInvoke(Action action)
        {
            try
            {
                if (IsHandleCreated && !IsDisposed)
                    BeginInvoke(action);
            }
            catch
            {
                // форма уже закрывается
            }
        }

        private void Log(string text)
        {
            if (txtLog.IsDisposed) return;
            if (txtLog.InvokeRequired)
            {
                txtLog.BeginInvoke((Action)(() => Log(text)));
                return;
            }
            txtLog.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + text + Environment.NewLine);
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            CloseConnection("");
        }

        private static string FormatBytes(ulong bytes)
        {
            double b = bytes;
            if (b >= 1024L * 1024 * 1024) return (b / (1024L * 1024 * 1024)).ToString("F1", CultureInfo.InvariantCulture) + " ГБ";
            if (b >= 1024L * 1024) return (b / (1024L * 1024)).ToString("F1", CultureInfo.InvariantCulture) + " МБ";
            if (b >= 1024) return (b / 1024).ToString("F1", CultureInfo.InvariantCulture) + " КБ";
            return bytes.ToString();
        }

        private static void ConfigureKeepAlive(Socket s)
        {
            try
            {
                s.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
                byte[] inValue = new byte[12];
                BitConverter.GetBytes((uint)5000).CopyTo(inValue, 0);
                BitConverter.GetBytes((uint)2000).CopyTo(inValue, 4);
                BitConverter.GetBytes((uint)2000).CopyTo(inValue, 8);
                s.IOControl(IOControlCode.KeepAliveValues, inValue, null);
            }
            catch { }
        }
    }
}
