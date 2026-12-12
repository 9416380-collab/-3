using System;
using System.Collections.Generic;
using System.Text;


namespace Lab3_3.BLL
{
    public class VectorModel
    {
        public string Id { get; set; }
        public string Color { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public VectorModel(string id, string color, double x, double y, double z)
        {
            if (string.IsNullOrWhiteSpace(color))
                throw new VectorDomainException("Колір лінії вектора не може бути порожнім.");

            Id = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString("N").Substring(0, 6) : id;
            Color = color;
            X = x;
            Y = y;
            Z = z;
        }

       
        public double CalculateLength()
        {
            return Math.Sqrt(X * X + Y * Y + Z * Z);
        }

        
        public void IncreaseBySegment(double segmentLength)
        {
            double currentLen = CalculateLength();
            if (currentLen + segmentLength < 0)
                throw new VectorDomainException("Неможливо зменшити довжину вектора нижче нуля.");

            if (currentLen == 0)
            {
                X = segmentLength;
                return;
            }

            double factor = (currentLen + segmentLength) / currentLen;
            X *= factor;
            Y *= factor;
            Z *= factor;
        }
    }
}