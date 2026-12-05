using XProtocol.Serializator;

namespace XProtocol;

public class XPacketCardPlayed
{
    [XField(1)]
    public int CardId;

    [XField(2)] 
    public int TargetId;
}