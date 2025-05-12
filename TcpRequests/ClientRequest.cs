using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.TcpRequests;

public struct ClientRequest
{
    [JsonInclude]
    public ClientRequestType Type;
    [JsonInclude]
    public object?[]? Arguments;

    [JsonConstructor]
    public ClientRequest(ClientRequestType Type, object?[]? Arguments = null)
    {
        this.Type = Type;
        this.Arguments = Arguments;
    }
}