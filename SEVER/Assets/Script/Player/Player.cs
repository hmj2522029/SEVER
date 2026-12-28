
//プレイヤーの指令塔のスクリプト
//
//責務
//・プレイヤーに必要なコンポーネントの管理
//・各コンポーネントへの指示
//・プレイヤーの各機能の連携


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class Player : MonoBehaviour
{
    [Header("プレイヤー関連")]
    [SerializeField] Vector2 m_direction;   //プレイヤーが最初に向いている方向
    [SerializeField] float m_speed;         //速度
    
    [Header("移動低下関連")]
    [SerializeField] float m_weightStep = 5.0f;         //低下が発生する重さの間隔
    [SerializeField] float m_reductionPerStep = 0.1f;   //1段階ごとの低下率(10%)
    [Range(0.0f, 1.0f)]
    [SerializeField]float m_maxReductionRate = 0.5f;            //最大低下率

    private Vision m_vision;                        //視野
    private PlayerAnimation m_playerAnimation;      //アニメーション
    private PlayerInput m_playerInput;              //プレイヤーの入力
    private PlayerInteraction m_playerInteraction;  //プレイヤーのインタラクション
    private Movement m_movement;                    //プレイヤーの移動
    private PlayerCapture m_playerCapture;          //プレイヤーが捕まったかどうか
    private Dash m_dash;                            //プレイヤーのダッシュ
    private ItemHolder m_itemHolder;                //プレイヤーがアイテムを持つためのコンポーネント
    private ItemThrow m_itemThrow;                  //投げる

    private void Awake()
    {
        m_movement = GetComponent<Movement>();
        m_playerInput = GetComponent<PlayerInput>();
        m_playerAnimation = GetComponent<PlayerAnimation>();
        m_playerInteraction = GetComponent<PlayerInteraction>();
        m_itemThrow = GetComponent<ItemThrow>();
        m_dash = GetComponentInChildren<Dash>();
        m_vision = GetComponentInChildren<Vision>();
        m_playerCapture = GetComponentInChildren<PlayerCapture>();
        m_itemHolder = GetComponentInChildren<ItemHolder>();
    }

    private void Start()
    {
        m_playerAnimation.ChangeOfDirection(m_direction);
        m_movement.SetMoveEnabled(true);
        m_movement.SetSpeed(m_speed);
    }

    private void Update()
    {
        if(m_playerCapture.IsCaptured || !m_movement.IsCanMoving)
        {
            //動きを止める
            m_movement.Stop();

            return;
        }

        //投擲準備中の時
        if (m_itemThrow.PreparingThrow)
        {
            //投擲
            if (m_playerInput.ThrowInputUp) m_itemThrow.Throw();

            //投擲キャンセル
            if (m_playerInput.CancelThrowInputDown) m_itemThrow.CancelThrow();

            //動きを止める
            m_movement.Stop();
            m_playerAnimation.ChangeOfDirection(m_vision.Dir);
            return;
        }

        //アイテムを持つ方向を更新
        m_itemHolder.SetDirectionItem(m_vision.Dir);

        //重さによる速度低下
        MovementDecrease(m_itemHolder.HeldItemWeight);

        //移動
        m_movement.Move(m_playerInput.Input);

        //アニメーション
        m_playerAnimation.Animation(m_vision.Dir, m_playerInput.Input);

        //視野
        m_vision.SetDirection(m_playerAnimation.FacingDirection);

        //ドアを開閉のインタラクション
        if (m_playerInput.DoorOperationDown) m_playerInteraction.DoorInteract();

        //糸を切るインタラクション
        if (m_playerInput.CutThreadDown) m_playerInteraction.ThreadCutInteract();

        //看板のインタラクション
        if (m_playerInput.SignboardOperationDown) m_playerInteraction.SignboardInteract();

        //ダンジョンコアのインタラクション
        if (m_playerInput.DungeonCoreOperationDown) m_playerInteraction.DungeonCoreInteract();

        //ダッシュのインタラクション
        if (m_playerInput.DashInputDown && m_itemHolder.HeldItemWeight <= 10.0f) m_dash.StartDash(m_playerInput.Input, m_speed);

        //アイテム拾うインタラクション
        if(m_playerInput.ItemHolderInputDown) m_playerInteraction.ItemPickupInteract();

        //投擲準備中
        if (m_playerInput.ThrowInputDown) m_itemThrow.StartPreparingThrow(m_playerAnimation.FacingDirection);

        //アイテムを捨てる
        if(m_playerInput.DropItemDown) m_itemHolder.Drop();
    }

    public void Respawn(Vector2 position)
    {
        transform.position = position;
    }

    public void ViewingDirection(Vector2 direction)
    {
        m_playerAnimation.ChangeOfDirection(direction);
    }

    private void MovementDecrease(float weight)
    {
        int reductionStep = Mathf.FloorToInt(weight / m_weightStep);
        float reductionRate = reductionStep * m_reductionPerStep;
        reductionRate = Mathf.Min(reductionRate, m_maxReductionRate);

        float actualSpeed = m_speed * (1.0f - reductionRate);
        m_movement.SetSpeed(actualSpeed);
    }
}
