using System.Drawing;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;

namespace ServerApp
{
    public partial class Form1 : Form
    {
        private class ClientInfo
        {
            public int Id;
            public string Name = "";
            public TcpClient Client = null!;
            public NetworkStream Stream = null!;
            public string Status = "Online";
            public string Address = "";
        }

        private TcpListener? _listener;
        private readonly List<ClientInfo> _clients = new();
        private readonly object _lock = new();
        private bool _running;
        private int _nextId = 1;

        private static ulong _prevIdle;
        private static ulong _prevTotal;

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
            UpdateServerState(false);
            Log("Сервер готов. Нажмите «Запустить сервер».");
        }

        // ---------- Запуск / остановка ----------

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_running) { StopServer(); return; }

            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Укажите корректный порт (1–65535).", "Сервер",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _listener = new TcpListener(IPAddress.Any, port);
            try
            {
                _listener.Start();
            }
            catch (Exception ex)
            {
                _listener = null;
                Log("Не удалось занять порт " + port + ": " + ex.Message);
                MessageBox.Show("Не удалось занять порт " + port + ".\nВозможно, он уже используется.",
                    "Сервер", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _running = true;
            var acceptThread = new Thread(AcceptLoop) { IsBackground = true };
            acceptThread.Start();
            UpdateServerState(true);
            Log("Сервер запущен. Порт: " + port);
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                TcpClient tcp;
                try
                {
                    tcp = _listener.AcceptTcpClient();
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception)
                {
                    if (!_running) break;
                    Thread.Sleep(200);
                    continue;
                }

                ConfigureKeepAlive(tcp.Client);

                var info = new ClientInfo
                {
                    Id = _nextId,
                    Name = "Клиент #" + _nextId,
                    Client = tcp,
                    Stream = tcp.GetStream(),
                    Status = "Online",
                    Address = tcp.Client.RemoteEndPoint != null ? tcp.Client.RemoteEndPoint.ToString() : "?"
                };
                _nextId++;

                SendWelcome(info);

                lock (_lock) _clients.Add(info);
                Log("Подключился " + info.Name + " (" + info.Address + ")");

                var reader = new Thread(() => ReceiveLoop(info)) { IsBackground = true };
                reader.Start();
            }
        }

        private void ReceiveLoop(ClientInfo info)
        {
            var buffer = new byte[4096];
            var sb = new StringBuilder();
            try
            {
                while (_running)
                {
                    int n = info.Stream.Read(buffer, 0, buffer.Length);
                    if (n == 0) break; // клиент закрыл соединение сам

                    sb.Append(Encoding.UTF8.GetString(buffer, 0, n));
                    while (true)
                    {
                        string all = sb.ToString();
                        int idx = all.IndexOf('\n');
                        if (idx < 0) break;

                        string line = all.Substring(0, idx).TrimEnd('\r');
                        sb.Remove(0, idx + 1);
                        HandleMessage(info, line);
                    }
                }
            }
            catch
            {
                // ошибка чтения — соединение оборвано
            }
            MarkOffline(info);
        }

        private void HandleMessage(ClientInfo info, string line)
        {
            if (line.Length == 0) return;

            if (line == "PING")
            {
                // проверка связи от клиента — просто подтверждаем, что он жив
                return;
            }

            if (line.StartsWith("MSG|"))
            {
                Log(info.Name + ": " + line.Substring(4));
            }
        }

        // ---------- Рассылка показателей ----------

        private void timer1_Tick(object sender, EventArgs e)
        {
            double cpu = GetCpuPercent();
            GetMemory(out ulong total, out ulong used);

            int online;
            lock (_lock) online = _clients.Count(c => c.Status == "Online");

            lblCpu.Text = cpu.ToString("F1", CultureInfo.InvariantCulture) + " %";
            lblRam.Text = FormatBytes(used) + " / " + FormatBytes(total);
            lblClientsOn.Text = online.ToString();
            RefreshClientList();

            if (!_running) return;

            // каждому клиенту — отдельная отправка
            string msg = "INFO|" +
                cpu.ToString("F1", CultureInfo.InvariantCulture) + "|" +
                total + "|" + used + "|" + online + "\n";

            ClientInfo[] snapshot;
            lock (_lock) snapshot = _clients.Where(c => c.Status == "Online").ToArray();
            foreach (var c in snapshot)
            {
                SafeSend(c, msg);
            }
        }

        private void SendWelcome(ClientInfo info)
        {
            SafeSend(info, "WELCOME|" + info.Name + "\n");
        }

        private void SafeSend(ClientInfo info, string line)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(line);
                info.Stream.Write(data, 0, data.Length);
            }
            catch
            {
                // отправить не удалось — клиент недоступен
                MarkOffline(info);
            }
        }

        private void MarkOffline(ClientInfo info)
        {
            bool changed = false;
            lock (_lock)
            {
                if (info.Status != "Offline")
                {
                    info.Status = "Offline";
                    changed = true;
                }
            }
            if (changed)
            {
                try { info.Client.Close(); } catch { }
                Log(info.Name + " потерян — помечен как Offline.");
            }
        }

        // ---------- Служебное ----------

        private void StopServer()
        {
            _running = false;
            try { _listener?.Stop(); } catch { }

            lock (_lock)
            {
                foreach (var c in _clients)
                {
                    c.Status = "Offline";
                    try { c.Client.Close(); } catch { }
                }
            }
            UpdateServerState(false);
            Log("Сервер остановлен.");
        }

        private void UpdateServerState(bool running)
        {
            btnStart.Text = running ? "Остановить сервер" : "Запустить сервер";
            txtPort.Enabled = !running;
        }

        private void RefreshClientList()
        {
            ClientInfo[] snapshot;
            lock (_lock) snapshot = _clients.ToArray();

            lstClients.BeginUpdate();
            lstClients.Items.Clear();
            foreach (var c in snapshot)
            {
                var item = new ListViewItem(c.Name);
                item.SubItems.Add(c.Status == "Online" ? "Online" : "Offline");
                item.SubItems.Add(c.Address);
                if (c.Status != "Online") item.ForeColor = Color.Gray;
                lstClients.Items.Add(item);
            }
            lstClients.EndUpdate();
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
            if (_running) StopServer();
        }

        // ---------- Системные показатели ----------

        [StructLayout(LayoutKind.Sequential)]
        private struct FILETIME
        {
            public uint dwLowDateTime;
            public uint dwHighDateTime;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetSystemTimes(out FILETIME lpIdleTime, out FILETIME lpKernelTime, out FILETIME lpUserTime);

        private static ulong ToUInt64(FILETIME ft)
        {
            return ((ulong)ft.dwHighDateTime << 32) | ft.dwLowDateTime;
        }

        private static double GetCpuPercent()
        {
            if (GetSystemTimes(out FILETIME idle, out FILETIME kernel, out FILETIME user))
            {
                ulong idleNow = ToUInt64(idle);
                ulong totalNow = ToUInt64(kernel) + ToUInt64(user);

                ulong dIdle = idleNow - _prevIdle;
                ulong dTotal = totalNow - _prevTotal;
                _prevIdle = idleNow;
                _prevTotal = totalNow;

                if (dTotal > 0)
                {
                    double p = 100.0 * (dTotal - dIdle) / dTotal;
                    if (p < 0) p = 0;
                    if (p > 100) p = 100;
                    return p;
                }
            }
            return 0;
        }

        [StructLayout(LayoutKind.Sequential)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        private static void GetMemory(out ulong total, out ulong used)
        {
            var st = new MEMORYSTATUSEX();
            if (GlobalMemoryStatusEx(st))
            {
                total = st.ullTotalPhys;
                used = st.ullTotalPhys - st.ullAvailPhys;
            }
            else
            {
                total = 0;
                used = 0;
            }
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
                // Windows: первый проб через 5 секунд, дальше каждые 2 секунды
                byte[] inValue = new byte[12];
                BitConverter.GetBytes((uint)5000).CopyTo(inValue, 0);
                BitConverter.GetBytes((uint)2000).CopyTo(inValue, 4);
                BitConverter.GetBytes((uint)2000).CopyTo(inValue, 8);
                s.IOControl(IOControlCode.KeepAliveValues, inValue, null);
            }
            catch
            {
                // не удалось настроить keepalive — не критично
            }
        }
    }
}
