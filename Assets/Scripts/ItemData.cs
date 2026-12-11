using UnityEngine;

public enum ItemType
{
    Consumable,
    Weapon,
    Armor,
    Pants,
    Necklace,
    Ring
}

[CreateAssetMenu(menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string displayName;
    public Sprite icon;
    public ItemType type;
}