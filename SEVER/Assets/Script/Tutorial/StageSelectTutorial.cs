using System.Collections;
using UnityEngine;

public class StageSelectTutorial : Tutorial
{
    [SerializeField] Movement m_playerMovement;     //プレイヤーの移動スクリプト
    [SerializeField] Dash m_playerDash;             //プレイヤーのダッシュスクリプト

    private TutorialUI m_tutorialUI;         

    public override TutorialType Type => TutorialType.StageSelect;

    private string m_movementMessage =
        "<size=60><b> 移動操作 </b></size>\n" +
        "<size=50> [WASD] </size>\n" +
        "<size=45>" +
        "W：上方向\n" +
        "A：左方向\n" +
        "S：下方向\n" +
        "D：右方向\n" +
        "[WASD]を使ってプレイヤーを移動させることができます" +
        "</size>";

    private string m_dashMessage =
        "<size=60><b>ダッシュ操作</b></size>\n" +
        "<size=50>[Shift]</size>\n" +
        "<size=45>" +
        "[Shift]を押すと、プレイヤーが向いている方向へダッシュします。\n" +
        "通常の移動よりも素早く移動することができます。\n" +
        "ただし、ダッシュにはクールタイムがあり、クールタイム中は再びダッシュすることができません。\n\n" +
        "</size>" +
        "<size=50><color=#FF5555><b>" +
        "※ ダッシュすると音が発生し、敵に気づかれる可能性があります。" +
        "</b></color></size>";

    private void Awake()
    {
        m_tutorialUI = GetComponent<TutorialUI>();
    }

    public override void Execute()
    {
        StartCoroutine(StartTutorial());
    }

    private IEnumerator StartTutorial()
    {
        m_tutorialUI.AllUiHide();

         //プレイヤーの移動のチュートリアルを開始する
        yield return StartCoroutine(Move());

        //数秒後に次に進む
        yield return new WaitForSeconds(1.0f);

        //プレイヤーのダッシュのチュートリアルを開始する
        yield return StartCoroutine(Dash());

        //チュートリアルが完了したことをGameManagerに通知する
        GameManager.Instance.SetTutorialCompleted(Type);
        IsFinished = true;
        m_tutorialUI.AllUIDisplay();
    }
        

    private IEnumerator Move()
    {
        m_tutorialUI.DisplayMessageWindow(m_movementMessage);

        //プレイヤーが移動するまで待機
        yield return new WaitUntil(() => m_playerMovement.IsMoving);

        //移動しても数秒後にUIを非表示にする
        yield return new WaitForSeconds(2.0f);

        m_tutorialUI.HideMessageWindow();
    }

    private IEnumerator Dash()
    {
        //ダッシュのチュートリアルを開始する
        m_tutorialUI.DisplayMessageWindow(m_dashMessage);

        //プレイヤーがダッシュするまで待機
        yield return new WaitUntil(() => m_playerDash.HasDashed);

        //ダッシュしても数秒後にUIを非表示にする
        yield return new WaitForSeconds(2.5f);

        m_tutorialUI.HideMessageWindow();
    }
}
