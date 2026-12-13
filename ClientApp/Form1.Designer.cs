namespace ClientApp
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.grpConnection = new System.Windows.Forms.GroupBox();
            this.lblHost = new System.Windows.Forms.Label();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpMetrics = new System.Windows.Forms.GroupBox();
            this.lblCpuTitle = new System.Windows.Forms.Label();
            this.lblCpu = new System.Windows.Forms.Label();
            this.lblRamTitle = new System.Windows.Forms.Label();
            this.lblRam = new System.Windows.Forms.Label();
            this.lblClientsTitle = new System.Windows.Forms.Label();
            this.lblClientsOn = new System.Windows.Forms.Label();
            this.grpSend = new System.Windows.Forms.GroupBox();
            this.lblMsg = new System.Windows.Forms.Label();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.timerPing = new System.Windows.Forms.Timer(this.components);
            this.grpConnection.SuspendLayout();
            this.grpMetrics.SuspendLayout();
            this.grpSend.SuspendLayout();
            this.SuspendLayout();
            //
            // grpConnection
            //
            this.grpConnection.Controls.Add(this.lblHost);
            this.grpConnection.Controls.Add(this.txtHost);
            this.grpConnection.Controls.Add(this.lblPort);
            this.grpConnection.Controls.Add(this.txtPort);
            this.grpConnection.Controls.Add(this.btnConnect);
            this.grpConnection.Controls.Add(this.btnDisconnect);
            this.grpConnection.Controls.Add(this.lblStatus);
            this.grpConnection.Location = new System.Drawing.Point(12, 12);
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Size = new System.Drawing.Size(760, 70);
            this.grpConnection.TabIndex = 0;
            this.grpConnection.Text = "Подключение";
            //
            // lblHost
            //
            this.lblHost.AutoSize = true;
            this.lblHost.Location = new System.Drawing.Point(15, 32);
            this.lblHost.Name = "lblHost";
            this.lblHost.Size = new System.Drawing.Size(55, 15);
            this.lblHost.TabIndex = 0;
            this.lblHost.Text = "Сервер:";
            //
            // txtHost
            //
            this.txtHost.Location = new System.Drawing.Point(75, 29);
            this.txtHost.Name = "txtHost";
            this.txtHost.Size = new System.Drawing.Size(150, 23);
            this.txtHost.TabIndex = 1;
            this.txtHost.Text = "127.0.0.1";
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(240, 32);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(38, 15);
            this.lblPort.TabIndex = 2;
            this.lblPort.Text = "Порт:";
            //
            // txtPort
            //
            this.txtPort.Location = new System.Drawing.Point(282, 29);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(70, 23);
            this.txtPort.TabIndex = 3;
            this.txtPort.Text = "9000";
            //
            // btnConnect
            //
            this.btnConnect.Location = new System.Drawing.Point(380, 26);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(135, 30);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "Подключиться";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            //
            // btnDisconnect
            //
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Location = new System.Drawing.Point(525, 26);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(135, 30);
            this.btnDisconnect.TabIndex = 5;
            this.btnDisconnect.Text = "Отключиться";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Location = new System.Drawing.Point(672, 32);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(85, 15);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Не подключен";
            //
            // grpMetrics
            //
            this.grpMetrics.Controls.Add(this.lblCpuTitle);
            this.grpMetrics.Controls.Add(this.lblCpu);
            this.grpMetrics.Controls.Add(this.lblRamTitle);
            this.grpMetrics.Controls.Add(this.lblRam);
            this.grpMetrics.Controls.Add(this.lblClientsTitle);
            this.grpMetrics.Controls.Add(this.lblClientsOn);
            this.grpMetrics.Location = new System.Drawing.Point(12, 90);
            this.grpMetrics.Name = "grpMetrics";
            this.grpMetrics.Size = new System.Drawing.Size(760, 60);
            this.grpMetrics.TabIndex = 1;
            this.grpMetrics.Text = "Показатели сервера";
            //
            // lblCpuTitle
            //
            this.lblCpuTitle.AutoSize = true;
            this.lblCpuTitle.Location = new System.Drawing.Point(20, 28);
            this.lblCpuTitle.Name = "lblCpuTitle";
            this.lblCpuTitle.Size = new System.Drawing.Size(95, 15);
            this.lblCpuTitle.TabIndex = 0;
            this.lblCpuTitle.Text = "Загрузка ЦП:";
            //
            // lblCpu
            //
            this.lblCpu.AutoSize = true;
            this.lblCpu.Location = new System.Drawing.Point(120, 28);
            this.lblCpu.Name = "lblCpu";
            this.lblCpu.Size = new System.Drawing.Size(20, 15);
            this.lblCpu.TabIndex = 1;
            this.lblCpu.Text = "—";
            //
            // lblRamTitle
            //
            this.lblRamTitle.AutoSize = true;
            this.lblRamTitle.Location = new System.Drawing.Point(250, 28);
            this.lblRamTitle.Name = "lblRamTitle";
            this.lblRamTitle.Size = new System.Drawing.Size(150, 15);
            this.lblRamTitle.TabIndex = 2;
            this.lblRamTitle.Text = "ОЗУ (занято / всего):";
            //
            // lblRam
            //
            this.lblRam.AutoSize = true;
            this.lblRam.Location = new System.Drawing.Point(405, 28);
            this.lblRam.Name = "lblRam";
            this.lblRam.Size = new System.Drawing.Size(20, 15);
            this.lblRam.TabIndex = 3;
            this.lblRam.Text = "—";
            //
            // lblClientsTitle
            //
            this.lblClientsTitle.AutoSize = true;
            this.lblClientsTitle.Location = new System.Drawing.Point(630, 28);
            this.lblClientsTitle.Name = "lblClientsTitle";
            this.lblClientsTitle.Size = new System.Drawing.Size(70, 15);
            this.lblClientsTitle.TabIndex = 4;
            this.lblClientsTitle.Text = "Клиентов:";
            //
            // lblClientsOn
            //
            this.lblClientsOn.AutoSize = true;
            this.lblClientsOn.Location = new System.Drawing.Point(702, 28);
            this.lblClientsOn.Name = "lblClientsOn";
            this.lblClientsOn.Size = new System.Drawing.Size(13, 15);
            this.lblClientsOn.TabIndex = 5;
            this.lblClientsOn.Text = "0";
            //
            // grpSend
            //
            this.grpSend.Controls.Add(this.lblMsg);
            this.grpSend.Controls.Add(this.txtMessage);
            this.grpSend.Controls.Add(this.btnSend);
            this.grpSend.Enabled = false;
            this.grpSend.Location = new System.Drawing.Point(12, 160);
            this.grpSend.Name = "grpSend";
            this.grpSend.Size = new System.Drawing.Size(760, 100);
            this.grpSend.TabIndex = 2;
            this.grpSend.Text = "Отправка сообщения";
            //
            // lblMsg
            //
            this.lblMsg.AutoSize = true;
            this.lblMsg.Location = new System.Drawing.Point(15, 28);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(130, 15);
            this.lblMsg.TabIndex = 0;
            this.lblMsg.Text = "Текст для сервера:";
            //
            // txtMessage
            //
            this.txtMessage.Location = new System.Drawing.Point(15, 50);
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(600, 23);
            this.txtMessage.TabIndex = 1;
            //
            // btnSend
            //
            this.btnSend.Location = new System.Drawing.Point(625, 48);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(120, 28);
            this.btnSend.TabIndex = 2;
            this.btnSend.Text = "Отправить";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            //
            // txtLog
            //
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | (System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right))));
            this.txtLog.Location = new System.Drawing.Point(12, 270);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(760, 269);
            this.txtLog.TabIndex = 3;
            //
            // timerPing
            //
            this.timerPing.Enabled = true;
            this.timerPing.Interval = 5000;
            this.timerPing.Tick += new System.EventHandler(this.timerPing_Tick);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 551);
            this.Controls.Add(this.grpConnection);
            this.Controls.Add(this.grpMetrics);
            this.Controls.Add(this.grpSend);
            this.Controls.Add(this.txtLog);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Клиент";
            this.grpConnection.ResumeLayout(false);
            this.grpConnection.PerformLayout();
            this.grpMetrics.ResumeLayout(false);
            this.grpMetrics.PerformLayout();
            this.grpSend.ResumeLayout(false);
            this.grpSend.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpConnection;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.GroupBox grpMetrics;
        private System.Windows.Forms.Label lblCpuTitle;
        private System.Windows.Forms.Label lblCpu;
        private System.Windows.Forms.Label lblRamTitle;
        private System.Windows.Forms.Label lblRam;
        private System.Windows.Forms.Label lblClientsTitle;
        private System.Windows.Forms.Label lblClientsOn;
        private System.Windows.Forms.GroupBox grpSend;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Timer timerPing;
    }
}
