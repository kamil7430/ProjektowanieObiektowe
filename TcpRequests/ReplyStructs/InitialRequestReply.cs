using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.TcpRequests.ReplyStructs;

public class InitialRequestReply
{
    [JsonInclude]
    public int Id { get; }

    [JsonConstructor]
    public InitialRequestReply(int Id)
    {
        this.Id = Id;
    }
}