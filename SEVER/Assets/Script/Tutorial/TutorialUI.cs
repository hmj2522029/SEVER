using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] GameUI m_gameUI;    //ゲームUI
    [SerializeField] CanvasGroupFade m_fade;        //フェード
    [SerializeField] CanvasGroup m_messageWindow;   //メッセージ欄の枠

    public void DisplayMessageWindow(string message)
    {
        m_gameUI.Show(message, GameUI.TextType.TutorialWindow);
        m_fade.FadeIn(m_messageWindow, 0.5f);
    }

    public void HideMessageWindow()
    {
        m_gameUI.Hide(GameUI.TextType.TutorialWindow);
        m_fade.FadeOut(m_messageWindow, 0.5f);
    }
}
