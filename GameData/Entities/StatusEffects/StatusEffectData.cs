
using Shared.GameData.Entities.StatusEffects.Property;
using Shared.GameData.Items;

namespace Shared.GameData.Entities.StatusEffects;

public struct  StatusEffectData
{
    
    public required StatusEffectId Id {get; init;}
    public required StatusEffectType Type {get; init;}
    public StatModifier Modifier {get; init;}
    public required float Time {get; init;}
    public required StatusEffectStackType StackType {get; init;}
    public required bool IsPersistant {get; init;}

}