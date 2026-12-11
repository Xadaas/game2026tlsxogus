using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(TopDownPlayer), typeof(PlayerStats))]
public sealed class PlayerMeleeAttack : MonoBehaviour
{
    [SerializeField] private LayerMask targetLayers = Physics2D.AllLayers;
    [SerializeField] private Grid grid;

    private readonly HashSet<Health> hitTargets = new();
    private TopDownPlayer player;
    private PlayerStats stats;
    private double nextAttackTime;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        player = GetComponent<TopDownPlayer>();
    }

    private void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
        {
            return;
        }

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(mouse.deviceId))
        {
            return;
        }

        TryAttack();
    }

    public bool TryAttack()
    {
        double now = Time.timeAsDouble;
        if (!stats.Health.IsAlive || now < nextAttackTime)
        {
            return false;
        }

        nextAttackTime = now + 1d / stats.AttacksPerSecond;
        GetAttackBox(out Vector2 center, out Vector2 size);

        hitTargets.Clear();
        foreach (Collider2D collider in Physics2D.OverlapBoxAll(center, size, 0f, targetLayers))
        {
            Health target = collider.GetComponentInParent<Health>();
            if (target != null && target != stats.Health && hitTargets.Add(target))
            {
                target.TakeDamage(stats.Damage);
            }
        }

        return true;
    }

    private void GetAttackBox(out Vector2 center, out Vector2 size)
    {
        Vector2 facing = player != null ? player.FacingDirection : Vector2.down;
        Vector2 cellSize = grid != null ? (Vector2)grid.cellSize : Vector2.one;
        Vector2 origin = grid != null
            ? (Vector2)grid.GetCellCenterWorld(grid.WorldToCell(transform.position))
            : (Vector2)transform.position;
        center = origin + Vector2.Scale(facing, cellSize);
        Vector2 cells = facing.x != 0f ? new Vector2(1f, 3f) : new Vector2(3f, 1f);
        size = Vector2.Scale(cells - Vector2.one * 0.01f, cellSize);
    }

    private void OnDrawGizmosSelected()
    {
        GetAttackBox(out Vector2 center, out Vector2 size);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(new Vector3(center.x, center.y, transform.position.z), size);
    }
}
