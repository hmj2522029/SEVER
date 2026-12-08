using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class SoundDetection : MonoBehaviour
{
    public event Action<Vector3> OnSoundDetected;  //音を検知したときに呼び出されるイベント

    [SerializeField] List<SoundType> m_soundDetection;  //検知する音の種類

    private void OnSoundReceived(SoundData soundData)
    {
        //検知する音の種類に含まれていない場合は無視
        if (!m_soundDetection.Contains(soundData.Type)) return;

        //一番上の親オブジェクトを取得
        Transform enemyRoot = transform.root;

        //音の発生源が自分自身または自分の子オブジェクトの場合は無視
        if (soundData.Source.transform == enemyRoot ||
            soundData.Source.transform.IsChildOf(enemyRoot))
        {
            return;
        }

        //音の距離を計算
        float distance = Vector2.Distance(transform.position, soundData.Position);

        //音の距離が音量より大きい場合は無視
        if (distance > soundData.Range) return;

        //音を検知した場合の処理
        OnSoundDetected?.Invoke(soundData.Position);
    }

    private void OnEnable()
    {
        SoundEmitter.Instance.OnSoundEmitted += OnSoundReceived;
    }

    private void OnDisable()
    {
        SoundEmitter.Instance.OnSoundEmitted -= OnSoundReceived;
    }
}
