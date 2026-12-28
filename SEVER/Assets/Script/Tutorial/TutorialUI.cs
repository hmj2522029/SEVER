using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameUI;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] GameUI m_gameUI;    //ゲームUI
    [SerializeField] CanvasGroupFade m_fade;        //フェード
    [SerializeField] CanvasGroup m_messageWindow;   //メッセージ欄の枠

    public void DisplayMessageWindow(string message, bool notFadein = false)
    {
        m_gameUI.ShowUI(TextType.TutorialWindow);
        m_gameUI.Show(message, GameUI.TextType.TutorialWindow);

        if (notFadein) return;

        m_fade.FadeIn(m_messageWindow, 0.5f);
    }

    public void HideMessageWindow()
    {
        m_gameUI.Hide(GameUI.TextType.TutorialWindow);
        m_fade.FadeOut(m_messageWindow, 0.5f);
    }

    public void AllUIDisplay()
    {
        m_gameUI.AllShowUI();
    }
    public void AllUiHide()
    {
        m_gameUI.AllHideUI();
    }
}
