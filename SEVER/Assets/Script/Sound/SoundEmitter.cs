using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEmitter : MonoBehaviour
{
    public static SoundEmitter Instance { get; private set; }

    public event Action<SoundData> OnSoundEmitted;  //音が発生したときに呼び出されるイベント

    private void Awake()
    {
        //既にインスタンスが存在する場合
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        //自分自身をインスタンスとして登録
        Instance = this;
    }

    public void EmitSound(SoundType type, Vector3 position, GameObject source, float volume)
    {
        SoundData soundData = new SoundData(type, position, source, volume);

        OnSoundEmitted?.Invoke(soundData); //イベントを呼び出す
    }
}
