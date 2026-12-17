using UnityEngine;

public enum ItemType
{
    Cabbage,
    RepairMaterial,
    HermesBoots,
    AuraFarming
}

[CreateAssetMenu(menuName = "Cabbage vs Cart/Item")]
public sealed class ItemDefinition : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private ItemType itemType;
    [SerializeField] private string displayNameRu;
    [SerializeField] private string displayNameEn;
    [SerializeField, Min(0)] private int cabbageAmount;
    [SerializeField, Min(0f)] private float repairAmount;
    [SerializeField, Min(0f)] private float moveSpeedBonus;
    [SerializeField, Range(0f, 0.8f)] private float decaySlowPercent;
    [SerializeField, Min(0f)] private float auraSpinSpeedBonus;
    [SerializeField] private Sprite icon;

    public string Id => id;
    public ItemType ItemType => itemType;
    public int CabbageAmount => cabbageAmount;
    public float RepairAmount => repairAmount;
    public float MoveSpeedBonus => moveSpeedBonus;
    public float DecaySlowPercent => decaySlowPercent;
    public float AuraSpinSpeedBonus => auraSpinSpeedBonus;
    public Sprite Icon => icon;

    public string GetDisplayName(string localeCode = null)
    {
        var label = (localeCode ?? GameText.Code) == "en" ? displayNameEn : displayNameRu;
        if (!string.IsNullOrWhiteSpace(label)) return label;
        return string.IsNullOrWhiteSpace(id) ? name : id;
    }

#if UNITY_EDITOR
    public void ApplyImportedData(string stableId, ItemType type, string ru, string en,
        int cabbages, float repair, float speed, float slow, float spin, Sprite sprite)
    {
        id = stableId;
        itemType = type;
        displayNameRu = ru;
        displayNameEn = en;
        cabbageAmount = cabbages;
        repairAmount = repair;
        moveSpeedBonus = speed;
        decaySlowPercent = slow;
        auraSpinSpeedBonus = spin;
        icon = sprite;
    }
#endif
}
