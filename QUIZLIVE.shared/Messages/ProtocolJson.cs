
using System.Text.Json;

namespace QUIZLIVE.shared.Messages
{
    public static class ProtocolJson
    {
        public static readonly JsonSerializerOptions Options =
            new(JsonSerializerDefaults.Web);

        public static string Serialize<T>(T value)
        {
            return JsonSerializer.Serialize(value, Options);
        }

        public static T? Deserialize<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json, Options);
        }

        public static JsonElement ToElement<T>(T value)
        {
            return JsonSerializer.SerializeToElement(value, Options);
        }

        public static T? ReadData<T>(JsonElement data)
        {
            return data.Deserialize<T>(Options);
        }
    }
}
