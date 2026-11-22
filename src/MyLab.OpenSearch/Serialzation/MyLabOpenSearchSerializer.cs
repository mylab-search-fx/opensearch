using OpenSearch.Net;
using System.Text.Json;

namespace MyLab.OpenSearch.Serialzation;

class MyLabOpenSearchSerializer(JsonSerializerOptions customOptions) : IOpenSearchSerializer
{
    public object Deserialize(Type type, Stream stream)
        => JsonSerializer.Deserialize(stream, type, customOptions)!;

    public T Deserialize<T>(Stream stream)
        => JsonSerializer.Deserialize<T>(stream, customOptions)!;

    public Task<object> DeserializeAsync(Type type, Stream stream, CancellationToken cancellationToken)
        => JsonSerializer.DeserializeAsync(stream, type, customOptions, cancellationToken).AsTask()!;

    public Task<T> DeserializeAsync<T>(Stream stream, CancellationToken cancellationToken)
        => JsonSerializer.DeserializeAsync<T>(stream, customOptions, cancellationToken).AsTask()!;

    public void Serialize<T>(T data, Stream stream, SerializationFormatting formatting)
        => JsonSerializer.Serialize(stream, data, typeof(T), customOptions);

    public Task SerializeAsync<T>(T data, Stream stream, SerializationFormatting formatting,
        CancellationToken cancellationToken)
        => JsonSerializer.SerializeAsync(stream, data, typeof(T), customOptions, cancellationToken);
}