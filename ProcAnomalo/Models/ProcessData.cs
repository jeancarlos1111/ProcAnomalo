using Microsoft.ML.Data;

namespace ProcAnomalo.Models
{
    public class ProcessData
    {
        [LoadColumn(0)]
        [ColumnName("CpuUsagePercent")]
        public float CpuUsagePercent { get; set; }

        [LoadColumn(1)]
        [ColumnName("MemoryUsageMB")]
        public float MemoryUsageMB { get; set; }

        [LoadColumn(2)]
        [ColumnName("HandleCount")]
        public float HandleCount { get; set; }

        [LoadColumn(3)]
        [ColumnName("ThreadCount")]
        public float ThreadCount { get; set; }
    }
}
