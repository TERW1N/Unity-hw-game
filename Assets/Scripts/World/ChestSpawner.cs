using System.Collections.Generic;
using UnityEngine;

public sealed class ChestSpawner : MonoBehaviour
{
    public Chest chestPrefab;
    public ItemDropVisual dropVisualPrefab;
    public Transform cart;
    public Transform player;
    public GameHud hud;

    [Header("Placement")]
    public bool useSymmetricGrid = true;
    [Min(1)] public int gridSize = 10;
    [Min(0.1f)] public float gridSpacing = 3.6f;
    [Min(0f)] public float centerClearRadius = 3.5f;

    public bool SpawnChests(GameRules rules)
    {
        if (!rules || !rules.IsValid() || !cart || !chestPrefab) return false;
        long count = (long)rules.cabbageChestCount + rules.repairChestCount
            + rules.hermesChestCount + rules.auraChestCount + rules.emptyChestCount;
        var points = new List<Vector3>();
        if (useSymmetricGrid) GridPoints(points, rules);
        else RandomPoints(points, rules, count);
        if (points.Count < count) return false;

        var deck = new List<ItemDefinition>((int)count);
        void Add(ItemDefinition item, int amount)
        {
            for (int i = 0; i < amount; i++) deck.Add(item);
        }
        Add(rules.cabbageItem, rules.cabbageChestCount);
        Add(rules.repairItem, rules.repairChestCount);
        Add(rules.hermesItem, rules.hermesChestCount);
        Add(rules.auraItem, rules.auraChestCount);
        Add(null, rules.emptyChestCount);

        // Случайно выбираем позицию для каждой карты из колоды
        for (int i = 0; i < deck.Count; i++)
        {
            int j = Random.Range(i, points.Count);
            (points[i], points[j]) = (points[j], points[i]);
            var rotation = Quaternion.LookRotation(cart.position - points[i]);
            var chest = Instantiate(chestPrefab, points[i], rotation, transform);
            chest.Initialize(deck[i], hud, dropVisualPrefab);
        }
        return true;
    }

    private void GridPoints(List<Vector3> points, GameRules rules)
    {
        if (gridSize < 1 || !float.IsFinite(gridSpacing) || gridSpacing < rules.minDistanceBetweenChests
            || (gridSize - 1) * gridSpacing > GameRules.ArenaHalfSize * 2f
            || !float.IsFinite(centerClearRadius) || centerClearRadius < 0f) return;

        float middle = (gridSize - 1) * 0.5f;
        for (int row = 0; row < gridSize; row++)
        for (int col = 0; col < gridSize; col++)
        {
            float x = (col - middle) * gridSpacing;
            float z = (row - middle) * gridSpacing;
            if (Mathf.Abs(x) < centerClearRadius && Mathf.Abs(z) < centerClearRadius) continue;
            Vector3 position = cart.position + new Vector3(x, 0f, z);
            if (IsClear(position, rules)) points.Add(position);
        }
    }

    private void RandomPoints(List<Vector3> points, GameRules rules, long count)
    {
        var area = rules.spawnAreaHalfSize;
        if (!float.IsFinite(area.x) || !float.IsFinite(area.y) || area.x <= 0 || area.y <= 0) return;
        area = Vector2.Min(area, Vector2.one * (GameRules.ArenaHalfSize - 1.25f));
        float gap = rules.minDistanceBetweenChests;
        var origin = transform.position;
        origin.y = cart.position.y;

        for (int i = 0; i < 2000 && points.Count < count; i++)
        {
            var pos = origin + new Vector3(Random.Range(-area.x, area.x), 0f, Random.Range(-area.y, area.y));
            if (IsClear(pos, rules) && !points.Exists(p => (p - pos).sqrMagnitude < gap * gap))
                points.Add(pos);
        }

        // Если случайный подбор не успел разместить все сундуки, раскладываем рядами со смещением
        if (points.Count >= count) return;
        points.Clear();
        float RandomStart(float half) => -half + Random.Range(0f, Mathf.Min(2f * half, gap));
        for (float z = RandomStart(area.y); z <= area.y; z += gap)
        for (float x = RandomStart(area.x); x <= area.x; x += Random.Range(gap, gap * 1.125f))
        {
            var pos = origin + new Vector3(x, 0f, z);
            if (IsClear(pos, rules)) points.Add(pos);
        }
    }

    private bool IsClear(Vector3 position, GameRules rules)
    {
        const float edge = GameRules.ArenaHalfSize - 1.25f;
        return Mathf.Abs(position.x) <= edge && Mathf.Abs(position.z) <= edge
            && Vector3.Distance(cart.position, position) >= rules.minDistanceFromCart
            && (!player || Vector3.Distance(player.position, position) >= 2.3f);
    }
}
