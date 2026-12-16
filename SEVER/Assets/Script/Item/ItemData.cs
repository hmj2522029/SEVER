using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    [SerializeField] string m_itemName; //アイテム名
    [SerializeField] float m_weight;    //アイテムの重さ

    public string ItemName => m_itemName;
    public float Weight => m_weight;

}
