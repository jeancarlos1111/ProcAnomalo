using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Microsoft.ML;
using ProcAnomalo.Models;

namespace ProcAnomalo.Services
{
    public sealed class AnomalyDetector
    {
        private static readonly AnomalyDetector _instance = new();
        public static AnomalyDetector Instance => _instance;

        private readonly MLContext _mlContext;
        private ITransformer? _model;
        private PredictionEngine<ProcessData, AnomalyPrediction>? _predEngine;
        private readonly object _syncRoot = new();

        // Dictionary to store CPU time differential
        private readonly Dictionary<int, (DateTime time, TimeSpan cpu)> _cpuCache = new();

        public bool IsTrained => _model != null;
        public double Threshold { get; set; } = 0.5; // Default score threshold

        private AnomalyDetector()
        {
            _mlContext = new MLContext(seed: 0);
        }

        public void Train(IEnumerable<ProcessData> samples)
        {
            var dataView = _mlContext.Data.LoadFromEnumerable(samples);

            // Create pipeline
            var pipeline = _mlContext.Transforms.Concatenate("Features", 
                    nameof(ProcessData.CpuUsagePercent), 
                    nameof(ProcessData.MemoryUsageMB), 
                    nameof(ProcessData.HandleCount), 
                    nameof(ProcessData.ThreadCount))
                .Append(_mlContext.Transforms.NormalizeMeanVariance("Features"))
                .Append(_mlContext.AnomalyDetection.Trainers.RandomizedPca(
                    featureColumnName: "Features", 
                    rank: 3, 
                    oversampling: 20));

            lock (_syncRoot)
            {
                _model = pipeline.Fit(dataView);
                _predEngine = _mlContext.Model.CreatePredictionEngine<ProcessData, AnomalyPrediction>(_model);
                
                // Save native ML.NET model
                try
                {
                    string modelPath = Path.Combine(Application.StartupPath, "model.zip");
                    _mlContext.Model.Save(_model, dataView.Schema, modelPath);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Could not save native model: {ex.Message}");
                }

                // Export to ONNX if possible
                try
                {
                    string onnxPath = Path.Combine(Application.StartupPath, "model.onnx");
                    using var stream = File.Create(onnxPath);
                    _mlContext.Model.ConvertToOnnx(_model, dataView, stream);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Could not export ONNX: {ex.Message}");
                }
            }
        }

        public bool TryLoadModel()
        {
            lock (_syncRoot)
            {
                string modelPath = Path.Combine(Application.StartupPath, "model.zip");
                if (File.Exists(modelPath))
                {
                    try
                    {
                        _model = _mlContext.Model.Load(modelPath, out var schema);
                        _predEngine = _mlContext.Model.CreatePredictionEngine<ProcessData, AnomalyPrediction>(_model);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error loading model: {ex.Message}");
                    }
                }
                return false;
            }
        }

        public AnomalyPrediction Predict(ProcessData data)
        {
            lock (_syncRoot)
            {
                if (_predEngine == null)
                    return new AnomalyPrediction { PredictedLabel = false, Score = 0f };

                var prediction = _predEngine.Predict(data);
                
                // Override PredictedLabel with custom threshold logic if score exists
                prediction.PredictedLabel = prediction.Score > Threshold;
                return prediction;
            }
        }

        public List<ProcessAnomaly> CaptureSnapshot()
        {
            var snapshot = new List<ProcessAnomaly>();
            var activePids = new HashSet<int>();
            int processorCount = Environment.ProcessorCount;

            var processes = Process.GetProcesses();

            foreach (var p in processes)
            {
                try
                {
                    if (p.Id < 100 || string.IsNullOrEmpty(p.ProcessName) || p.ProcessName.Equals("System", StringComparison.OrdinalIgnoreCase))
                    {
                        p.Dispose();
                        continue;
                    }

                    activePids.Add(p.Id);
                    var now = DateTime.UtcNow;
                    var cpuTime = p.TotalProcessorTime;
                    float cpuPercent = 0f;

                    if (_cpuCache.TryGetValue(p.Id, out var prev))
                    {
                        var elapsedMs = (now - prev.time).TotalMilliseconds;
                        if (elapsedMs > 0)
                        {
                            var cpuMs = (cpuTime - prev.cpu).TotalMilliseconds;
                            cpuPercent = (float)(cpuMs / (processorCount * elapsedMs) * 100);
                        }
                    }

                    _cpuCache[p.Id] = (now, cpuTime);

                    float memoryMb = p.WorkingSet64 / (1024f * 1024f);
                    float handles = p.HandleCount;
                    float threads = p.Threads.Count;

                    var data = new ProcessData
                    {
                        CpuUsagePercent = Math.Max(0, cpuPercent),
                        MemoryUsageMB = memoryMb,
                        HandleCount = handles,
                        ThreadCount = threads
                    };

                    var prediction = Predict(data);
                    float score = prediction.Score;

                    snapshot.Add(new ProcessAnomaly
                    {
                        ProcessName = p.ProcessName,
                        Pid = p.Id,
                        Cpu = (float)Math.Round(data.CpuUsagePercent, 2),
                        Memory = (float)Math.Round(memoryMb, 1),
                        Handles = (int)handles,
                        Threads = (int)threads,
                        IsAnomaly = prediction.PredictedLabel,
                        AnomalyScore = score
                    });
                }
                catch
                {
                    // Ignore processes that exit or throw access denied during iteration
                }
                finally
                {
                    p.Dispose();
                }
            }

            // Cleanup stale PIDs
            var keysToRemove = _cpuCache.Keys.Where(k => !activePids.Contains(k)).ToList();
            foreach (var k in keysToRemove)
                _cpuCache.Remove(k);

            return snapshot.OrderByDescending(x => x.Cpu).ThenByDescending(x => x.Memory).ToList();
        }
    }
}
