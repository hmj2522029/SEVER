using System.Collections;
using UnityEngine;

public class Stage1Tutorial : Tutorial
{
    [SerializeField] ThreadConnection m_enemyThread;    //敵の糸(一番最初に切る対象の敵)

    private TutorialUI m_tutorialUI;    //チュートリアルUI

    private string m_mysteriousPowerMessage =
        "<size=70><b> 不思議な力 </b></size>\n" +
        "<size=60>\n" +
        "敵とコアは、不思議な力によって繋がっています。\n" +
        "この力は敵の生命を支える源であり、敵にとって命綱のような存在です。\n" +
        "あなたはこの繋がりを断つことができます。" +
        "</size>";

    private string m_enemyVisionMessage =
        "<size=70><b> 敵の視界 </b></size>\n" +
        "<size=60>\n" +
        "敵にはそれぞれ視界があります。\n" +
        "敵の視界に入ると、プレイヤーを発見して追いかけてきます。\n" +
        "敵の視界を確認しながら、見つからないように行動しましょう。\n" +
        "</size>";

    private string m_cutThreadMessage =
        "<size=70><b> 繋がりを断つ </b></size>\n" +
        "<size=65> [ E ] </size>\n" +
        "<size=60>\n" +
        "敵とコアを繋ぐ糸に近づいて [E] を押すと、糸を切ることができます。\n" +
        "敵の生命を支える繋がりを断ち、敵を無力化できます。" +
        "</size>";

    public override TutorialType Type => TutorialType.Stage1;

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

        //敵とコアとの不思議な力の説明を表示する
        yield return StartCoroutine(MysteriousPower());

        yield return new WaitForSeconds(1.0f);

        //敵の視界の説明を表示する
        yield return StartCoroutine(EnemyVision());

        yield return new WaitForSeconds(1.0f);

        //敵の糸を切るチュートリアルを開始する
        yield return StartCoroutine(CutThread());

        yield return new WaitForSeconds(1.0f);

        //チュートリアルが完了したことをGameManagerに通知する
        GameManager.Instance.SetTutorialCompleted(Type);
        IsFinished = true;
        m_tutorialUI.AllUIDisplay();
    }

    private IEnumerator MysteriousPower()
    {
        //敵とコアとの不思議な力の説明を表示する
        m_tutorialUI.DisplayMessageWindow(m_mysteriousPowerMessage);

        yield return new WaitForSeconds(9.0f);

        m_tutorialUI.HideMessageWindow();
    }

    private IEnumerator EnemyVision()
    {
        //敵の視界の説明を表示する
        m_tutorialUI.DisplayMessageWindow(m_enemyVisionMessage);

        yield return new WaitForSeconds(9.0f);

        m_tutorialUI.HideMessageWindow();
    }

    private IEnumerator CutThread()
    {
        //敵の糸を切るチュートリアルを開始する
        m_tutorialUI.DisplayMessageWindow(m_cutThreadMessage);

        float elapsedTime = 0f;
        float limitTime = 15.0f;

        //糸を切るまで待機するもしくは15秒経過するまで待機する
        while (!m_enemyThread.IsBroken && elapsedTime < limitTime)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        //糸を切ったなら、数秒後にUIを非表示にする
        if (m_enemyThread.IsBroken) yield return new WaitForSeconds(2.0f);

        m_tutorialUI.HideMessageWindow();
    }
}