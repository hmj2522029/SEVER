using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageSelectDoorMessageWindow : MonoBehaviour
{
    [SerializeField] GameUI m_gameUI;               //UI
    [SerializeField] CanvasGroupFade m_fade;        //フェード
    [SerializeField] CanvasGroup m_messageWindow;   //枠

    private StageSelectDoor m_stageDoor; 

    private bool m_isMessageWindowVisible = false; //メッセージウィンドウが表示されているかどうか

    private void OnTriggerEnter2D(Collider2D collision)
    {
        m_stageDoor = collision.GetComponent<StageSelectDoor>();

        if (m_stageDoor == null || m_isMessageWindowVisible) return;

        m_gameUI.Show(m_stageDoor.StageName, GameUI.TextType.StageMessageWindow);

        m_fade.Fade(m_messageWindow, 0f, 0.8f, 0.5f);    //フェードイン

        m_isMessageWindowVisible = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        m_stageDoor = collision.GetComponent<StageSelectDoor>();

        if (m_stageDoor == null) return;

        HideMessageWindow();
    }

    public void HideMessageWindow()
    {
        if (!m_isMessageWindowVisible) return;

        m_gameUI.Hide(GameUI.TextType.StageMessageWindow);
        m_fade.Fade(m_messageWindow, 0.8f, 0f, 0.5f);   //フェードアウト

        m_isMessageWindowVisible = false;
    }

}
