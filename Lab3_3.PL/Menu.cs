using Lab3_3.BLL;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Lab3_3.PL
{
    public static class Menu
    {
        private static readonly EntityService _service = new EntityService();

        public static void MainMenu()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            ConfigureFileDialog();

            while (true)
            {
                Console.WriteLine("\n================ ГОЛОВНЕ МЕНЮ (3-Tier) ================");
                Console.WriteLine("1. Вивести інформацію про всі вектори");
                Console.WriteLine("2. Додати новий вектор");
                Console.WriteLine("3. Збільшити вектор на заданий відрізок");
                Console.WriteLine("4. Пошук вектора за ID");
                Console.WriteLine("5. Пошук векторів за кольором");
                Console.WriteLine("6. Видалити вектор за ID");
                Console.WriteLine("7. Змінити тип серіалізації та ім'я файлу");
                Console.WriteLine("8. Видалити файл бази даних");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть пункт: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1": ShowAll(); break;
                        case "2": AddVector(); break;
                        case "3": ExtendVector(); break;
                        case "4": SearchById(); break;
                        case "5": SearchByColor(); break;
                        case "6": DeleteVector(); break;
                        case "7": ConfigureFileDialog(); break;
                        case "8": DeleteFile(); break;
                        case "0": return;
                        default: Console.WriteLine("Невідома команда."); break;
                    }
                }
                
                catch (VectorDomainException ex)
                {
                    Console.WriteLine($"[Помилка бізнес-логіки]: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка вводу]: Очікувалося числове значення.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Системна помилка]: {ex.Message}");
                }
            }
        }

        private static void ConfigureFileDialog()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("--- Налаштування файлу збереження ---");
                    Console.WriteLine("Оберіть формат серіалізації: 1 - JSON, 2 - XML, 3 - Binary, 4 - Custom");
                    Console.Write("Ваш вибір: ");
                    int fmtChoice = int.Parse(Console.ReadLine() ?? "1");

                    if (!Enum.IsDefined(typeof(SerializationFormat), fmtChoice))
                    {
                        Console.WriteLine("Невірний формат. Спробуйте ще раз.");
                        continue;
                    }

                    SerializationFormat format = (SerializationFormat)fmtChoice;

                    Console.Write("Введіть ім'я файлу (без розширення, напр. vectors_db): ");
                    string fileName = Console.ReadLine()?.Trim();
                    if (string.IsNullOrWhiteSpace(fileName)) fileName = "vectors_db";

                    string ext = format switch
                    {
                        SerializationFormat.Json => ".json",
                        SerializationFormat.Xml => ".xml",
                        SerializationFormat.Binary => ".bin",
                        SerializationFormat.Custom => ".txt",
                        _ => ".dat"
                    };

                    string fullPath = fileName.EndsWith(ext) ? fileName : fileName + ext;
                    _service.ConfigureStorage(fullPath, format);
                    Console.WriteLine($"Активний файл: {fullPath} (Формат: {format})");
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка налаштування: {ex.Message}");
                }
            }
        }

        private static void ShowAll()
        {
            List<VectorDto> list = _service.GetAll().Select(ToDto).ToList();
            if (list.Count == 0)
            {
                Console.WriteLine("Список векторів порожній.");
                return;
            }

            foreach (var dto in list)
                Console.WriteLine(dto.GetInfo());
        }

        private static void AddVector()
        {
            Console.Write("ID вектора (Enter для автогенерації): ");
            string id = Console.ReadLine()?.Trim();

            Console.Write("Колір лінії: ");
            string color = Console.ReadLine()?.Trim();

            double x = ReadDouble("Координата X: ");
            double y = ReadDouble("Координата Y: ");
            double z = ReadDouble("Координата Z: ");

            VectorModel model = new VectorModel(id, color, x, y, z);
            _service.Add(model);
            Console.WriteLine($"Вектор додано! Обчислена довжина: {model.CalculateLength():F2}");
        }

        private static void ExtendVector()
        {
            Console.Write("Введіть ID вектора: ");
            string id = Console.ReadLine()?.Trim();
            double delta = ReadDouble("На скільки збільшити довжину вектора: ");

            VectorModel updated = _service.ExtendVector(id, delta);
            Console.WriteLine("Вектор оновлено:");
            Console.WriteLine(ToDto(updated).GetInfo());
        }

        private static void SearchById()
        {
            Console.Write("Введіть ID: ");
            string id = Console.ReadLine()?.Trim();
            VectorDto dto = ToDto(_service.FindById(id));
            Console.WriteLine(dto.GetInfo());
        }

        private static void SearchByColor()
        {
            Console.Write("Введіть колір: ");
            string color = Console.ReadLine()?.Trim();
            var list = _service.FindByColor(color).Select(ToDto).ToList();

            if (list.Count == 0)
            {
                Console.WriteLine("Векторів такого кольору не знайдено.");
                return;
            }

            foreach (var dto in list)
                Console.WriteLine(dto.GetInfo());
        }

        private static void DeleteVector()
        {
            Console.Write("Введіть ID для видалення: ");
            string id = Console.ReadLine()?.Trim();
            _service.Delete(id);
            Console.WriteLine("Вектор видалено.");
        }

        private static void DeleteFile()
        {
            bool deleted = _service.DeleteStorageFile();
            Console.WriteLine(deleted ? "Файл бази даних видалено." : "Файл ще не створено.");
        }

        private static double ReadDouble(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Replace(',', '.');
            return double.Parse(input ?? "", CultureInfo.InvariantCulture);
        }

        private static VectorDto ToDto(VectorModel m) => new VectorDto
        {
            Id = m.Id,
            Color = m.Color,
            X = m.X,
            Y = m.Y,
            Z = m.Z,
            Length = m.CalculateLength()
        };
    }
}