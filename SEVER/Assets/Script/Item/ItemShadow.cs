using UnityEngine;

public class ItemShadow : MonoBehaviour
{
    [SerializeField] float m_maxHeight = 1.0f;      //アイテムが地面からどれくらい浮いているかの最大値
    [SerializeField] float m_minShadowScale = 0.5f; //影の最小スケール
    [SerializeField] Vector2 m_offsetPosition;
    
    private Vector3 m_initialScale;
    private SpriteRenderer m_shadowSprite; 

    private void Awake()
    {
        m_shadowSprite = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        m_initialScale = transform.localScale;
    }

    public void SwitchDisplay(bool isDisplay)
    {
        m_shadowSprite.enabled = isDisplay;
    }

    public void SetHeight(float height)
    {
        //影の大きさを更新
        float rate = Mathf.Clamp01(height / m_maxHeight);
        float scaleX = Mathf.Lerp(m_initialScale.x, m_minShadowScale, rate);
        float scaleY = Mathf.Lerp(m_initialScale.y, m_minShadowScale, rate);

        transform.localScale = new Vector3(scaleX, scaleY, 1.0f);
    }

    public void SetGroundPosition(Vector2 position)
    {
        transform.position = new Vector3(
            position.x + m_offsetPosition.x, 
            position.y + m_offsetPosition.y, 
            transform.position.z
        );
    }
}
