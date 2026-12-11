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
public sealed class ItemData : ScriptableObject
{
    public string displayName;
    public Sprite icon;
    public ItemType type;

    [Header("Consumable")]
    [Min(0)] public int healAmount;

    [Header("Equipment bonuses")]
    public int damageBonus;
    public float attacksPerSecondBonus;
    public int maxHealthBonus;
}
