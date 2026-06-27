using UnityEngine;

public enum ItemType { Grenade, AmmoBox, Medkit }

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public ItemType itemType;
    public Sprite icon;
    [TextArea] public string description;
    public int price;               // 碎片价格
    public bool isPermanent;        // true=买了永久持有（手雷），false=一次性消耗品
    public int perBattleCount = 1;  // 每局给几个（手雷=3，消耗品=1）
}
