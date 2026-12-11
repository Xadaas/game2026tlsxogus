using UnityEngine;

[RequireComponent(typeof(Health))]
public sealed class PlayerStats : MonoBehaviour
{
    [SerializeField, Min(0)] private int baseDamage = 10;
    [SerializeField, Min(0.1f)] private float baseAttacksPerSecond = 2f;

    private int equipmentDamage;
    private float equipmentAttacksPerSecond;

    public Health Health { get; private set; }
    public int Damage => Mathf.Max(0, baseDamage + equipmentDamage);
    public float AttacksPerSecond =>
        Mathf.Max(0.1f, baseAttacksPerSecond + equipmentAttacksPerSecond);

    private void Awake()
    {
        Health = GetComponent<Health>();
    }

    public void SetEquipmentBonuses(int damage, float attacksPerSecond, int maxHealth)
    {
        equipmentDamage = damage;
        equipmentAttacksPerSecond = attacksPerSecond;
        Health.SetEquipmentMaxHealthBonus(maxHealth);
    }
}
