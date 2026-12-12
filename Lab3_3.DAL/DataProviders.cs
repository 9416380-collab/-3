using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace Lab3_3.DAL
{
    public interface IDataProvider<T>
    {
        void Serialize(string filePath, List<T> data);
        List<T> Deserialize(string filePath);
    }

    public class JsonDataProvider<T> : IDataProvider<T>
    {
        public void Serialize(string filePath, List<T> data)
        {
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json, Encoding.UTF8);
        }

        public List<T> Deserialize(string filePath)
        {
            if (!File.Exists(filePath)) return new List<T>();
            string json = File.ReadAllText(filePath, Encoding.UTF8);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
    }

    public class XmlDataProvider<T> : IDataProvider<T>
    {
        public void Serialize(string filePath, List<T> data)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<T>));
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                serializer.Serialize(fs, data);
            }
        }

        public List<T> Deserialize(string filePath)
        {
            if (!File.Exists(filePath)) return new List<T>();
            XmlSerializer serializer = new XmlSerializer(typeof(List<T>));
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                return (List<T>)serializer.Deserialize(fs) ?? new List<T>();
            }
        }
    }

    
    public class BinaryVectorProvider : IDataProvider<VectorEntity>
    {
        public void Serialize(string filePath, List<VectorEntity> data)
        {
            using (BinaryWriter writer = new BinaryWriter(File.Open(filePath, FileMode.Create), Encoding.UTF8))
            {
                writer.Write(data.Count);
                foreach (var item in data)
                {
                    writer.Write(item.Id ?? "");
                    writer.Write(item.Color ?? "");
                    writer.Write(item.X);
                    writer.Write(item.Y);
                    writer.Write(item.Z);
                }
            }
        }

        public List<VectorEntity> Deserialize(string filePath)
        {
            List<VectorEntity> result = new List<VectorEntity>();
            if (!File.Exists(filePath)) return result;

            using (BinaryReader reader = new BinaryReader(File.Open(filePath, FileMode.Open), Encoding.UTF8))
            {
                int count = reader.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    result.Add(new VectorEntity(
                        reader.ReadString(),
                        reader.ReadString(),
                        reader.ReadDouble(),
                        reader.ReadDouble(),
                        reader.ReadDouble()
                    ));
                }
            }
            return result;
        }
    }

 
    public class CustomVectorProvider : IDataProvider<VectorEntity>
    {
        public void Serialize(string filePath, List<VectorEntity> data)
        {
            using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                foreach (var v in data)
                {
                    sw.WriteLine(string.Join(";",
                        v.Id,
                        v.Color,
                        v.X.ToString(CultureInfo.InvariantCulture),
                        v.Y.ToString(CultureInfo.InvariantCulture),
                        v.Z.ToString(CultureInfo.InvariantCulture)));
                }
            }
        }

        public List<VectorEntity> Deserialize(string filePath)
        {
            List<VectorEntity> result = new List<VectorEntity>();
            if (!File.Exists(filePath)) return result;

            foreach (var line in File.ReadAllLines(filePath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                result.Add(new VectorEntity(
                    p[0],
                    p[1],
                    double.Parse(p[2], CultureInfo.InvariantCulture),
                    double.Parse(p[3], CultureInfo.InvariantCulture),
                    double.Parse(p[4], CultureInfo.InvariantCulture)
                ));
            }
            return result;
        }
    }
}