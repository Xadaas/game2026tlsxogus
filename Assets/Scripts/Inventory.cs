using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform itemList;
    [SerializeField] private TMP_Text rowPrefab;

    private readonly Dictionary<string, Stack> items = new();

    private sealed class Stack
    {
        public int Count;
        public TMP_Text Row;
    }

    private void Awake()
    {
        panel.SetActive(false);
    }

    public void Toggle()
    {
        panel.SetActive(!panel.activeSelf);
    }

    public void Close()
    {
        panel.SetActive(false);
    }

    public void AddItem(string itemId, string displayName, int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
        {
            return;
        }

        if (!items.TryGetValue(itemId, out Stack stack))
        {
            stack = new Stack
            {
                Row = Instantiate(rowPrefab, itemList)
            };
            items.Add(itemId, stack);
        }

        stack.Count += amount;
        stack.Row.text = $"{displayName} × {stack.Count}";
    }

    public void AddTestPotion()
    {
        AddItem("health_potion", "회복 물약");
    }
}