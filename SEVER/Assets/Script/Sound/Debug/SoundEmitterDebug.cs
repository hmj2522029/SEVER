using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEmitterDebug : MonoBehaviour
{
    [SerializeField] private float m_displayDuration = 2.0f;

    private float m_displayEndTime;
    private Vector3 m_soundPosition;
    private float m_soundRange;
    private bool m_isSoundEmitted;

    private void OnDrawGizmos()
    {
        if (!m_isSoundEmitted) return;

        //表示時間を過ぎていたら描画しない
        if (Time.time > m_displayEndTime) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(m_soundPosition, m_soundRange);
    }

    public void DisplaySound(SoundData soundData)
    {
        m_soundPosition = soundData.Position;
        m_soundRange = soundData.Range;
        m_isSoundEmitted = true;
        m_displayEndTime = Time.time + m_displayDuration;
    }
}
