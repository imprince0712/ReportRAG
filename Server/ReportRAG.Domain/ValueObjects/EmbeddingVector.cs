using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Domain.ValueObjects
{
    public class EmbeddingVector
    {
        public float[] values { get; set; } = Array.Empty<float>();
        public int Dimension => values.Length;
        public string Model { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

        public double CosineSimilarity(EmbeddingVector other)
        {
            if(values.Length != other.values.Length)
            {
                throw new ArgumentException("Vectors must be of the same dimension to calculate cosine similarity.");
            }
            double dotProduct = 0;
            double magnitude1 = 0;
            double magnitude2 = 0;
            for (int i = 0; i < values.Length; i++)
            {
                dotProduct += values[i]*other.values[i];
                magnitude1 += values[i]*values[i];
                magnitude2 += other.values[i]*other.values[i];
            }
            if(magnitude1 == 0 || magnitude2 == 0)
            {
                return 0;
            }
            return dotProduct/Math.Sqrt(magnitude1)*Math.Sqrt(magnitude2);
        }
    }
}
