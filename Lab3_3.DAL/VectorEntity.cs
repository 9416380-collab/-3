
using System;

namespace Lab3_3.DAL
{
    [Serializable]
    public class VectorEntity
    {
        public string Id { get; set; }
        public string Color { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public VectorEntity() { }

        public VectorEntity(string id, string color, double x, double y, double z)
        {
            Id = id;
            Color = color;
            X = x;
            Y = y;
            Z = z;
        }
    }
}