using System.Collections.Generic;
using System.IO;

namespace Lab3_3.DAL
{
    public class EntityContext<T> where T : class
    {
        private readonly string _filePath;
        private readonly IDataProvider<T> _provider;

        public EntityContext(string filePath, IDataProvider<T> provider)
        {
            _filePath = filePath;
            _provider = provider;
        }

        public void CreateOrUpdateAll(List<T> entities)
        {
            _provider.Serialize(_filePath, entities);
        }

        public List<T> ReadAll()
        {
            if (!File.Exists(_filePath))
                return new List<T>();

            return _provider.Deserialize(_filePath);
        }

        public bool DeleteDatabaseFile()
        {
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
                return true;
            }
            return false;
        }

        public bool FileExists() => File.Exists(_filePath);
    }
}