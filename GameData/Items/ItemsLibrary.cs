
using System.Collections.Frozen;

namespace Shared.GameData.Items;

public static class ItemsLibrary
{
    
    private static readonly FrozenDictionary<ItemId, ItemData> _idToData = FrozenDictionary<ItemId, ItemData>.Empty;

    static ItemsLibrary()
    {
        
        ItemData woodenCrown = new ItemData
        {
            Id = ItemId.WoodenCrown, Cost = 60f, Modifiers = new StatModifier[]
            {
                new StatModifier
                {
                    Value = 20f, Action = ItemStatAction.Increase, Stat = StatType.Health
                },
                new StatModifier
                {
                    Value = 1.0f, Action = ItemStatAction.Increase, Stat = StatType.HealthRegen
                }
            },
            Name = "Wooden Crown",Description = "Gives more survivability.",
            SubCategory = ItemSubCategory.Stats, GlobalCategory = ItemGlobalCategory.Basics
        };
        ItemData honorKnife = new ItemData
        {
            Id = ItemId.HonorKnife, Cost = 120f, Modifiers = new StatModifier[]
            {
                new StatModifier
                {
                    Value = 9, Action = ItemStatAction.Increase, Stat = StatType.Damage
                }
            },
            Name = "Honor Knife", Description = "Increase your strength.", 
            GlobalCategory = ItemGlobalCategory.Basics, SubCategory = ItemSubCategory.Stats
        };
        ItemData gloves = new ItemData
        {
            Id = ItemId.Gloves, Cost = 85f, Modifiers = new StatModifier[]
            {
                new StatModifier
                {
                    Value = 20, Action = ItemStatAction.Increase, Stat = StatType.AttackSpeed
                }
            },
            Name = "Gloves", GlobalCategory = ItemGlobalCategory.Basics, SubCategory = ItemSubCategory.Lane,
            Description = "This gloves help you to commit your attack faster, but no one knows how."
        };
        ItemData helmet = new ItemData
        {
            Id = ItemId.IronHelmet, Cost = 135f, Modifiers = new StatModifier[]
            {
                new StatModifier
                {
                    Value = 4f, Action = ItemStatAction.Increase, Stat = StatType.Armor
                }
            },
            Name = "Iron Helmet", GlobalCategory = ItemGlobalCategory.Basics, SubCategory = ItemSubCategory.Stats,
            Description = "Old helmet used by unknown sky warrior. Why did he abandoned his equipment? Did he alive?"
        };
        ItemData agilityStar = new ItemData
        {
            Id = ItemId.AgilityStar, Cost = 305f, Modifiers = new StatModifier[]
            {
                new StatModifier
                {
                    Value = 20f, Action = ItemStatAction.Increase, Stat = StatType.Damage
                },
                new StatModifier
                {
                    Value = 35f, Action = ItemStatAction.Increase, Stat = StatType.AttackSpeed
                },
                new StatModifier
                {
                    Value = 2f, Action = ItemStatAction.Increase, Stat = StatType.MoveSpeed
                }

            },
            Name = "Agility Star", GlobalCategory = ItemGlobalCategory.Basics, SubCategory = ItemSubCategory.Stats,
            Description = "Star that fall from the sky. She's gives you so much strength.."
        };

        var dict = new Dictionary<ItemId, ItemData>();
        
        dict[ItemId.WoodenCrown] = woodenCrown;
        dict[ItemId.HonorKnife] = honorKnife;
        dict[ItemId.Gloves] = gloves;
        dict[ItemId.IronHelmet] = helmet;
        dict[ItemId.AgilityStar] = agilityStar;

        _idToData = dict.ToFrozenDictionary();

    }

    public static bool TryGetItem(ItemId item, out ItemData data) => _idToData.TryGetValue(item, out data);
    public static IReadOnlyCollection<ItemData> All => _idToData.Values;

}