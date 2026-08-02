using Microsoft.ML.Data;

namespace ProcAnomalo.Models
{
    public class AnomalyPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool PredictedLabel { get; set; }

        [ColumnName("Score")]
        public float Score { get; set; }
    }
}
