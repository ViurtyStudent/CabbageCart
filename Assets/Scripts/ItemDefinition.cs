using UnityEngine;

public enum ItemKind { Cabbage, Repair }

[CreateAssetMenu(menuName = "Cart Item", fileName = "Cabbage", order = 0)]
public class ItemDefinition : ScriptableObject
{
    public ItemKind kind;
    [Min(1)] public int value = 1;
}
