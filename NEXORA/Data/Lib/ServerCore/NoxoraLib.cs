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

            string updatedJson = JsonSerializer.Serialize(jsonFile, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(searchPath, updatedJson);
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

        public static bool getWantedInput(string input, string[] wantedInput, out string output)
        {
            foreach (string inpt in wantedInput)
            {
                if (inpt == input)
                {
                    output = input;
                    return true;
                }
            }
            output = null;
            return false;
        }

        public static int getNumberFromInput (int rangeMin, int rangeMax, bool endless)
        {
            if (rangeMin > rangeMax)
            {
                throw new ArgumentException("Minimal range cant be bigger than maximal range. getWantedInput exception");
            }

            string beforeConv;
            int convInput;

            if (endless)
            {
                while (true)
                {
                    beforeConv = getInputPrivate(endless);

                    if (int.TryParse(beforeConv, out convInput) && convInput >= rangeMin && convInput <= rangeMax)
                    {
                        return convInput;
                    }
                }
            }
            beforeConv = getInputPrivate(endless);

            if (int.TryParse(beforeConv, out convInput) && convInput >= rangeMin && convInput <= rangeMax)
            {
                return convInput;
            }

            throw new ArgumentOutOfRangeException($"Input must be an integer between {rangeMin} and {rangeMax}.");
        }

        private static string getInputPrivate(bool endless)
        {
            string input;
            if (endless)
            {
                while (true)
                {
                    input = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(input))
                    {
                        break;
                    }
                }
            }
            else
            {
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ArgumentException("Input is empty, null or whitespace. getInput exception");
                }
            }
            return input;
        }
    }
}