using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundData
{
    public SoundType Type { get; }      //音の種類
    public Vector3 Position { get; }    //音の位置
    public GameObject Source { get; }   //音の発生源
    public float Range { get; }        //音の強さ

    public SoundData(SoundType type, Vector3 position, GameObject source, float range)
    {
        Type = type;
        Position = position;
        Source = source;
        Range = range;
    }
}
