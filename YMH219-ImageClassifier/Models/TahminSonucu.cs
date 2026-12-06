using System;
using Microsoft.ML.Data;

namespace YMH219_ImageClassifier.Models
{
    public class TahminSonucu
    {
        [ColumnName("PredictedLabel")]
        public string TahminEdilenEtiket { get; set; } = string.Empty;

        [ColumnName("Score")]
        public float[] Skorlar { get; set; } = Array.Empty<float>();
    }
}
