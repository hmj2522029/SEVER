using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialDirector : MonoBehaviour
{
    //チュートリアル開始
    public void StartTutorial(Tutorial tutorial)
    {
        tutorial.Execute();
    }
}
