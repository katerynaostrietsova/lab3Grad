using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;
using lab3Graduates.Models;

namespace lab3Graduates.Services
{
    public static class JsonService
    {
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
        };

        public static async Task<List<Graduate>> LoadFromJsonAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                return new List<Graduate>();
            }

            try
            {
                var json = await File.ReadAllTextAsync(filePath);

                if (string.IsNullOrWhiteSpace(json))
                    return new List<Graduate>();

                var graduates = JsonSerializer.Deserialize<List<Graduate>>(json, _options);

                return graduates ?? new List<Graduate>();
            }
            catch (JsonException)
            {
                return new List<Graduate>();
            }
            catch (Exception)
            {
                return new List<Graduate>();
            }
        }

        public static async Task SaveToJsonAsync(string filePath, List<Graduate> graduates)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));

            graduates ??= new List<Graduate>();

            var json = JsonSerializer.Serialize(graduates, _options);

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(filePath, json);
        }
    }
}
