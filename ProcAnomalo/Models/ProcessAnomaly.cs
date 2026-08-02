namespace ProcAnomalo.Models
{
    public class ProcessAnomaly
    {
        public string ProcessName { get; set; } = string.Empty;
        public int Pid { get; set; }
        public float Cpu { get; set; }
        public float Memory { get; set; }
        public int Handles { get; set; }
        public int Threads { get; set; }
        public bool IsAnomaly { get; set; }
        public float AnomalyScore { get; set; }
    }
}
