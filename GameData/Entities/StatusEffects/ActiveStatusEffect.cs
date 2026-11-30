using Shared.GameData.Entities.StatusEffects;

namespace Shared.GameData.Entities.StatusEffects;
public class ActiveStatusEffect
{
    public StatusEffectData Data;
    public float Remaining;
    public ushort SourceId;

    public ActiveStatusEffect(StatusEffectData data, float time, ushort sourceId)
    {
        
        Data = data;
        Remaining = time;
        SourceId = sourceId;

    }

}