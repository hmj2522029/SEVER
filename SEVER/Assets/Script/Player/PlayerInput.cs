
//プレイヤーの入力を取得するスクリプト
//
//責務
//・プレイヤーの入力を取得する
//・取得した入力を他のスクリプトに渡す

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] InputAction m_cutThread;               //糸を切るための入力
    [SerializeField] InputAction m_doorOperation;           //ドアの操作を行うための入力
    [SerializeField] InputAction m_signboardOperation;      //看板の操作を行うための入力
    [SerializeField] InputAction m_dungeonCoreOperation;    //ダンジョンコアの操作を行うための入力
    [SerializeField] InputAction m_dashInput;               //ダッシュの入力
    [SerializeField] InputAction m_itemHolderInput;         //アイテムを拾う入力
    [SerializeField] InputAction m_throwInput;              //投擲入力
    [SerializeField] InputAction m_cancelThrowInput;        //投擲キャンセル入力
    [SerializeField] InputAction m_dropItem;                //アイテムを捨てる入力
    private Vector2 m_input;   //プレイヤーを動かすための入力

    public bool CutThreadDown => m_cutThread.WasPressedThisFrame();             //糸を切るための入力が押されたかどうか
    public bool DoorOperationDown => m_doorOperation.WasPressedThisFrame();     //インタラクションの入力が押されたかどうか
    public bool SignboardOperationDown => m_signboardOperation.WasPressedThisFrame(); //看板の操作の入力が押されたかどうか
    public bool DungeonCoreOperationDown => m_dungeonCoreOperation.WasPressedThisFrame(); //ダンジョンコアの操作の入力が押されたかどうか
    public bool DashInputDown => m_dashInput.WasPressedThisFrame();             //ダッシュの入力が押されたかどうか
    public bool ItemHolderInputDown => m_itemHolderInput.WasPressedThisFrame();
    public bool ThrowInputDown => m_throwInput.WasPressedThisFrame();
    public bool ThrowInputUp => m_throwInput.WasReleasedThisFrame();
    public bool CancelThrowInputDown => m_cancelThrowInput.WasPressedThisFrame();
    public bool DropItemDown => m_dropItem.WasPressedThisFrame();
    public Vector2 Input => m_input;

    //プレイヤーを動かすための入力を取得する
    public void OnMove(InputAction.CallbackContext context)
    {
        m_input = context.ReadValue<Vector2>();
    }

    private void OnEnable()
    {
        m_cutThread.Enable();
        m_doorOperation.Enable();
        m_signboardOperation.Enable();
        m_dungeonCoreOperation.Enable();
        m_dashInput.Enable();
        m_itemHolderInput.Enable();
        m_throwInput.Enable();
        m_cancelThrowInput.Enable();
        m_dropItem.Enable();
    }

    private void OnDisable()
    {
        m_cutThread.Disable();
        m_doorOperation.Disable();
        m_signboardOperation.Disable();
        m_dungeonCoreOperation.Disable();
        m_dashInput.Disable();
        m_itemHolderInput.Disable();
        m_throwInput.Disable();
        m_cancelThrowInput.Disable();
        m_dropItem.Disable();
    }
}
