using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.TcpRequests;

public struct ClientRequest
{
    [JsonInclude]
    public ClientRequestType Type;
    [JsonInclude]
    public int?[]? Arguments;

    [JsonConstructor]
    public ClientRequest(ClientRequestType Type, int?[]? Arguments = null)
    {
        this.Type = Type;
        this.Arguments = Arguments;
    }
}