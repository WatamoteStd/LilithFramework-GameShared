
using System.Buffers.Binary;
using Shared.GameData.Items;

namespace Shared.Packets.PacketContent;

/// <summary>
/// Wallet change for one player. TotalGold is authoritative and always shown in
/// the HUD. Action says which way the purse moved, so the client knows that a
/// purchase must not throw coins on screen. SourceId is the entity that paid
/// (the dead creep for a kill reward, 0 for a shop purchase), which lets the
/// client start the coin burst at the right spot.
/// </summary>
public struct S2C_GoldUpdatePacket
{   
    
    public float TotalGold;
    public float DeltaGold;
    public ItemStatAction Action;
    public ushort SourceId;

    public const int Size = 11;

    public int Serialize(Span<byte> buffer)
    {
        int offset = 0;
        BinaryPrimitives.WriteSingleLittleEndian(buffer, TotalGold);
        offset += 4;
        BinaryPrimitives.WriteSingleLittleEndian(buffer[offset..], DeltaGold);
        offset += 4;
        buffer[offset] = (byte)Action;
        offset += 1;
        BinaryPrimitives.WriteUInt16LittleEndian(buffer[offset..], SourceId);
        offset += 2;
        return offset;
        
    }
    public void Deserialize(ReadOnlySpan<byte> buffer)
    {
        int offset = 0;
        TotalGold = BinaryPrimitives.ReadSingleLittleEndian(buffer);
        offset += 4;
        DeltaGold = BinaryPrimitives.ReadSingleLittleEndian(buffer[offset..]);
        offset += 4;
        Action = (ItemStatAction)buffer[offset];
        offset += 1;
        SourceId = BinaryPrimitives.ReadUInt16LittleEndian(buffer[offset..]);
    }
    
}
