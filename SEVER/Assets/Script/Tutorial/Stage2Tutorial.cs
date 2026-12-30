using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.InputSystem.HID.HID;

public class Stage2Tutorial : Tutorial
{
    [SerializeField] ItemHolder m_playerItemHolder;
    [SerializeField] ItemThrow m_playerItemThrow;
    [SerializeField] SpriteRenderer m_arrow;

    private TutorialUI m_tutorialUI;    //チュートリアルUI
    public override TutorialType Type => TutorialType.Stage2;

    private bool m_isPickUpFinished;        //アイテム拾えているか
    private bool m_isPickDownFinished;      //アイテム捨てているか
    private bool m_isPreparingThrow;        //投げる準備ができているか
    private bool m_isPreparingThrowCancel;  //投げる準備を解除できているか
    private bool m_isThrow;                 //投げれているか

    private string m_weightDescription =
        "<size=70><b> アイテムの重さ </b></size>\n" +
        "<size=60>\n" +
        "アイテムにはそれぞれ重さがある。重いアイテムを持つと<color=yellow>移動速度が低下</color>し、\n" +
        "一定以上の重さになると<color=yellow>ダッシュができなくなる</color>。\n" +
        "また、重いアイテムほど<color=yellow>投げられる距離が短くなる</color>が、" +
        "<color=yellow>投げたときの音は遠くまで届く</color>。" +
        "</size>";
    private string m_afterThrow =
        "<size=70><b> アイテムを投げたあと </b></size>\n" +
        "<size=60>\n" +
        "アイテムを投げると、着地したときに音が発生する。\n" +
        "<color=yellow>音を聞いた敵は、音の発生地点を調べに向かう。</color>\n" +
        "この性質を利用すれば、敵を別の場所へ誘導することができる。\n" +
        "ただし、<color=yellow>敵に見つかっている間は誘導できない。</color>"+
        "</size>";

    private string GetPickUpMessage()
    {
        return
            "<size=70><b> アイテム </b></size>\n" +
            "<size=65> [E]:[C] </size>\n" +
            "<size=60>" +
            "ダンジョンには、投げることのできるアイテムが落ちている。\n" +
            TextColorConversion(m_isPickUpFinished, "[E]:拾う") + "\n" +
            TextColorConversion(m_isPickDownFinished, "[C]:捨てる") + "\n" +
            "上から実際にやってみましょう(できたら黄色文字から白文字に変わります)" +
            "</size>";
    }
    private string GetThrowMessage()
    {
        return
           "<size=70><b> 投げる時の操作 </b></size>\n" +
            "<size=65> [左クリック]:[右クリック] </size>\n" +
            "<size=60>" +
            TextColorConversion(m_isPreparingThrow, "[左クリック長押し]:投げる準備" ) + "\n" +
            TextColorConversion(m_isPreparingThrowCancel, "[左クリック長押しの状態 + 右クリック]:投げる準備を解除")+ "\n" +
            TextColorConversion(m_isThrow, "[左クリック離す]:投げる") + "\n" +
            "上から実際にやってみましょう(できたら黄色文字から白文字に変わります)" +
            "</size>";
    }

    private void Awake()
    {
        m_tutorialUI = GetComponent<TutorialUI>();
    }

    private void Start()
    {
        //もうチュートリアルをやっていたら
        if(GameManager.Instance.IsTutorialCompleted(TutorialType.Stage2)) m_arrow.enabled = false;    //矢印を非表示
    }

    public override void Execute()
    {
        StartCoroutine(StartTutorial());
    }

    private IEnumerator StartTutorial()
    {
        m_tutorialUI.AllUiHide();

        //アイテムを拾う:捨てる説明
        yield return StartCoroutine(ItemePickUp());

        yield return new WaitForSeconds(1.0f);

        //アイテムを投げる関連の説明
        yield return StartCoroutine(ItemeThrow());

        yield return new WaitForSeconds(1.0f);

        //アイテム重さの説明
        yield return StartCoroutine(WeightDescription());

        yield return new WaitForSeconds(1.0f);

        //アイテムを投げたあとの説明
        yield return StartCoroutine(AfterThrow());

        //チュートリアルが完了したことをGameManagerに通知する
        GameManager.Instance.SetTutorialCompleted(Type);
        IsFinished = true;
        m_tutorialUI.AllUIDisplay();
    }

    private IEnumerator ItemePickUp()
    {
        m_tutorialUI.DisplayMessageWindow(GetPickUpMessage());

        //アイテム拾うまで待つ
        yield return new WaitUntil(() => m_playerItemHolder.IsHoldingItem);
            
        m_arrow.enabled = false;    //矢印を非表示

        //拾ったらメッセージを更新  
        m_isPickUpFinished = true;  //拾った
        m_tutorialUI.DisplayMessageWindow(GetPickUpMessage(), true);

        //アイテム捨てるまで待つ
        yield return new WaitUntil(() => m_playerItemHolder.IsDrop);

        //捨てたらメッセージを更新
        m_isPickDownFinished = true;    //捨てた
        m_tutorialUI.DisplayMessageWindow(GetPickUpMessage(), true);

        yield return new WaitForSeconds(1.0f);

        m_tutorialUI.HideMessageWindow();
    }

    private IEnumerator ItemeThrow()
    {
        m_tutorialUI.DisplayMessageWindow(GetThrowMessage());

        //投げる準備するまで待つ
        yield return new WaitUntil(() => m_playerItemThrow.PreparingThrow);

        m_isPreparingThrow = true;  //投げる準備
        m_tutorialUI.DisplayMessageWindow(GetThrowMessage(), true);

        //投げる準備をキャンセルするまで待つ
        yield return new WaitUntil(() => m_playerItemThrow.PreparingThrowCancel);

        m_isPreparingThrowCancel = true;    //投げる準備キャンセル
        m_tutorialUI.DisplayMessageWindow(GetThrowMessage(), true);

        //投げるまで待つ
        yield return new WaitUntil(() => m_playerItemThrow.ThrowingThrow);

        m_isThrow = true;   //投げた
        m_tutorialUI.DisplayMessageWindow(GetThrowMessage(), true);

        yield return new WaitForSeconds(1.0f);

        m_tutorialUI.HideMessageWindow();
    }

    private IEnumerator WeightDescription()
    {
        m_tutorialUI.DisplayMessageWindow(m_weightDescription);

        yield return new WaitForSeconds(9.0f);

        m_tutorialUI.HideMessageWindow();
    }

    private IEnumerator AfterThrow()
    {
        m_tutorialUI.DisplayMessageWindow(m_afterThrow);

        yield return new WaitForSeconds(9.0f);

        m_tutorialUI.HideMessageWindow();
    }

    private string TextColorConversion(bool situation, string text)
    {
        return situation ? "<color=white>" + text + "</color>" : "<color=yellow>" + text + "</color>";
    }
}
