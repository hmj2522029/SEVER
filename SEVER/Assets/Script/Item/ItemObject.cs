using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [SerializeField] ItemData m_itemData;   //アイテムデータ
    
    private ItemShadow m_itemShadow;        //アイテムの影

    public ItemData ItemData => m_itemData;

    private void Awake()
    {
        m_itemShadow = GetComponentInChildren<ItemShadow>();
    }

    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }

    public void SetShadowDisplay(bool isDisplay)
    {
        m_itemShadow.SwitchDisplay(isDisplay);
    }

    public void SetShadowPosition(Vector2 position ,float height)
    {
        m_itemShadow.SetGroundPosition(position);
        m_itemShadow.SetHeight(height);
    }
}
