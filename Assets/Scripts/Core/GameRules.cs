using UnityEngine;

[CreateAssetMenu(menuName = "Cabbage vs Cart/Game Rules")]
public sealed class GameRules : ScriptableObject
{
    public const float ArenaHalfSize = 20f;
    private const float CartClearance = 4.5f;
    private const float ChestClearance = 3.2f;

    [Header("Player")]
    [Min(0.1f)] public float baseMoveSpeed = 8f;
    [Min(1)] public int carryCapacity = 2;
    [Min(0f)] public float baseAuraSpinSpeed = 55f;

    [Header("Loot deck")]
    [Min(1)] public int requiredCabbages = 8;
    [Min(1)] public int cabbageChestCount = 16;
    [Min(0)] public int repairChestCount = 14;
    [Min(0)] public int hermesChestCount = 8;
    [Min(0)] public int auraChestCount = 6;
    [Min(0)] public int emptyChestCount = 52;
    public ItemDefinition cabbageItem;
    public ItemDefinition repairItem;
    public ItemDefinition hermesItem;
    public ItemDefinition auraItem;

    [Header("Placement")]
    public Vector2 spawnAreaHalfSize = new Vector2(18f, 18f);
    [Min(CartClearance)] public float minDistanceFromCart = CartClearance;
    [Min(ChestClearance)] public float minDistanceBetweenChests = ChestClearance;

    [Header("Cart")]
    [Min(1f)] public float cartMaxDurability = 100f;
    [Min(0f)] public float cartDecayAmount = 2.3f;
    [Min(0.01f)] public float cartDecayInterval = 1f;
    [Range(0f, 1f)] public float minDecayMultiplier = 0.25f;

    public bool IsValid()
    {
        // Проверяем параметры игрока
        if (!float.IsFinite(baseMoveSpeed) || baseMoveSpeed <= 0f) return false;
        if (carryCapacity < 1) return false;
        if (!float.IsFinite(baseAuraSpinSpeed) || baseAuraSpinSpeed < 0f) return false;

        // Проверяем дистанции расстановки сундуков
        if (!float.IsFinite(minDistanceFromCart) || minDistanceFromCart < CartClearance) return false;
        if (!float.IsFinite(minDistanceBetweenChests) || minDistanceBetweenChests < ChestClearance) return false;

        // Проверяем параметры прочности телеги
        if (!float.IsFinite(cartMaxDurability) || cartMaxDurability <= 0f) return false;
        if (!float.IsFinite(cartDecayInterval) || cartDecayInterval < 0.01f) return false;
        if (!float.IsFinite(cartDecayAmount) || cartDecayAmount < 0f) return false;
        if (minDecayMultiplier < 0f || minDecayMultiplier > 1f) return false;

        // Проверяем состав колоды сундуков и предметы
        if (requiredCabbages < 1 || cabbageChestCount < requiredCabbages || emptyChestCount < 0) return false;
        if (cabbageItem == null || cabbageItem.ItemType != ItemType.Cabbage || cabbageItem.CabbageAmount < 1) return false;
        if (!ValidCard(repairChestCount, repairItem, ItemType.RepairMaterial)) return false;
        if (!ValidCard(hermesChestCount, hermesItem, ItemType.HermesBoots)) return false;
        if (!ValidCard(auraChestCount, auraItem, ItemType.AuraFarming)) return false;

        return true;
    }

    private static bool ValidCard(int count, ItemDefinition item, ItemType type)
    {
        return count == 0 || (count > 0 && item != null && item.ItemType == type);
    }
}
