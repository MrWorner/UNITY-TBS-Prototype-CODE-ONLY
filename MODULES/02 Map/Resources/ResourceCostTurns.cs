using MG_HexGameTBS;
using UnityEngine;

[System.Serializable]
public class ResourceCostTurns
{
    [SerializeField] private MG_ResourceTypeSO resourceType;
    [SerializeField] private int amount;

    public MG_ResourceTypeSO ResourceType => resourceType;
    public int Amount => amount;

    public ResourceCostTurns(MG_ResourceTypeSO resourceType, int amount)
    {
        this.resourceType = resourceType;
        this.amount = amount;
    }

    public bool IsTime()
    {
        return resourceType.ResourceTypeEnum == ResourceTypeEnum.Time;
    }

    public Sprite GetIcon()
    {
        return resourceType.Icon;
    }
}