using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class ItemThrow : MonoBehaviour
{
    [SerializeField] ItemHolder m_holder;   
    [SerializeField] LineRenderer m_lineRenderer;
    
    [Header("投擲設定")]
    [SerializeField] LayerMask m_obstacleLayer;
    [SerializeField] float m_maxThrowDistance;  //最高投擲距離
    [SerializeField] float m_throwDuration;     //飛行時間
    [SerializeField] float m_maxHeight;         //最高高度

    [Header("投擲距離")]
    [SerializeField] float m_throwStep = 5.0f;                  //低下が発生する間隔   
    [SerializeField] float m_throwDistanceReduction = 0.1f;     //1段階ごとの低下率(10%)
    [SerializeField] float m_maxThrowDistanceReduction = 0.5f;  //最大投擲距離の低下率
     
    [Header("軌道設定")]
    [SerializeField] int m_numberOrbitPoints;   //軌道の各点数

    [Header("音の範囲")]
    [SerializeField] float m_soundStep = 5.0f;              //増加が発生する間隔                      
    [SerializeField] float m_soundRangeIncrease = 0.2f;     //1段階ごとの増加率(20%)
    [SerializeField] float m_maxSoundRangeIncrease = 1.0f;  //最大範囲の増加率    

    private ItemObject m_item;  //投げるアイテム

    private bool m_isPreparingThrow;        //投げる準備
    private bool m_isPreparingThrowCancel;  //投げる準備キャンセル
    private bool m_isThrowing;              //投げたかどうか
    private float m_elapsedTime;            //投げ始めてからの経過時間
    private float m_progress;               //進行度
    private float m_actualThrowDistance;    //実際の投擲距離
    private float m_actualMaxThrowDistance; //実際の最高投擲距離
    private Vector2 m_throwDirection;       //投げる方向
    private Vector3 m_startPosition;        //投げる時の位置

    public bool PreparingThrow => m_isPreparingThrow;
    public bool ThrowingThrow => m_isThrowing;
    public bool PreparingThrowCancel => m_isPreparingThrowCancel;

    private void Start()
    {
        m_lineRenderer.positionCount = m_numberOrbitPoints;
        m_lineRenderer.enabled = false;
        m_actualMaxThrowDistance = m_maxThrowDistance;
    }

    private void Update()
    {
        if(!m_isPreparingThrow && !m_isThrowing) return;

        Vector3 throwingPosition;   
        float height;

        //投擲準備中なら軌道を更新
        if (m_isPreparingThrow)
        {
            for (int i = 0; i < m_numberOrbitPoints; i++)
            {
                float t = (float)i / (m_numberOrbitPoints - 1); 

                throwingPosition = CalculateThrowPosition(t, m_actualThrowDistance);
                height = Height(t);

                //軌道の各点の位置設定
                m_lineRenderer.SetPosition(i, throwingPosition + Vector3.up * height);
            }
        }

        //投擲中ならアイテムの位置を更新
        if (m_isThrowing)
        {
            m_elapsedTime += Time.deltaTime;
            m_progress = Mathf.Clamp01(m_elapsedTime / m_throwDuration);    //進行度計算

            //投擲位置の更新・高さの更新
            throwingPosition = CalculateThrowPosition(m_progress, m_actualThrowDistance);
            height = Height(m_progress);

            m_item.SetPosition(throwingPosition + Vector3.up * height);
            m_item.SetShadowPosition(throwingPosition, height);

            //着地処理
            if (m_progress >= 1.0f)
            {
                m_isThrowing = false;

                m_item.SetColliderEnabled(true);    //コライダー有効化
                m_item.SetThrowingDisplay(false);   //描画順を元に戻す

                //アイテムの着地音を出す
                AudioManager.Instance.PlaySE(m_item.ItemData.LandingAudioClip, 0.7f);
                SoundEmitter.Instance.EmitSound(
                    m_item.ItemData.LandingSoundType,           //種類
                    m_item.transform.position,                  //位置
                    m_item.transform.gameObject,                //発生源  
                    SoundRangeIncrease(m_item.ItemData.Weight)  //強さ
                );
            }
        }
    }

    public void StartPreparingThrow(Vector2 direction)
    {
        //アイテムを持っていない・投擲準備している
        if (!m_holder.IsHoldingItem || m_isPreparingThrow) return;

        Vector3 hitPosition;

        m_isPreparingThrow = true;
        m_isPreparingThrowCancel = false;
        m_lineRenderer.enabled = true;
        m_lineRenderer.positionCount = m_numberOrbitPoints;
        m_throwDirection = direction.normalized;
        m_item = m_holder.ItemHeldItem;
        m_startPosition = m_item.transform.position;

        MaxThrowDistanceReduction(m_item.ItemData.Weight);

        //壁にあたっているかの判定
        if (CheckObstacle(m_startPosition, m_throwDirection, m_actualMaxThrowDistance, out hitPosition))
        {
            m_actualThrowDistance = Vector2.Distance(hitPosition, m_startPosition);
        }
        else
        {
            m_actualThrowDistance = m_actualMaxThrowDistance;
        }
    }

    public void Throw()
    {
        //投擲準備をしていない
        if(!m_isPreparingThrow) return;

        //投擲準備を解除
        m_isPreparingThrow = false;
        m_lineRenderer.enabled = false;

        m_isThrowing = true;
        m_progress = 0;
        m_elapsedTime = 0;

        m_holder.ReleaseItem();
        m_item.SetThrowingDisplay(true);
    }

    public void CancelThrow()
    {
        if (!m_isPreparingThrow) return;

        m_isPreparingThrow = false;
        m_isPreparingThrowCancel = true;
        m_lineRenderer.enabled = false;
    }

    private bool CheckObstacle(Vector3 start, Vector2 direction, float distance, out Vector3 hitPosition)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            start,
            direction,
            distance,
            m_obstacleLayer
        );

        if (hit.collider != null)
        {
            hitPosition = hit.point;
            return true;
        }

        hitPosition = Vector3.zero;
        return false;
    }

    private Vector3 CalculateThrowPosition(float t, float throwDistance)
    {
        return m_startPosition + (Vector3)m_throwDirection * throwDistance * t;
    }

    private float Height(float t)
    {
        return 4.0f * m_maxHeight * t * (1.0f - t);
    }

    private float ReductionRate(float weight, float weightStep, float stepReductionRate, float maximumReductionRate)
    {
        int reductionStep = Mathf.FloorToInt(weight / weightStep);
        float reductionRate = reductionStep * stepReductionRate;
        return Mathf.Min(reductionRate, maximumReductionRate);
    }

    private void MaxThrowDistanceReduction(float weight)
    {
        float reductionRate = ReductionRate(
            weight,
            m_throwStep,
            m_throwDistanceReduction,
            m_maxThrowDistanceReduction
        );
        m_actualMaxThrowDistance = m_maxThrowDistance * (1.0f - reductionRate);
    }

    private float SoundRangeIncrease(float weight)
    {
        float reductionRate = ReductionRate(
            weight,
            m_soundStep,
            m_soundRangeIncrease,
            m_maxSoundRangeIncrease
        );
        return m_item.ItemData.SoundRange * (1.0f + reductionRate);
    }
}
