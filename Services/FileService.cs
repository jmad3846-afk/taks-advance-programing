using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using wherer_house_managment_system.Interfaces;
using System.Text.Json;


namespace wherer_house_managment_system.Services
{
    public class FileService : IFileHandler
    {
        private string _dataDir = "Data";

        public FileService()
        {
            if (!Directory.Exists(_dataDir)) Directory.CreateDirectory(_dataDir);
        }

        public void Save<T>(List<T> data, string fileName)
        {
            // Regex to check file extension (.json)
            if (!Regex.IsMatch(fileName, @"\.json$"))
                throw new Exception("File must be a .json file");

            string fullPath = Path.Combine(_dataDir, fileName);
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(fullPath, json);
        }

        public List<T> Load<T>(string fileName)
        {
            string fullPath = Path.Combine(_dataDir, fileName);
            if (!File.Exists(fullPath)) return new List<T>();

            string json = File.ReadAllText(fullPath);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
    }
}
