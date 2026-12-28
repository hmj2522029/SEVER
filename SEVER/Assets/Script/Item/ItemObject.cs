using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [SerializeField] ItemData m_itemData;       //アイテムデータ
    
    private ItemShadow m_itemShadow;            //アイテムの影
    private Collider2D m_collider2D;        
    private SpriteRenderer m_spriteRenderer;

    private const float m_dropTime = 0.2f;         
    private const float m_dropDistance = 0.2f;  

    private int m_initialSortingOrder;
    private bool m_isFallingAnimation;  //落下アニメーションをするかどうか
    private float m_dropElapsedTime;
    private Vector3 m_dropStartPosition;
    private Vector3 m_dropEndPosition;

    public ItemData ItemData => m_itemData;
    public bool FallingAnimation => m_isFallingAnimation;

    private void Awake()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();

        // 最初の描画順序を保存
        m_initialSortingOrder = m_spriteRenderer.sortingOrder;

        m_itemShadow = GetComponentInChildren<ItemShadow>();
        m_collider2D = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (!m_isFallingAnimation) return;

        m_dropElapsedTime += Time.deltaTime;

        float t = Mathf.Clamp01(m_dropElapsedTime / m_dropTime);

        transform.position = Vector3.Lerp(
            m_dropStartPosition,
            m_dropEndPosition,
            t
        );

        if (m_dropElapsedTime > m_dropTime)
        {
            transform.position = m_dropEndPosition;
            m_isFallingAnimation = false;
            m_dropElapsedTime = 0;
        }
    }

    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }
    public void SetLocalPosition(Vector3 position)
    {
        transform.localPosition = position;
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

    public void SetColliderEnabled(bool isEnabled)
    {
        m_collider2D.enabled = isEnabled;
    }
    public void SetThrowingDisplay(bool isThrowing)
    {
        m_spriteRenderer.sortingOrder =
            isThrowing ? m_initialSortingOrder + 1 : m_initialSortingOrder;
    }

    public void Drop(Vector3 dropPosition)
    {
        m_isFallingAnimation = true;
        m_dropStartPosition = dropPosition;
        m_dropEndPosition = dropPosition + Vector3.down * m_dropDistance;
    }
}
