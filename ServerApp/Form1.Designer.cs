namespace ServerApp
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
            this.grpControl = new System.Windows.Forms.GroupBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.grpMetrics = new System.Windows.Forms.GroupBox();
            this.lblCpuTitle = new System.Windows.Forms.Label();
            this.lblCpu = new System.Windows.Forms.Label();
            this.lblRamTitle = new System.Windows.Forms.Label();
            this.lblRam = new System.Windows.Forms.Label();
            this.lblClientsTitle = new System.Windows.Forms.Label();
            this.lblClientsOn = new System.Windows.Forms.Label();
            this.lstClients = new System.Windows.Forms.ListView();
            this.colName = new System.Windows.Forms.ColumnHeader();
            this.colStatus = new System.Windows.Forms.ColumnHeader();
            this.colAddress = new System.Windows.Forms.ColumnHeader();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.grpControl.SuspendLayout();
            this.grpMetrics.SuspendLayout();
            this.SuspendLayout();
            //
            // grpControl
            //
            this.grpControl.Controls.Add(this.lblPort);
            this.grpControl.Controls.Add(this.txtPort);
            this.grpControl.Controls.Add(this.btnStart);
            this.grpControl.Location = new System.Drawing.Point(12, 12);
            this.grpControl.Name = "grpControl";
            this.grpControl.Size = new System.Drawing.Size(760, 70);
            this.grpControl.TabIndex = 0;
            this.grpControl.Text = "Управление";
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(20, 32);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(38, 15);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "Порт:";
            //
            // txtPort
            //
            this.txtPort.Location = new System.Drawing.Point(70, 29);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(80, 23);
            this.txtPort.TabIndex = 1;
            this.txtPort.Text = "9000";
            //
            // btnStart
            //
            this.btnStart.Location = new System.Drawing.Point(180, 26);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(170, 30);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Запустить сервер";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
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
            this.grpMetrics.Text = "Состояние сервера";
            //
            // lblCpuTitle
            //
            this.lblCpuTitle.AutoSize = true;
            this.lblCpuTitle.Location = new System.Drawing.Point(20, 28);
            this.lblCpuTitle.Name = "lblCpuTitle";
            this.lblCpuTitle.Size = new System.Drawing.Size(90, 15);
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
            this.lblRamTitle.Location = new System.Drawing.Point(260, 28);
            this.lblRamTitle.Name = "lblRamTitle";
            this.lblRamTitle.Size = new System.Drawing.Size(140, 15);
            this.lblRamTitle.TabIndex = 2;
            this.lblRamTitle.Text = "ОЗУ (занято / всего):";
            //
            // lblRam
            //
            this.lblRam.AutoSize = true;
            this.lblRam.Location = new System.Drawing.Point(408, 28);
            this.lblRam.Name = "lblRam";
            this.lblRam.Size = new System.Drawing.Size(20, 15);
            this.lblRam.TabIndex = 3;
            this.lblRam.Text = "—";
            //
            // lblClientsTitle
            //
            this.lblClientsTitle.AutoSize = true;
            this.lblClientsTitle.Location = new System.Drawing.Point(620, 28);
            this.lblClientsTitle.Name = "lblClientsTitle";
            this.lblClientsTitle.Size = new System.Drawing.Size(105, 15);
            this.lblClientsTitle.TabIndex = 4;
            this.lblClientsTitle.Text = "Клиентов онлайн:";
            //
            // lblClientsOn
            //
            this.lblClientsOn.AutoSize = true;
            this.lblClientsOn.Location = new System.Drawing.Point(728, 28);
            this.lblClientsOn.Name = "lblClientsOn";
            this.lblClientsOn.Size = new System.Drawing.Size(13, 15);
            this.lblClientsOn.TabIndex = 5;
            this.lblClientsOn.Text = "0";
            //
            // lstClients
            //
            this.lstClients.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstClients.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colName,
            this.colStatus,
            this.colAddress});
            this.lstClients.FullRowSelect = true;
            this.lstClients.GridLines = true;
            this.lstClients.Location = new System.Drawing.Point(12, 160);
            this.lstClients.Name = "lstClients";
            this.lstClients.Size = new System.Drawing.Size(760, 185);
            this.lstClients.TabIndex = 2;
            this.lstClients.UseCompatibleStateImageBehavior = false;
            this.lstClients.View = System.Windows.Forms.View.Details;
            //
            // colName
            //
            this.colName.Text = "Клиент";
            this.colName.Width = 200;
            //
            // colStatus
            //
            this.colStatus.Text = "Статус";
            this.colStatus.Width = 120;
            //
            // colAddress
            //
            this.colAddress.Text = "Адрес";
            this.colAddress.Width = 230;
            //
            // txtLog
            //
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.Location = new System.Drawing.Point(12, 355);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(760, 184);
            this.txtLog.TabIndex = 3;
            //
            // timer1
            //
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 551);
            this.Controls.Add(this.grpControl);
            this.Controls.Add(this.grpMetrics);
            this.Controls.Add(this.lstClients);
            this.Controls.Add(this.txtLog);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Сервер — мониторинг клиентов";
            this.grpControl.ResumeLayout(false);
            this.grpControl.PerformLayout();
            this.grpMetrics.ResumeLayout(false);
            this.grpMetrics.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpControl;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.GroupBox grpMetrics;
        private System.Windows.Forms.Label lblCpuTitle;
        private System.Windows.Forms.Label lblCpu;
        private System.Windows.Forms.Label lblRamTitle;
        private System.Windows.Forms.Label lblRam;
        private System.Windows.Forms.Label lblClientsTitle;
        private System.Windows.Forms.Label lblClientsOn;
        private System.Windows.Forms.ListView lstClients;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colAddress;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Timer timer1;
    }
}
