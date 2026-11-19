
namespace Shared.GameData.Items;


public enum ItemGlobalCategory : byte
{
    
    Basics = 0,
    Accumulated = 1

}
public enum ItemSubCategory : byte
{
    
    Stats = 0,
    Expendables = 1,
    Lane = 2

}
public struct ItemData
{
    
    public required ItemId Id {get; init;}
    public required StatModifier[] Modifiers {get; init;}
    public required float Cost {get; init;}
    public required string Name {get; init;} 
    public required ItemGlobalCategory GlobalCategory {get; init;}
    public required ItemSubCategory SubCategory {get; init;}
    public required string Description {get; init;}

}