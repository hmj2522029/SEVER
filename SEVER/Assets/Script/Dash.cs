using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dash : MonoBehaviour
{
    [Header("ダッシュ設定")]
    [SerializeField] Movement m_movement;       //どのMovementコンポーネントを操作するか
    [SerializeField] float m_dashMultiplier;    //ダッシュ倍率
    [SerializeField] float m_dashDuration;      //ダッシュにかける時間
    [SerializeField] float m_decelerationTime;  //減速にかける時間
    [SerializeField] float m_dashCooldown;      //ダッシュのクールタイム

    [Header("音の設定")]
    [SerializeField] AudioClip m_dashSoundSE;  //ダッシュ音
    [SerializeField] float m_dashSoundRange;   //ダッシュ音の範囲

    private float m_firstSpeed;     //ダッシュ前の速度
    private float m_cooldownTimer;  //クールタイムのタイマー
    private bool m_isDashed;        //ダッシュしたかどうか
    private bool m_hyasDashed;      //ダッシュしたかどうか（1回だけの処理用）

    public bool HasDashed => m_hyasDashed; 

    private void Update()
    {
        //クールタイム中の処理
        if (m_isDashed)
        {
            m_cooldownTimer -= Time.deltaTime;

            if (m_cooldownTimer <= 0f)
            {
                m_isDashed = false;
                m_cooldownTimer = m_dashCooldown; //クールタイムをリセット
            }
        }
    }

    public void StartDash(Vector2 direction, float speed)
    {
        //すでにダッシュ中なら何もしない
        if (m_isDashed) return;

        if (direction == Vector2.zero) return; //方向がゼロなら何もしない

        m_isDashed = true;
        m_hyasDashed = true;
        m_cooldownTimer = m_dashCooldown;   //クールタイムをリセット

        m_firstSpeed = speed;
        m_movement.SetSpeed(speed * m_dashMultiplier);
        m_movement.Move(direction);
        m_movement.SetDirectionFixed(true); //ダッシュ中は方向を固定する

        //ダッシュ音を再生
        //AudioManager.Instance.PlaySE(m_dashSoundSE, 0.5f);

        //ダッシュ音を発生させる
        SoundEmitter.Instance.EmitSound(SoundType.PlayerDash, transform.position, gameObject, m_dashSoundRange);

        StartCoroutine(Deceleration());
    }

    private IEnumerator Deceleration()
    {
        //ダッシュ時間待機
        yield return new WaitForSeconds(m_dashDuration);

        //減速処理
        float currentSpeed = m_movement.MoveSpeed;
        float targetSpeed = m_firstSpeed;
        float elapsedTime = 0f;     //経過時間

        while (elapsedTime < m_decelerationTime)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / m_decelerationTime;
            float newSpeed = Mathf.Lerp(currentSpeed, targetSpeed, t);
            m_movement.SetSpeed(newSpeed);
            yield return null;
        }

        m_movement.SetSpeed(targetSpeed);
        m_movement.SetDirectionFixed(false); //ダッシュ終了後は方向固定を解除
    }
}
