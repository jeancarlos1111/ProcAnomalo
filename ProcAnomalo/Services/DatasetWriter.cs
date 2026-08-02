using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProcAnomalo.Models;

namespace ProcAnomalo.Services
{
    public static class DatasetWriter
    {
        private static string FilePath => Path.Combine(Application.StartupPath, "procanomalo_dataset.csv");
        private static readonly object _fileLock = new();

        public static void EnsureHeaders()
        {
            if (File.Exists(FilePath))
            {
                return;
            }

            lock (_fileLock)
            {
                if (!File.Exists(FilePath))
                {
                    File.WriteAllText(FilePath, "Timestamp,ProcessName,Pid,CpuUsagePercent,MemoryUsageMB,HandleCount,ThreadCount\n");
                }
            }
        }

        public static async Task AppendSnapshotAsync(List<ProcessAnomaly> snapshot)
        {
            EnsureHeaders();

            var sb = new StringBuilder();
            string timestamp = DateTime.UtcNow.ToString("O");

            foreach (var p in snapshot)
            {
                sb.AppendLine($"{timestamp},{EscapeCsv(p.ProcessName)},{p.Pid},{p.Cpu.ToString(System.Globalization.CultureInfo.InvariantCulture)},{p.Memory.ToString(System.Globalization.CultureInfo.InvariantCulture)},{p.Handles},{p.Threads}");
            }

            string content = sb.ToString();

            await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    File.AppendAllText(FilePath, content);
                }
            });
        }

        public static List<ProcessData> ReadDataset()
        {
            var data = new List<ProcessData>();
            if (!File.Exists(FilePath)) return data;

            try
            {
                var lines = File.ReadAllLines(FilePath);
                // Skip header (i=1)
                for (int i = 1; i < lines.Length; i++)
                {
                    var line = lines[i];
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split(',');
                    if (parts.Length >= 7)
                    {
                        if (float.TryParse(parts[3], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float cpu) &&
                            float.TryParse(parts[4], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float mem) &&
                            float.TryParse(parts[5], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float handles) &&
                            float.TryParse(parts[6], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float threads))
                        {
                            data.Add(new ProcessData
                            {
                                CpuUsagePercent = cpu,
                                MemoryUsageMB = mem,
                                HandleCount = handles,
                                ThreadCount = threads
                            });
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Ignore read errors, return whatever we managed to parse
            }

            return data;
        }

        private static string EscapeCsv(string field)
        {
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }
    }
}
