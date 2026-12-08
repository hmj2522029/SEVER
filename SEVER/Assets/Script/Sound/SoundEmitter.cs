using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class SoundEmitter : MonoBehaviour
{
    public static SoundEmitter Instance { get; private set; }

    public event Action<SoundData> OnSoundEmitted;  //音が発生したときに呼び出されるイベント

    private SoundEmitterDebug m_debug;  //デバック用のスクリプト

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

        //デバック用のスクリプトを取得
        m_debug = GetComponent<SoundEmitterDebug>();
    }

    public void EmitSound(SoundType type, Vector3 position, GameObject source, float volume)
    {
        SoundData soundData = new SoundData(type, position, source, volume);

        m_debug.DisplaySound(soundData); //デバック用の表示を行う

        OnSoundEmitted?.Invoke(soundData); //イベントを呼び出す
    }
}
