using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NEXORA.Data.Lib.ServerCore
{
    internal class NoxoraLib
    {
        public static string getOptionKeyValue(string option, string path)
        {
            string baseDir = AppContext.BaseDirectory;
            string searchPath = Path.Combine(baseDir, "Data", "options.json");

            if (!string.IsNullOrWhiteSpace(path))
            {
                searchPath = path;
            }

            Dictionary<string, string> jsonFile = JsonSerializer.Deserialize<Dictionary<string, string>>(
                File.ReadAllText(searchPath))!;

            if (jsonFile.TryGetValue(option, out string value))
            {
                return value;
            }
            else
            {
                return "inv";
            }
        }

        public static bool rewriteOptionKeyValue(string writeTo, string path, string option)
        {
            string baseDir = AppContext.BaseDirectory;
            string searchPath = Path.Combine(baseDir, "Data", "options.json");

            if (!string.IsNullOrWhiteSpace(path))
            {
                searchPath = path;
            }

            Dictionary<string, string> jsonFile = JsonSerializer.Deserialize<Dictionary<string, string>>(
                File.ReadAllText(searchPath))!;

            if (jsonFile.TryGetValue(option, out _))
            {
                jsonFile[writeTo] = option;
                File.WriteAllText(searchPath, JsonSerializer.Serialize(jsonFile, new JsonSerializerOptions { WriteIndented = true }));
                return true;
            }
            return false;
        }

        public static void createOptionKey(string name, string value, string path)
        {
            string baseDir = AppContext.BaseDirectory;
            string searchPath = Path.Combine(baseDir, "Data", "options.json");

            if (!string.IsNullOrWhiteSpace(path))
            {
                searchPath = path;
            }

            Dictionary<string, string> jsonFile = JsonSerializer.Deserialize<Dictionary<string, string>>(
                File.ReadAllText(searchPath))!;

            jsonFile.Add(name, value);
        }

        public static void deleteOptionKey(string keyName, string path)
        {
            string baseDir = AppContext.BaseDirectory;
            string searchPath = Path.Combine(baseDir, "Data", "options.json");

            if (!string.IsNullOrWhiteSpace(path))
            {
                searchPath = path;
            }

            Dictionary<string, string> jsonFile = JsonSerializer.Deserialize<Dictionary<string, string>>(
                File.ReadAllText(searchPath))!;

            jsonFile.Remove(keyName);
            File.WriteAllText(searchPath, JsonSerializer.Serialize(jsonFile, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}