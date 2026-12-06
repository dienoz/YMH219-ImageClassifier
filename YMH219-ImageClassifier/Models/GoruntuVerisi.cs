using Microsoft.ML.Data;

namespace YMH219_ImageClassifier.Models
{
    public class GoruntuVerisi
    {
        public string Etiket { get; set; } = string.Empty;

        [VectorType(1024)]
        public float[] Ozellikler { get; set; } = new float[1024];
    }
}
