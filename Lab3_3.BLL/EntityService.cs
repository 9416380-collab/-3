
using System;
using System.Collections.Generic;
using System.Linq;
using Lab3_3.DAL;

namespace Lab3_3.BLL
{
    public enum SerializationFormat
    {
        Json = 1,
        Xml = 2,
        Binary = 3,
        Custom = 4
    }

    public class EntityService
    {
        private EntityContext<VectorEntity> _context;

        
        public void ConfigureStorage(string filePath, SerializationFormat format)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new VectorDomainException("Шлях до файлу не може бути порожнім.");

            IDataProvider<VectorEntity> provider = format switch
            {
                SerializationFormat.Json => new JsonDataProvider<VectorEntity>(),
                SerializationFormat.Xml => new XmlDataProvider<VectorEntity>(),
                SerializationFormat.Binary => new BinaryVectorProvider(),
                SerializationFormat.Custom => new CustomVectorProvider(),
                _ => throw new VectorDomainException("Непідтримуваний формат серіалізації.")
            };

            _context = new EntityContext<VectorEntity>(filePath, provider);
        }

        private void EnsureConfigured()
        {
            if (_context == null)
                throw new VectorDomainException("Сховище даних ще не налаштоване.");
        }

        public List<VectorModel> GetAll()
        {
            EnsureConfigured();
            return _context.ReadAll().Select(MapToModel).ToList();
        }

        public void Add(VectorModel model)
        {
            EnsureConfigured();
            var entities = _context.ReadAll();

            if (entities.Any(e => e.Id.Equals(model.Id, StringComparison.OrdinalIgnoreCase)))
                throw new VectorDomainException($"Вектор із ID '{model.Id}' вже існує.");

            entities.Add(MapToEntity(model));
            _context.CreateOrUpdateAll(entities);
        }

        public void Delete(string id)
        {
            EnsureConfigured();
            var entities = _context.ReadAll();
            int removed = entities.RemoveAll(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

            if (removed == 0)
                throw new VectorDomainException($"Вектор із ID '{id}' не знайдено для видалення.");

            _context.CreateOrUpdateAll(entities);
        }

        public VectorModel FindById(string id)
        {
            EnsureConfigured();
            var entity = _context.ReadAll()
                .FirstOrDefault(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

            if (entity == null)
                throw new VectorDomainException($"Вектор із ID '{id}' не знайдено.");

            return MapToModel(entity);
        }

        public List<VectorModel> FindByColor(string color)
        {
            EnsureConfigured();
            return _context.ReadAll()
                .Where(e => e.Color.Equals(color, StringComparison.OrdinalIgnoreCase))
                .Select(MapToModel)
                .ToList();
        }

        
        public VectorModel ExtendVector(string id, double segmentLength)
        {
            EnsureConfigured();
            var entities = _context.ReadAll();
            var target = entities.FirstOrDefault(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

            if (target == null)
                throw new VectorDomainException($"Вектор із ID '{id}' не знайдено.");

            VectorModel model = MapToModel(target);
            model.IncreaseBySegment(segmentLength);

            target.X = model.X;
            target.Y = model.Y;
            target.Z = model.Z;

            _context.CreateOrUpdateAll(entities);
            return model;
        }

        public bool DeleteStorageFile()
        {
            EnsureConfigured();
            return _context.DeleteDatabaseFile();
        }

        
        private static VectorModel MapToModel(VectorEntity e) =>
            new VectorModel(e.Id, e.Color, e.X, e.Y, e.Z);

        private static VectorEntity MapToEntity(VectorModel m) =>
            new VectorEntity(m.Id, m.Color, m.X, m.Y, m.Z);
    }
}