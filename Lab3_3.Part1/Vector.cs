using System;
using System.IO;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Lab3_3.Part1
{
    [Serializable]
    public class Vector : ISerializable
    {
        public string Color { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        
        public Vector()
        {
            Color = "Black";
        }

        public Vector(string color, double x, double y, double z)
        {
            Color = color;
            X = x;
            Y = y;
            Z = z;
        }

        
        protected Vector(SerializationInfo info, StreamingContext context)
        {
            Color = info.GetString(nameof(Color));
            X = info.GetDouble(nameof(X));
            Y = info.GetDouble(nameof(Y));
            Z = info.GetDouble(nameof(Z));
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue(nameof(Color), Color);
            info.AddValue(nameof(X), X);
            info.AddValue(nameof(Y), Y);
            info.AddValue(nameof(Z), Z);
        }

        public double GetLength() => Math.Sqrt(X * X + Y * Y + Z * Z);

       
        public void ExtendByLength(double delta)
        {
            double currentLength = GetLength();
            if (currentLength == 0)
            {
                X += delta;
                return;
            }
            double scale = (currentLength + delta) / currentLength;
            X *= scale;
            Y *= scale;
            Z *= scale;
        }

        public override string ToString()
        {
            return $"Vector [Колір: {Color}, Координати: ({X:F2}; {Y:F2}; {Z:F2}), Довжина: {GetLength():F2}]";
        }
    }
}