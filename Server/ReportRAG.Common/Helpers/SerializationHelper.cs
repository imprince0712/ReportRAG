using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ReportRAG.Common.Helpers
{
    public static class SerializationHelper
    {
        private static readonly JsonSerializerOptions DefaultOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public static string ToJson<T>(T obj)
        {
            return JsonSerializer.Serialize(obj, DefaultOptions);
        }

        public static T? FromJson<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json, DefaultOptions);
        }

        public static async Task<string> ToJsonAsync<T>(T obj)
        {
            await using var stream = new MemoryStream();
            await JsonSerializer.SerializeAsync(stream, obj, DefaultOptions);
            stream.Position = 0;
            using var reader = new StreamReader(stream);
            return await reader.ReadToEndAsync();
        }

        public static async Task<T?> FromJsonAsync<T>(Stream stream)
        {
            return await JsonSerializer.DeserializeAsync<T>(stream, DefaultOptions);
        }
    }
}
