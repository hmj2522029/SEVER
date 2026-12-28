using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    [SerializeField] string m_itemName;             //アイテム名
    [SerializeField] float m_weight;                //アイテムの重さ
    [SerializeField] float m_SoundRange;            //音の範囲
    [SerializeField] SoundType m_landingSoundType;  //音のタイプ
    [SerializeField] AudioClip m_landingAudioClip;  //アイテムの着地音

    public AudioClip LandingAudioClip => m_landingAudioClip;
    public SoundType LandingSoundType => m_landingSoundType;
    public string ItemName => m_itemName;
    public float Weight => m_weight;
    public float SoundRange => m_SoundRange;
}
