namespace ProcAnomalo
{
    partial class FormMain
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

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgvProcesses = new DataGridView();
            ProcessName = new DataGridViewTextBoxColumn();
            Pid = new DataGridViewTextBoxColumn();
            Cpu = new DataGridViewTextBoxColumn();
            Memory = new DataGridViewTextBoxColumn();
            Handles = new DataGridViewTextBoxColumn();
            Threads = new DataGridViewTextBoxColumn();
            IsAnomaly = new DataGridViewTextBoxColumn();
            AnomalyScore = new DataGridViewTextBoxColumn();
            lblAnomalies = new Label();
            lblStatus = new Label();
            lblUptime = new Label();
            btnReTrain = new Button();
            pbTraining = new ProgressBar();
            toolTip1 = new ToolTip(components);
            tbThreshold = new TrackBar();
            lblThreshold = new Label();
            panelTop = new Panel();
            panelBottom = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvProcesses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbThreshold).BeginInit();
            panelTop.SuspendLayout();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProcesses
            // 
            dgvProcesses.AllowUserToAddRows = false;
            dgvProcesses.AllowUserToDeleteRows = false;
            dgvProcesses.AllowUserToResizeRows = false;
            dgvProcesses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProcesses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProcesses.Columns.AddRange(new DataGridViewColumn[] { ProcessName, Pid, Cpu, Memory, Handles, Threads, IsAnomaly, AnomalyScore });
            dgvProcesses.Dock = DockStyle.Fill;
            dgvProcesses.Location = new Point(0, 60);
            dgvProcesses.Name = "dgvProcesses";
            dgvProcesses.ReadOnly = true;
            dgvProcesses.RowHeadersVisible = false;
            dgvProcesses.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvProcesses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProcesses.Size = new Size(984, 461);
            dgvProcesses.TabIndex = 0;
            dgvProcesses.CellFormatting += dgvProcesses_CellFormatting;
            dgvProcesses.CellMouseEnter += dgvProcesses_CellMouseEnter;
            dgvProcesses.ColumnHeaderMouseClick += dgvProcesses_ColumnHeaderMouseClick;
            // 
            // ProcessName
            // 
            ProcessName.DataPropertyName = "ProcessName";
            ProcessName.HeaderText = "Proceso";
            ProcessName.Name = "ProcessName";
            ProcessName.ReadOnly = true;
            // 
            // Pid
            // 
            Pid.DataPropertyName = "Pid";
            Pid.HeaderText = "PID";
            Pid.Name = "Pid";
            Pid.ReadOnly = true;
            // 
            // Cpu
            // 
            Cpu.DataPropertyName = "Cpu";
            Cpu.HeaderText = "CPU (%)";
            Cpu.Name = "Cpu";
            Cpu.ReadOnly = true;
            // 
            // Memory
            // 
            Memory.DataPropertyName = "Memory";
            Memory.HeaderText = "RAM (MB)";
            Memory.Name = "Memory";
            Memory.ReadOnly = true;
            // 
            // Handles
            // 
            Handles.DataPropertyName = "Handles";
            Handles.HeaderText = "Handles";
            Handles.Name = "Handles";
            Handles.ReadOnly = true;
            // 
            // Threads
            // 
            Threads.DataPropertyName = "Threads";
            Threads.HeaderText = "Hilos";
            Threads.Name = "Threads";
            Threads.ReadOnly = true;
            // 
            // IsAnomaly
            // 
            IsAnomaly.DataPropertyName = "IsAnomaly";
            IsAnomaly.HeaderText = "Anomalía";
            IsAnomaly.Name = "IsAnomaly";
            IsAnomaly.ReadOnly = true;
            // 
            // AnomalyScore
            // 
            AnomalyScore.DataPropertyName = "AnomalyScore";
            AnomalyScore.HeaderText = "Score";
            AnomalyScore.Name = "AnomalyScore";
            AnomalyScore.ReadOnly = true;
            // 
            // lblAnomalies
            // 
            lblAnomalies.AutoSize = true;
            lblAnomalies.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAnomalies.Location = new Point(12, 12);
            lblAnomalies.Name = "lblAnomalies";
            lblAnomalies.Size = new Size(79, 15);
            lblAnomalies.TabIndex = 1;
            lblAnomalies.Text = "Anomalías: 0";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 20);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(65, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Iniciando...";
            // 
            // lblUptime
            // 
            lblUptime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUptime.AutoSize = true;
            lblUptime.Location = new Point(810, 20);
            lblUptime.Name = "lblUptime";
            lblUptime.Size = new Size(130, 15);
            lblUptime.TabIndex = 3;
            lblUptime.Text = "Tiempo activo: 00:00:00";
            lblUptime.TextAlign = ContentAlignment.TopRight;
            // 
            // btnReTrain
            // 
            btnReTrain.Location = new Point(130, 16);
            btnReTrain.Name = "btnReTrain";
            btnReTrain.Size = new Size(89, 23);
            btnReTrain.TabIndex = 4;
            btnReTrain.Text = "Reentrenar";
            btnReTrain.UseVisualStyleBackColor = true;
            btnReTrain.Click += btnReTrain_Click;
            // 
            // pbTraining
            // 
            pbTraining.Location = new Point(235, 16);
            pbTraining.Name = "pbTraining";
            pbTraining.Size = new Size(150, 23);
            pbTraining.Style = ProgressBarStyle.Marquee;
            pbTraining.TabIndex = 5;
            pbTraining.Visible = false;
            // 
            // tbThreshold
            // 
            tbThreshold.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            tbThreshold.AutoSize = false;
            tbThreshold.Location = new Point(780, 8);
            tbThreshold.Maximum = 100;
            tbThreshold.Name = "tbThreshold";
            tbThreshold.Size = new Size(150, 26);
            tbThreshold.TabIndex = 6;
            tbThreshold.TickStyle = TickStyle.None;
            tbThreshold.Value = 50;
            tbThreshold.Scroll += tbThreshold_Scroll;
            // 
            // lblThreshold
            // 
            lblThreshold.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblThreshold.AutoSize = true;
            lblThreshold.Location = new Point(680, 12);
            lblThreshold.Name = "lblThreshold";
            lblThreshold.Size = new Size(89, 15);
            lblThreshold.TabIndex = 7;
            lblThreshold.Text = "Threshold: 0.50";
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblStatus);
            panelTop.Controls.Add(lblUptime);
            panelTop.Controls.Add(btnReTrain);
            panelTop.Controls.Add(pbTraining);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(984, 60);
            panelTop.TabIndex = 8;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(lblAnomalies);
            panelBottom.Controls.Add(lblThreshold);
            panelBottom.Controls.Add(tbThreshold);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 521);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(984, 40);
            panelBottom.TabIndex = 9;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(dgvProcesses);
            Controls.Add(panelTop);
            Controls.Add(panelBottom);
            Name = "FormMain";
            Text = "ProcAnomalo - Monitor de Procesos con ML.NET";
            FormClosing += FormMain_FormClosing;
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProcesses).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbThreshold).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ResumeLayout(false);
        }

        private DataGridView dgvProcesses;
        private Label lblAnomalies;
        private Label lblStatus;
        private Label lblUptime;
        private Button btnReTrain;
        private ProgressBar pbTraining;
        private ToolTip toolTip1;
        private TrackBar tbThreshold;
        private Label lblThreshold;
        private Panel panelTop;
        private Panel panelBottom;
        private DataGridViewTextBoxColumn ProcessName;
        private DataGridViewTextBoxColumn Pid;
        private DataGridViewTextBoxColumn Cpu;
        private DataGridViewTextBoxColumn Memory;
        private DataGridViewTextBoxColumn Handles;
        private DataGridViewTextBoxColumn Threads;
        private DataGridViewTextBoxColumn IsAnomaly;
        private DataGridViewTextBoxColumn AnomalyScore;
    }
}
