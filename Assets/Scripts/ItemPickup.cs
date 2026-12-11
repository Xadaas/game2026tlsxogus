using UnityEngine;

public sealed class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemData item;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Inventory inventory = other.GetComponentInParent<Inventory>();
        if (inventory != null && inventory.TryAddItem(item))
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
