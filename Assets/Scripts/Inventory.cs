using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerStats))]
public sealed class Inventory : MonoBehaviour
{
    [Serializable]
    private sealed class SlotView
    {
        public Button button;
        public Image icon;
        public TMP_Text label;
    }

    private sealed class Entry
    {
        public ItemData item;
        public int count = 1;
    }

    [SerializeField] private GameObject panel;
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private SlotView[] slots;
    [SerializeField] private Image[] equipmentIcons;
    [SerializeField] private Slider healthBar;
    [SerializeField] private TMP_Text healthText;

    private readonly ItemData[] equipped = new ItemData[5];
    private Entry[] contents;
    private PlayerStats playerStats;
    private Health health;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        health = GetComponent<Health>();
        contents = new Entry[slots.Length];

        openButton.onClick.AddListener(Toggle);
        closeButton.onClick.AddListener(Close);

        for (int i = 0; i < slots.Length; i++)
        {
            int slotIndex = i;
            slots[i].button.onClick.AddListener(() => ActivateSlot(slotIndex));
        }

        Close();
        RefreshItems();
    }

    private void OnEnable() => health.Changed += RefreshHealth;

    private void Start() => RefreshHealth();

    private void OnDisable() => health.Changed -= RefreshHealth;

    public void Toggle()
    {
        panel.SetActive(!panel.activeSelf);
        RefreshHealth();
    }

    public void Close() => panel.SetActive(false);

    public bool TryAddItem(ItemData item)
    {
        if (item == null)
        {
            return false;
        }

        if (item.type == ItemType.Consumable)
        {
            foreach (Entry entry in contents)
            {
                if (entry != null && entry.item == item)
                {
                    entry.count++;
                    RefreshItems();
                    return true;
                }
            }
        }

        int emptySlot = Array.IndexOf(contents, null);
        if (emptySlot < 0)
        {
            return false;
        }

        contents[emptySlot] = new Entry { item = item };
        RefreshItems();
        return true;
    }

    private void ActivateSlot(int slotIndex)
    {
        Entry entry = contents[slotIndex];
        if (entry == null || !health.IsAlive)
        {
            return;
        }

        if (entry.item.type == ItemType.Consumable)
        {
            if (health.TryHeal(entry.item.healAmount))
            {
                entry.count--;
                if (entry.count == 0)
                {
                    contents[slotIndex] = null;
                }

                RefreshItems();
            }

            return;
        }

        int equipmentIndex = entry.item.type switch
        {
            ItemType.Weapon => 0,
            ItemType.Armor => 1,
            ItemType.Pants => 2,
            ItemType.Necklace => 3,
            ItemType.Ring => 4,
            _ => -1
        };

        if (equipmentIndex < 0)
        {
            return;
        }

        ItemData previousItem = equipped[equipmentIndex];
        equipped[equipmentIndex] = entry.item;
        contents[slotIndex] = previousItem != null ? new Entry { item = previousItem } : null;

        ApplyEquipmentBonuses();
        RefreshItems();
    }

    private void ApplyEquipmentBonuses()
    {
        int damage = 0;
        float attacksPerSecond = 0f;
        int maxHealth = 0;

        foreach (ItemData item in equipped)
        {
            if (item != null)
            {
                damage += item.damageBonus;
                attacksPerSecond += item.attacksPerSecondBonus;
                maxHealth += item.maxHealthBonus;
            }
        }

        playerStats.SetEquipmentBonuses(damage, attacksPerSecond, maxHealth);
    }

    private void RefreshItems()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            Entry entry = contents[i];
            SlotView view = slots[i];
            view.button.interactable = entry != null;
            SetIcon(view.icon, entry?.item);
            view.label.text = entry == null ? "" : entry.item.displayName;
            if (entry != null && entry.count > 1)
            {
                view.label.text += $" × {entry.count}";
            }
        }

        for (int i = 0; i < equipped.Length; i++)
        {
            SetIcon(equipmentIcons[i], equipped[i]);
        }
    }

    private void RefreshHealth()
    {
        if (healthBar != null && health.Maximum > 0)
        {
            healthBar.SetValueWithoutNotify(Mathf.Lerp(
                healthBar.minValue, healthBar.maxValue, (float)health.Current / health.Maximum));
        }

        if (healthText != null)
        {
            healthText.text = $"HP {health.Current} / {health.Maximum}";
        }
    }

    private static void SetIcon(Image image, ItemData item)
    {
        image.sprite = item != null ? item.icon : null;
        image.enabled = image.sprite != null;
    }
}
