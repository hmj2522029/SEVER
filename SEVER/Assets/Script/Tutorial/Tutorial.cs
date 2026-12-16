using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Tutorial : MonoBehaviour
{
    public bool IsFinished { get; protected set; }

    public abstract TutorialType Type { get; }

    //継承先に書かせる
    public abstract void Execute();
}
