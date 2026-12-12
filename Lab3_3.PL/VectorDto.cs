namespace Lab3_3.PL
{
    public class VectorDto
    {
        public string Id { get; set; }
        public string Color { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double Length { get; set; }

        public string GetInfo()
        {
            return $"[ID: {Id}] Колір: {Color} | Координати кінця: ({X:F2}; {Y:F2}; {Z:F2}) | Довжина: {Length:F2}";
        }
    }
}