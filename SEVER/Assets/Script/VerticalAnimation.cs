using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VerticalAnimation : MonoBehaviour
{
    [SerializeField] Transform m_followingObject;   //追従するオブジェクト
    [SerializeField] Vector2 m_offset;              //追従するオブジェクトから位置をずらす

    [Header("上下移動設定")]
    [SerializeField] float m_speedVerticalMovement; //上下移動の速さ
    [SerializeField] float m_rangeVerticalMovement; //上下移動の幅(±)

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * m_speedVerticalMovement) * m_rangeVerticalMovement;

        transform.position = m_followingObject.transform.position
             + new Vector3(m_offset.x, m_offset.y + offset, 0); 
    }

}
