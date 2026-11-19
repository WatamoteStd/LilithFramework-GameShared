
namespace Shared.Packets.PacketContent.Items;

public struct C2S_ItemSwapRequestPacket
{
    
    public byte From;
    public byte To;

    public int Serialize(Span<byte> buffer)
    {
        
        buffer[0] = From;
        buffer[1] = To;

        return 2;

    }
    
    public void Deserialize(ReadOnlySpan<byte> buffer)
    {
        
        From = buffer[0];
        To = buffer[1];

    }

}