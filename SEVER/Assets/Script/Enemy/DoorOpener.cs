using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpener : MonoBehaviour
{
    private Door m_currentDoor;        //今の当たっているドア

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Door door = collision.GetComponent<Door>();

        if (door != null)
        {
            m_currentDoor = door;

            //ドアが閉まっている場合は開ける
            if (!m_currentDoor.IsOpen)
            {
                m_currentDoor.Open(false);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Door door = collision.GetComponent<Door>();

        if (door == null) return;

        if (door == m_currentDoor)
        {
            m_currentDoor = null;
        }
    }
}
