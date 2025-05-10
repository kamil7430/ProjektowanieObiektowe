using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.TcpRequests;

public struct ClientRequest
{
    [JsonInclude]
    public ClientRequestType Type;

    public ClientRequest(ClientRequestType type)
    {
        Type = type;
    }
}