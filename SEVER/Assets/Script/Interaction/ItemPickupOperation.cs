using UnityEngine;

public class ItemPickupOperation : MonoBehaviour
{
    [SerializeField] ItemHolder m_holder;
    [SerializeField] GameUI m_gameUI;

    private ItemObject m_itemObject;    //今当たっているアイテム

   public void HoldItem()
    {
        if (m_itemObject == null) return;

        if (m_holder.HoldItem(m_itemObject))
        {
            m_itemObject = null;
            m_gameUI.Hide(GameUI.TextType.PlayerAction);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ItemObject itemObject = collision.GetComponent<ItemObject>();

        if(itemObject != null )
        {
            m_itemObject = itemObject;

            string message = "[E] " + m_itemObject.ItemData.ItemName + "を拾う";

            m_gameUI.Show(message, GameUI.TextType.PlayerAction);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        ItemObject itemObject = collision.GetComponent<ItemObject>();

        if (itemObject == null) return;

        if (itemObject == m_itemObject)
        {
            m_itemObject = null;

            m_gameUI.Hide(GameUI.TextType.PlayerAction);
        }
    }
}
