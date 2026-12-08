using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundInvestigation : MonoBehaviour
{
    [SerializeField] float m_searchSpeed = 2.0f;   //探索速度

    private PathFollower m_pathFollower;        //経路探索用のコンポーネント
    private SoundDetection m_soundDetection;    //音の検知用のコンポーネント

    private bool m_isDetectSound;   //音を検知したかどうかのフラグ
    private Vector2 m_detectedSoundPosition;  //検知した音の位置

    public Vector2 Dir => m_pathFollower.Dir;  
    public float SearchSpeed => m_searchSpeed;  
    public bool IsDetectSound => m_isDetectSound;  
    public bool IsSearchCompleted => m_pathFollower.IsSearchCompleted;  

    private void Awake()
    {
        m_pathFollower = GetComponent<PathFollower>();
        m_soundDetection = GetComponent<SoundDetection>();
    }

    private void OnDetected(Vector3 pos)
    {
        m_isDetectSound = true;
        m_detectedSoundPosition = pos;
    }

    public void Exploring(Vector3 currentPos)
    {
        if (!m_isDetectSound) return;

        m_pathFollower.Exploring(currentPos, m_detectedSoundPosition);

        //経路探索が完了したら音の検知フラグをリセット
        if (m_pathFollower.IsSearchCompleted)
        {
            m_isDetectSound = false;
        }
    }

    public void StopExploring()
    {
        m_isDetectSound = false;
        m_pathFollower.CancelExploration();
    }

    private void OnEnable()
    {
        m_soundDetection.OnSoundDetected += OnDetected;
    }

    private void OnDisable()
    {
        m_soundDetection.OnSoundDetected -= OnDetected;
    }
}
