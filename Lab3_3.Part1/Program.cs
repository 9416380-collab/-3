
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace Lab3_3.Part1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Vector[] vectorsArray = new Vector[]
            {
                new Vector("Червоний", 3, 4, 0),
                new Vector("Синій", 1, 2, 2),
                new Vector("Зелений", 6, 8, 0)
            };

            Console.WriteLine("=== ПОЧАТКОВИЙ МАСИВ ===");
            PrintCollection(vectorsArray);

            
            string binFile = "vectors.bin";
            SerializeBinary(binFile, vectorsArray);
            Vector[] fromBin = DeserializeBinary(binFile);
            Console.WriteLine("\n=== ПІСЛЯ БІНАРНОЇ ДЕСЕРІАЛІЗАЦІЇ (Масив) ===");
            PrintCollection(fromBin);

            
            string xmlFile = "vectors.xml";
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Vector[]));
            using (FileStream fs = new FileStream(xmlFile, FileMode.Create))
            {
                xmlSerializer.Serialize(fs, vectorsArray);
            }
            Vector[] fromXml;
            using (FileStream fs = new FileStream(xmlFile, FileMode.Open))
            {
                fromXml = (Vector[])xmlSerializer.Deserialize(fs);
            }
            Console.WriteLine("\n=== ПІСЛЯ XML ДЕСЕРІАЛІЗАЦІЇ (Масив) ===");
            PrintCollection(fromXml);

            
            string jsonFile = "vectors.json";
            string jsonString = JsonSerializer.Serialize(vectorsArray, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonFile, jsonString, Encoding.UTF8);
            Vector[] fromJson = JsonSerializer.Deserialize<Vector[]>(File.ReadAllText(jsonFile, Encoding.UTF8));
            Console.WriteLine("\n=== ПІСЛЯ JSON ДЕСЕРІАЛІЗАЦІЇ (Масив) ===");
            PrintCollection(fromJson);

            
            string customFile = "vectors.custom";
            SerializeCustom(customFile, vectorsArray);
            Vector[] fromCustom = DeserializeCustom(customFile);
            Console.WriteLine("\n=== ПІСЛЯ КОРИСТУВАЦЬКОЇ ДЕСЕРІАЛІЗАЦІЇ (Масив) ===");
            PrintCollection(fromCustom);

            
            List<Vector> vectorList = new List<Vector>(vectorsArray);
            vectorList.Add(new Vector("Жовтий", 0, 0, 5));

            string listJsonFile = "vectors_list.json";
            File.WriteAllText(listJsonFile, JsonSerializer.Serialize(vectorList, new JsonSerializerOptions { WriteIndented = true }));
            List<Vector> restoredList = JsonSerializer.Deserialize<List<Vector>>(File.ReadAllText(listJsonFile));

            Console.WriteLine("\n=== ДЕСЕРІАЛІЗАЦІЯ КОЛЕКЦІЇ List<Vector> ===");
            PrintCollection(restoredList);
            Console.WriteLine("Висновок: Колекція List<T> автоматично відновлює динамічний розмір без фіксованої довжини, на відміну від масиву T[].");
        }

        static void SerializeBinary(string path, Vector[] data)
        {
            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create), Encoding.UTF8))
            {
                writer.Write(data.Length);
                foreach (var v in data)
                {
                    writer.Write(v.Color ?? "");
                    writer.Write(v.X);
                    writer.Write(v.Y);
                    writer.Write(v.Z);
                }
            }
        }

        static Vector[] DeserializeBinary(string path)
        {
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open), Encoding.UTF8))
            {
                int count = reader.ReadInt32();
                Vector[] result = new Vector[count];
                for (int i = 0; i < count; i++)
                {
                    string color = reader.ReadString();
                    double x = reader.ReadDouble();
                    double y = reader.ReadDouble();
                    double z = reader.ReadDouble();
                    result[i] = new Vector(color, x, y, z);
                }
                return result;
            }
        }

        static void SerializeCustom(string path, Vector[] data)
        {
            using (StreamWriter sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                foreach (var v in data)
                {
                    sw.WriteLine($"Vector|{v.Color}|{v.X}|{v.Y}|{v.Z}");
                }
            }
        }

        static Vector[] DeserializeCustom(string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            Vector[] result = new Vector[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                result[i] = new Vector(
                    parts[1],
                    double.Parse(parts[2]),
                    double.Parse(parts[3]),
                    double.Parse(parts[4])
                );
            }
            return result;
        }

        static void PrintCollection(IEnumerable<Vector> items)
        {
            foreach (var item in items)
                Console.WriteLine("  " + item);
        }
    }
}