using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Items/Item")]
public class ItemData : ScriptableObject
{
    public enum Effect { None, ChargeBulletTattoo, HellfireSeal }
    public Effect effect;
    [TextArea] public string description;
    public string itemName;
    public Sprite icon;
    public GameObject itemPrefab;

    [Header("Stat Bonus")]
    public float damageBonus;
    public float speedBonus;
    public float fireRateBonus;
    //public float luckBonus;
    public int maxHealthBonus;
    public int heal;
    public float bulletSpeed;
    public float bulletRange;
    public int coinValue;
}
