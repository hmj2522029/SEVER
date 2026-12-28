using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemHolder : MonoBehaviour
{
    [SerializeField] float m_holdDistance = 0.5f;
    [SerializeField] AudioClip m_holdSound;     //持った時の音
    [SerializeField] AudioClip m_dropSound;     //捨てた時の音

    private ItemObject m_heldItem;  //現在所持しているアイテム

    private Vector3 m_directionItem;    //アイテムを持つ方向
    private bool m_isDrop;              //捨てたかどうか

    public bool IsHoldingItem => m_heldItem != null;
    public bool IsDrop => m_isDrop;
    public float HeldItemWeight => IsHoldingItem ? m_heldItem.ItemData.Weight : 0.0f;

    public ItemObject ItemHeldItem => m_heldItem;

    public void Update()
    {
        if (m_heldItem == null) return;
        
        //アイテムをドロップしていない時のだけ
        if (!m_isDrop)
        {
            //アイテムを持つ方向にアイテムを配置する
            m_heldItem.SetLocalPosition(m_directionItem * m_holdDistance);
        }

        if(!m_heldItem.FallingAnimation && m_isDrop)
        {
            AudioManager.Instance.PlaySE(m_dropSound, 0.7f);
            m_heldItem.SetColliderEnabled(true);
            ReleaseItem();
            m_isDrop = false;
        }
    }

    public bool HoldItem(ItemObject item)
    {
        if (IsHoldingItem) return false;

        m_heldItem = item;
        m_heldItem.transform.SetParent(transform);  
        m_heldItem.SetShadowDisplay(false);     //影を非表示にする
        m_heldItem.SetColliderEnabled(false);   //コライダーを無効にする
        AudioManager.Instance.PlaySE(m_holdSound, 0.7f);

        return true;
    }

    public void Drop()
    {
        if (!IsHoldingItem || m_isDrop) return;

        m_isDrop = true;
        m_heldItem.transform.SetParent(null);
        m_heldItem.Drop(m_heldItem.transform.position);
    }

    public void ReleaseItem()
    {
        if (m_heldItem != null)
        {
            m_heldItem.transform.SetParent(null);
            m_heldItem.SetShadowDisplay(true);      //影を表示する
            m_heldItem = null;
        }
    }

    public void SetDirectionItem(Vector3 direction)
    {
        m_directionItem = direction.normalized;
    }
}