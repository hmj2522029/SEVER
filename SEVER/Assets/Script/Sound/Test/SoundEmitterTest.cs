using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEmitterTest : MonoBehaviour
{

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //音を発生させる
            SoundEmitter.Instance.EmitSound(SoundType.PlayerDash, transform.position, gameObject, 5.0f);
        }
    }

}
