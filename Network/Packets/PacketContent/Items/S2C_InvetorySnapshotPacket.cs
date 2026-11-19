
using System.Buffers.Binary;
using Shared.GameData.Items;

namespace Shared.Packets.PacketContent.Items;

public struct S2C_InvetorySnapshotPacket
{
    
    public ItemId[] ItemSlots;
    public const int MAX_SLOTS = 6;

    public int Serialize(Span<byte> buffer)
    {
        
        int offset = 0;

        for(int i = 0; i < MAX_SLOTS; i++)
        {
            
            ushort id = (ushort)((ItemSlots != null && i < ItemSlots.Length) ? ItemSlots[i] : ItemId.None);

            BinaryPrimitives.WriteUInt16LittleEndian(buffer[offset..], id);
            offset += 2;

        }

        return offset;

    }

    public void Deserialize(ReadOnlySpan<byte> buffer)
    {
        
        ItemSlots = new ItemId[MAX_SLOTS];
        int offset = 0;

        for(int i = 0; i < MAX_SLOTS; i++)
        {
            
            ItemSlots[i] = (ItemId)BinaryPrimitives.ReadUInt16LittleEndian(buffer[offset..]);
            offset += 2;

        }

    }

}