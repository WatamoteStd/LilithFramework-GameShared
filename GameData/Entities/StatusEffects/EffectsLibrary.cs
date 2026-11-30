
using System.Collections.Frozen;

namespace Shared.GameData.Entities.StatusEffects;

public static class EffectsLibrary
{
    
    private static readonly FrozenDictionary<StatusEffectId, StatusEffectData> _idToEffect = FrozenDictionary<StatusEffectId, StatusEffectData>.Empty;

    static EffectsLibrary()
    {
        
        var dic = new Dictionary<StatusEffectId, StatusEffectData>();

        StatusEffectData stat = new StatusEffectData
        {
            Type = Property.StatusEffectType.StatModify, Id = StatusEffectId.Angry, Modifier = new Items.StatModifier
            {
                Stat = Items.StatType.Damage, Action = Items.ItemStatAction.Multiply, Value = 2.5f
            },
            Time = 10, StackType = Property.StatusEffectStackType.Refresh, IsPersistant = false
        };

        dic[StatusEffectId.Angry] = stat;

        _idToEffect = dic.ToFrozenDictionary();

    }

    public static bool TryGetEffect(StatusEffectId effect, out StatusEffectData data) => _idToEffect.TryGetValue(effect, out data);

}