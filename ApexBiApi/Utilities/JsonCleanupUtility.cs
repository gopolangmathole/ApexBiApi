using System.Text.Json;
using System.Text.RegularExpressions;

namespace ApexBiApi.Utilities
{
    public static class JsonCleanupUtility
    {
        public static string CleanupJson(string jsonString)
        {
            if (string.IsNullOrWhiteSpace(jsonString))
                return jsonString;

            var cleaned = jsonString;

            cleaned = Regex.Replace(cleaned, @",{2,}", ",");

            cleaned = Regex.Replace(cleaned, @",\s*(\]|\})", "$1");

            cleaned = Regex.Replace(cleaned, @"(\{|\[)\s*,", "$1");

            cleaned = Regex.Replace(cleaned, @",\s*(\]|\})", "$1");

            cleaned = Regex.Replace(cleaned, @"\s+", " ");

            cleaned = cleaned.Trim();

            return cleaned;
        }

        public static bool TryCleanAndParse<T>(string jsonString, out T? result) where T : class
        {
            result = null;

            try
            {
                result = JsonSerializer.Deserialize<T>(jsonString, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return true;
            }
            catch (JsonException)
            {
                try
                {
                    var cleaned = CleanupJson(jsonString);
                    result = JsonSerializer.Deserialize<T>(cleaned, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return true;
                }
                catch
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
