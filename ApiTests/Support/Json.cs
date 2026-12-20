using System.Text.Json;

namespace ApiTests.Support;

public static class Json
{
    public static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static T Parse<T>(string content) => JsonSerializer.Deserialize<T>(content, Options);
}
