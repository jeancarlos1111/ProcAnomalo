using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProcAnomalo.Models;
using ProcAnomalo.Services;

namespace ProcAnomalo
{
    public partial class FormMain : Form
    {
        private List<ProcessAnomaly> _cache = new();
        private readonly object _cacheLock = new();
        private CancellationTokenSource _cts = new();
        private readonly System.Windows.Forms.Timer _uiTimer;
        private DateTime _startTime;
        private string _sortColumn = "Cpu";
        private bool _sortAscending = false;
        private NotifyIcon _notifyIcon;
        private ContextMenuStrip _trayMenu;
        private bool _isExiting = false;

        public FormMain()
        {
            InitializeComponent();
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            DoubleBuffered = true;
            
            // Enable double buffering for DataGridView via reflection
            typeof(DataGridView).InvokeMember("DoubleBuffered", 
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, 
                null, dgvProcesses, new object[] { true });

            _uiTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _uiTimer.Tick += UiTimer_Tick;

            _trayMenu = new ContextMenuStrip();
            _trayMenu.Items.Add("Abrir Interfaz", null, (s, e) => { this.Show(); this.WindowState = FormWindowState.Normal; });
            _trayMenu.Items.Add("Entrenar modelo ahora", null, async (s, e) => { await ReTrainModelAsync(); });
            _trayMenu.Items.Add("Salir completamente", null, (s, e) => { _isExiting = true; Application.Exit(); });

            _notifyIcon = new NotifyIcon
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath),
                ContextMenuStrip = _trayMenu,
                Text = "ProcAnomalo - Monitor de Procesos",
                Visible = true
            };
            _notifyIcon.DoubleClick += (s, e) => { this.Show(); this.WindowState = FormWindowState.Normal; };
        }

        private async void FormMain_Load(object sender, EventArgs e)
        {
            _startTime = DateTime.Now;
            tbThreshold.Value = (int)(AnomalyDetector.Instance.Threshold * 100);
            lblThreshold.Text = $"Threshold: {AnomalyDetector.Instance.Threshold:F2}";
            
            foreach (DataGridViewColumn col in dgvProcesses.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.Programmatic;
            }
            
            if (AnomalyDetector.Instance.TryLoadModel())
            {
                lblStatus.Text = "Monitorizando...";
                _uiTimer.Start();
                _ = Task.Run(() => MonitorLoopAsync(_cts.Token));
            }
            else
            {
                await InitializeDetectorAsync();
            }
        }

        private async Task InitializeDetectorAsync()
        {
            lblStatus.Text = "Entrenando modelo...";
            btnReTrain.Enabled = false;
            pbTraining.Visible = true;
            dgvProcesses.Enabled = false;

            var samples = new List<ProcessData>();
            
            // Collect samples for 3 seconds (6 iterations x 500ms)
            for (int i = 0; i < 6; i++)
            {
                var snapshot = AnomalyDetector.Instance.CaptureSnapshot();
                foreach (var item in snapshot)
                {
                    samples.Add(new ProcessData
                    {
                        CpuUsagePercent = item.Cpu,
                        MemoryUsageMB = item.Memory,
                        HandleCount = item.Handles,
                        ThreadCount = item.Threads
                    });
                }
                await Task.Delay(500);
            }

            // Read historical dataset and combine
            var historicalSamples = DatasetWriter.ReadDataset();
            samples.AddRange(historicalSamples);

            // Train model
            await Task.Run(() => AnomalyDetector.Instance.Train(samples));

            lblStatus.Text = "Monitorizando...";
            btnReTrain.Enabled = true;
            pbTraining.Visible = false;
            dgvProcesses.Enabled = true;

            _uiTimer.Start();
            _ = Task.Run(() => MonitorLoopAsync(_cts.Token));
        }

        private async Task MonitorLoopAsync(CancellationToken token)
        {
            Random random = new Random();
            int nextSnapshotCountdown = random.Next(10, 61) * 1000;
            int cycleTime = 2000; // 2 seconds

            while (!token.IsCancellationRequested)
            {
                var snapshot = AnomalyDetector.Instance.CaptureSnapshot();
                var sortedSnapshot = SortSnapshot(snapshot);
                lock (_cacheLock)
                {
                    _cache = sortedSnapshot;
                }

                nextSnapshotCountdown -= cycleTime;
                if (nextSnapshotCountdown <= 0)
                {
                    _ = DatasetWriter.AppendSnapshotAsync(snapshot);
                    nextSnapshotCountdown = random.Next(10, 61) * 1000;
                }

                await Task.Delay(cycleTime, token);
            }
        }

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            List<ProcessAnomaly> currentSnapshot;
            lock (_cacheLock)
            {
                currentSnapshot = _cache;
            }

            if (currentSnapshot.Count > 0)
            {
                dgvProcesses.DataSource = currentSnapshot;
                int anomaliesCount = currentSnapshot.Count(p => p.IsAnomaly);
                lblAnomalies.Text = $"Anomalías: {anomaliesCount}";
                lblAnomalies.ForeColor = anomaliesCount > 0 ? Color.Red : Color.Black;
            }

            var uptime = DateTime.Now - _startTime;
            lblUptime.Text = $"Tiempo activo: {uptime.Hours:D2}:{uptime.Minutes:D2}:{uptime.Seconds:D2}";
        }

        private void dgvProcesses_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvProcesses.Rows.Count)
            {
                if (dgvProcesses.Rows[e.RowIndex].DataBoundItem is ProcessAnomaly anomaly)
                {
                    if (anomaly.IsAnomaly)
                    {
                        e.CellStyle.BackColor = Color.FromArgb(255, 204, 204);
                        e.CellStyle.ForeColor = Color.DarkRed;
                        e.CellStyle.Font = new Font(e.CellStyle.Font ?? dgvProcesses.Font, FontStyle.Bold);
                    }
                }
            }
        }

        private void dgvProcesses_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.RowIndex < dgvProcesses.Rows.Count)
            {
                if (dgvProcesses.Rows[e.RowIndex].DataBoundItem is ProcessAnomaly anomaly && anomaly.IsAnomaly)
                {
                    toolTip1.SetToolTip(dgvProcesses, $"Score de Anomalía: {anomaly.AnomalyScore:F6}");
                }
                else
                {
                    toolTip1.SetToolTip(dgvProcesses, string.Empty);
                }
            }
        }

        private async void btnReTrain_Click(object sender, EventArgs e)
        {
            await ReTrainModelAsync();
        }

        private async Task ReTrainModelAsync()
        {
            _uiTimer.Stop();
            _cts.Cancel();
            _cts = new CancellationTokenSource();
            
            await InitializeDetectorAsync();
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_isExiting)
            {
                e.Cancel = true;
                this.Hide();
                _notifyIcon.ShowBalloonTip(3000, "ProcAnomalo", "La aplicación sigue recolectando datos en segundo plano.", ToolTipIcon.Info);
            }
            else
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
                _cts.Cancel();
                _uiTimer.Stop();
            }
        }

        private void tbThreshold_Scroll(object sender, EventArgs e)
        {
            double newThreshold = tbThreshold.Value / 100.0;
            AnomalyDetector.Instance.Threshold = newThreshold;
            lblThreshold.Text = $"Threshold: {newThreshold:F2}";
        }

        private List<ProcessAnomaly> SortSnapshot(List<ProcessAnomaly> list)
        {
            var prop = typeof(ProcessAnomaly).GetProperty(_sortColumn);
            if (prop == null) return list;

            if (_sortAscending)
                return list.OrderBy(x => prop.GetValue(x)).ToList();
            else
                return list.OrderByDescending(x => prop.GetValue(x)).ToList();
        }

        private void dgvProcesses_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var column = dgvProcesses.Columns[e.ColumnIndex];
            if (string.IsNullOrEmpty(column.DataPropertyName)) return;

            if (_sortColumn == column.DataPropertyName)
            {
                _sortAscending = !_sortAscending;
            }
            else
            {
                _sortColumn = column.DataPropertyName;
                _sortAscending = false; // Descending by default for metrics
            }

            foreach (DataGridViewColumn col in dgvProcesses.Columns)
            {
                col.HeaderCell.SortGlyphDirection = SortOrder.None;
            }
            column.HeaderCell.SortGlyphDirection = _sortAscending ? SortOrder.Ascending : SortOrder.Descending;

            lock (_cacheLock)
            {
                _cache = SortSnapshot(_cache);
            }
            UiTimer_Tick(null, EventArgs.Empty);
        }
    }
}
