using System;
using UnityEngine;

public readonly struct DeliveryResult
{
    public readonly int cabbages;
    public readonly float repairAmount;
    public readonly int totalItems;

    public DeliveryResult(int cabbages, float repairAmount, int totalItems)
    {
        this.cabbages = cabbages;
        this.repairAmount = repairAmount;
        this.totalItems = totalItems;
    }
}

public sealed class PlayerInventory : MonoBehaviour
{
    public int MaxCapacity { get; private set; }
    public int CabbageCount { get; private set; }
    public int RepairCount { get; private set; }
    public int HermesCarriedCount { get; private set; }
    public int AuraCarriedCount { get; private set; }
    public int TotalCarried { get; private set; }
    public float TotalRepairValue { get; private set; }

    // Постоянные бонусы забега хранятся отдельно, при разгрузке очищаются только слоты рюкзака
    public float MoveSpeedBonusTotal { get; private set; }
    public float DecaySlowTotal { get; private set; }
    public float AuraSpinBonus { get; private set; }
    public bool HasHermesBoots { get; private set; }
    public bool HasAuraFarming { get; private set; }
    public event Action InventoryChanged;

    public void Initialize(GameRules rules)
    {
        MaxCapacity = Mathf.Max(1, rules.carryCapacity);
        MoveSpeedBonusTotal = DecaySlowTotal = AuraSpinBonus = 0f;
        HasHermesBoots = HasAuraFarming = false;
        ClearBag();
    }

    public bool TryAdd(ItemDefinition item)
    {
        if (item == null || TotalCarried >= MaxCapacity) return false;
        switch (item.ItemType)
        {
            case ItemType.Cabbage:
                CabbageCount += Mathf.Min(item.CabbageAmount, int.MaxValue - CabbageCount);
                break;
            case ItemType.RepairMaterial:
                RepairCount++;
                TotalRepairValue += item.RepairAmount;
                break;
            case ItemType.HermesBoots:
                HermesCarriedCount++;
                HasHermesBoots = true;
                MoveSpeedBonusTotal += item.MoveSpeedBonus;
                break;
            case ItemType.AuraFarming:
                AuraCarriedCount++;
                HasAuraFarming = true;
                DecaySlowTotal += item.DecaySlowPercent;
                AuraSpinBonus += item.AuraSpinSpeedBonus;
                break;
            default:
                return false;
        }

        TotalCarried++;
        InventoryChanged?.Invoke();
        return true;
    }

    public DeliveryResult DeliverAll()
    {
        var result = new DeliveryResult(CabbageCount, TotalRepairValue, TotalCarried);
        ClearBag();
        InventoryChanged?.Invoke();
        return result;
    }

    private void ClearBag()
    {
        CabbageCount = RepairCount = HermesCarriedCount = AuraCarriedCount = TotalCarried = 0;
        TotalRepairValue = 0f;
    }
}
